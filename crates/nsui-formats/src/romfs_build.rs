//! Armado de RomFS (IVFC) igual que `3dstool -ctf romfs --romfs-dir carpeta`.
//!
//! Replica el orden de 3dstool en Windows: cada carpeta lista sus subcarpetas y
//! archivos por nombre en mayúsculas; las subcarpetas se recorren en profundidad.
//! Tablas hash de nombres con el mismo número de buckets y los 4 niveles IVFC
//! con SHA-256 por bloque de 0x1000.
use crate::{Error, Result};

const BLOCK: usize = 0x1000;
const SHA_BLOCK: usize = 0x20;
const INVALID: u32 = 0xFFFF_FFFF;
const HEADER_SIZE: usize = 0x5C;

/// Archivo de entrada: ruta relativa con "/" y su contenido.
pub struct RomFsInput<'a> {
    pub path: String,
    pub data: &'a [u8],
}

struct Dir {
    name: Vec<u16>,
    parent: u32,
    sibling: u32,
    child_dir: u32,
    child_file: u32,
    prev: u32,
    entry_offset: u32,
}

struct File<'a> {
    name: Vec<u16>,
    parent: u32,
    sibling: u32,
    data_offset: u64,
    data: &'a [u8],
    prev: u32,
    entry_offset: u32,
}

#[inline]
fn al(x: u64, a: u64) -> u64 {
    (x + a - 1) / a * a
}

fn bucket_count(n: u32) -> u32 {
    let mut b = n;
    if b < 3 {
        3
    } else if b <= 19 {
        b | 1
    } else {
        while [2, 3, 5, 7, 11, 13, 17].iter().any(|p| b % p == 0) {
            b += 1;
        }
        b
    }
}

fn name_hash(parent_offset: u32, name: &[u16]) -> u32 {
    let mut h = parent_offset ^ 123_456_789;
    for &c in name {
        h = h.rotate_right(5) ^ c as u32;
    }
    h
}

/// Orden de nombres de 3dstool en Windows (NTFS: comparación en mayúsculas).
fn sort_key(name: &str) -> Vec<u16> {
    name.to_uppercase().encode_utf16().collect()
}

/// Nodo intermedio del árbol de entrada.
#[derive(Default)]
struct Node<'a> {
    dirs: Vec<(String, Node<'a>)>,
    files: Vec<(String, &'a [u8])>,
}

impl<'a> Node<'a> {
    fn insert(&mut self, parts: &[&str], data: &'a [u8]) {
        if parts.len() == 1 {
            self.files.push((parts[0].to_string(), data));
            return;
        }
        let pos = match self.dirs.iter().position(|(n, _)| n == parts[0]) {
            Some(p) => p,
            None => {
                self.dirs.push((parts[0].to_string(), Node::default()));
                self.dirs.len() - 1
            }
        };
        self.dirs[pos].1.insert(&parts[1..], data);
    }
    fn sort(&mut self) {
        self.dirs.sort_by(|a, b| sort_key(&a.0).cmp(&sort_key(&b.0)));
        self.files.sort_by(|a, b| sort_key(&a.0).cmp(&sort_key(&b.0)));
        for (_, d) in &mut self.dirs {
            d.sort();
        }
    }
}

/// Escritor por niveles con hash en cascada (como `CRomFs::writeBuffer`).
struct Levels {
    data: Vec<u8>,
    buf: [Vec<u8>; 4],
    pos: [usize; 4],
    file_pos: [usize; 4],
}

impl Levels {
    fn write(&mut self, level: usize, src: Option<&[u8]>, mut size: usize) {
        let mut off = 0;
        loop {
            let n = size.min(BLOCK - self.pos[level]);
            if n > 0 {
                if let Some(s) = src {
                    self.buf[level][self.pos[level]..self.pos[level] + n].copy_from_slice(&s[off..off + n]);
                }
                off += n;
                self.pos[level] += n;
            }
            if self.pos[level] == BLOCK {
                if level != 0 {
                    let h = crate::sha256(&self.buf[level]);
                    self.write(level - 1, Some(&h), SHA_BLOCK);
                }
                let fp = self.file_pos[level];
                self.data[fp..fp + BLOCK].copy_from_slice(&self.buf[level]);
                self.buf[level].fill(0);
                self.pos[level] = 0;
                self.file_pos[level] += BLOCK;
            }
            size -= n;
            if size == 0 {
                break;
            }
        }
    }
    fn align(&mut self, level: usize, a: usize) {
        self.pos[level] = al(self.pos[level] as u64, a as u64) as usize;
        self.write(level, None, 0);
    }
}

pub fn build_romfs(files: &[RomFsInput]) -> Result<Vec<u8>> {
    // Árbol ordenado.
    let mut root = Node::default();
    for f in files {
        let parts: Vec<&str> = f.path.split('/').filter(|p| !p.is_empty()).collect();
        if parts.is_empty() {
            return Err(Error::Invalid("ruta vacía en el RomFS".into()));
        }
        root.insert(&parts, f.data);
    }
    root.sort();

    // Listado igual que createEntryList: la carpeta lista hijos y archivos al visitarse.
    let mut dirs: Vec<Dir> = vec![Dir { name: vec![], parent: 0, sibling: INVALID, child_dir: INVALID, child_file: INVALID, prev: INVALID, entry_offset: 0 }];
    let mut fl: Vec<File> = Vec::new();
    let mut level3_size: u64 = 0;
    let mut file_meta_size: u64 = 0;
    // pila de (índice de carpeta, nodo, índice del siguiente hijo, índices de hijos)
    let mut stack: Vec<(u32, &Node, usize, Vec<u32>)> = vec![(0, &root, usize::MAX, vec![])];
    while let Some(top) = stack.last_mut() {
        if top.2 == usize::MAX {
            let (di, node) = (top.0, top.1);
            let mut children = Vec::new();
            for (name, _) in &node.dirs {
                let idx = dirs.len() as u32;
                if dirs[di as usize].child_dir == INVALID {
                    dirs[di as usize].child_dir = idx;
                } else {
                    let last = dirs.len() - 1;
                    dirs[last].sibling = idx;
                }
                dirs.push(Dir { name: name.encode_utf16().collect(), parent: di, sibling: INVALID, child_dir: INVALID, child_file: INVALID, prev: INVALID, entry_offset: 0 });
                children.push(idx);
            }
            for (name, data) in &node.files {
                let idx = fl.len() as u32;
                if dirs[di as usize].child_file == INVALID {
                    dirs[di as usize].child_file = idx;
                } else {
                    let last = fl.len() - 1;
                    fl[last].sibling = idx;
                }
                let name16: Vec<u16> = name.encode_utf16().collect();
                let entry_offset = al(file_meta_size, 4) as u32;
                let data_offset = al(level3_size, 0x10);
                file_meta_size = entry_offset as u64 + 0x20 + al(name16.len() as u64 * 2, 4);
                level3_size = data_offset + data.len() as u64;
                fl.push(File { name: name16, parent: di, sibling: INVALID, data_offset, data, prev: INVALID, entry_offset });
            }
            top.3 = children;
            top.2 = 0;
        } else if top.2 < top.3.len() {
            let child = top.3[top.2];
            top.2 += 1;
            // ubicar el nodo hijo correspondiente
            let node = top.1;
            let pos = (child - top.3[0]) as usize;
            let child_node = &node.dirs[pos].1;
            stack.push((child, child_node, usize::MAX, vec![]));
        } else {
            stack.pop();
        }
    }
    // (3dstool quita carpetas vacías; un árbol armado desde archivos no tiene.)

    // Offsets de entradas de carpeta.
    let mut dir_meta_size: u64 = 0;
    for d in dirs.iter_mut() {
        d.entry_offset = al(dir_meta_size, 4) as u32;
        dir_meta_size = d.entry_offset as u64 + 0x18 + al(d.name.len() as u64 * 2, 4);
    }

    // Tablas hash.
    let mut dir_bucket = vec![INVALID; bucket_count(dirs.len() as u32) as usize];
    let mut file_bucket = vec![INVALID; bucket_count(fl.len() as u32) as usize];
    for i in 0..dirs.len() {
        let parent_off = dirs[dirs[i].parent as usize].entry_offset;
        let b = (name_hash(parent_off, &dirs[i].name) % dir_bucket.len() as u32) as usize;
        if dir_bucket[b] != INVALID {
            dirs[i].prev = dir_bucket[b];
        }
        dir_bucket[b] = i as u32;
    }
    for i in 0..fl.len() {
        let parent_off = dirs[fl[i].parent as usize].entry_offset;
        let b = (name_hash(parent_off, &fl[i].name) % file_bucket.len() as u32) as usize;
        if file_bucket[b] != INVALID {
            fl[i].prev = file_bucket[b];
        }
        file_bucket[b] = i as u32;
    }

    // Índices -> offsets en bytes.
    let d_off = |dirs: &Vec<Dir>, v: u32| if v == INVALID { INVALID } else { dirs[v as usize].entry_offset };
    let f_off = |fl: &Vec<File>, v: u32| if v == INVALID { INVALID } else { fl[v as usize].entry_offset };
    let dir_bucket: Vec<u32> = dir_bucket.iter().map(|&v| d_off(&dirs, v)).collect();
    let file_bucket: Vec<u32> = file_bucket.iter().map(|&v| f_off(&fl, v)).collect();

    // Meta info.
    let dir_hash_off = al(0x28, 4);
    let dir_hash_size = dir_bucket.len() as u64 * 4;
    let dir_off = al(dir_hash_off + dir_hash_size, 4);
    let file_hash_off = al(dir_off + dir_meta_size, 4);
    let file_hash_size = file_bucket.len() as u64 * 4;
    let file_off = al(file_hash_off + file_hash_size, 4);
    let data_off = al(file_off + file_meta_size, 0x10);

    // Cabecera IVFC.
    let l3_size = level3_size + data_off;
    let l2_size = al(l3_size, BLOCK as u64) / BLOCK as u64 * SHA_BLOCK as u64;
    let l1_size = al(l2_size, BLOCK as u64) / BLOCK as u64 * SHA_BLOCK as u64;
    let l0_size = al(l1_size, BLOCK as u64) / BLOCK as u64 * SHA_BLOCK as u64;
    let l2_logic = al(l1_size, BLOCK as u64);
    let l3_logic = al(l2_logic + l2_size, BLOCK as u64);
    let mut hdr = vec![0u8; HEADER_SIZE];
    hdr[0..4].copy_from_slice(b"IVFC");
    hdr[4..8].copy_from_slice(&0x10000u32.to_le_bytes());
    hdr[8..12].copy_from_slice(&(l0_size as u32).to_le_bytes());
    let level = |h: &mut Vec<u8>, at: usize, logic: u64, size: u64| {
        h[at..at + 8].copy_from_slice(&logic.to_le_bytes());
        h[at + 8..at + 16].copy_from_slice(&size.to_le_bytes());
        h[at + 16..at + 20].copy_from_slice(&12u32.to_le_bytes());
    };
    level(&mut hdr, 0x0C, 0, l1_size);
    level(&mut hdr, 0x24, l2_logic, l2_size);
    level(&mut hdr, 0x3C, l3_logic, l3_size);
    hdr[0x54..0x58].copy_from_slice(&(HEADER_SIZE as u32).to_le_bytes());

    // Posiciones de cada nivel en el archivo: 0, 3, 1, 2.
    let level3_offset = al(al(HEADER_SIZE as u64, SHA_BLOCK as u64) + l0_size, BLOCK as u64) as usize;
    let p3 = level3_offset;
    let p1 = p3 + al(l3_size, BLOCK as u64) as usize;
    let p2 = p1 + al(l1_size, BLOCK as u64) as usize;
    let total = al((p2 as u64) + l2_size, BLOCK as u64) as usize;
    let mut lv = Levels { data: vec![0u8; total], buf: core::array::from_fn(|_| vec![0u8; BLOCK]), pos: [0; 4], file_pos: [0, p1, p2, p3] };

    lv.write(0, Some(&hdr), HEADER_SIZE);
    lv.align(0, SHA_BLOCK);
    let mut meta = Vec::with_capacity(0x28);
    meta.extend_from_slice(&0x28u32.to_le_bytes());
    for (o, s) in [(dir_hash_off, dir_hash_size), (dir_off, dir_meta_size), (file_hash_off, file_hash_size), (file_off, file_meta_size)] {
        meta.extend_from_slice(&(o as u32).to_le_bytes());
        meta.extend_from_slice(&(s as u32).to_le_bytes());
    }
    meta.extend_from_slice(&(data_off as u32).to_le_bytes());
    lv.write(3, Some(&meta), meta.len());
    let bucket_bytes = |b: &[u32]| b.iter().flat_map(|v| v.to_le_bytes()).collect::<Vec<u8>>();
    let db = bucket_bytes(&dir_bucket);
    lv.write(3, Some(&db), db.len());
    for d in &dirs {
        let mut e = Vec::with_capacity(0x18);
        for v in [d_off(&dirs, d.parent), d_off(&dirs, d.sibling), d_off(&dirs, d.child_dir), f_off(&fl, d.child_file), d_off(&dirs, d.prev), (d.name.len() * 2) as u32] {
            e.extend_from_slice(&v.to_le_bytes());
        }
        lv.write(3, Some(&e), e.len());
        let mut n: Vec<u8> = d.name.iter().flat_map(|c| c.to_le_bytes()).collect();
        n.resize(al(n.len() as u64, 4) as usize, 0);
        lv.write(3, Some(&n), n.len());
    }
    let fb = bucket_bytes(&file_bucket);
    lv.write(3, Some(&fb), fb.len());
    for f in &fl {
        let mut e = Vec::with_capacity(0x20);
        e.extend_from_slice(&d_off(&dirs, f.parent).to_le_bytes());
        e.extend_from_slice(&f_off(&fl, f.sibling).to_le_bytes());
        e.extend_from_slice(&f.data_offset.to_le_bytes());
        e.extend_from_slice(&(f.data.len() as u64).to_le_bytes());
        e.extend_from_slice(&f_off(&fl, f.prev).to_le_bytes());
        e.extend_from_slice(&((f.name.len() * 2) as u32).to_le_bytes());
        lv.write(3, Some(&e), e.len());
        let mut n: Vec<u8> = f.name.iter().flat_map(|c| c.to_le_bytes()).collect();
        n.resize(al(n.len() as u64, 4) as usize, 0);
        lv.write(3, Some(&n), n.len());
    }
    for f in &fl {
        lv.align(3, 0x10);
        lv.write(3, Some(f.data), f.data.len());
    }
    lv.align(3, BLOCK);
    lv.align(2, BLOCK);
    lv.align(1, BLOCK);
    lv.align(0, BLOCK);
    Ok(lv.data)
}
