//! Simplified Chinese for the Virtual Console bottom-screen menu.
//! The VC bases draw these strings with the console's shared system font;
//! a Simplified Chinese system font (for example the SChinese patch font) is required.
//! VC reads a BOM followed by indexed, NUL-terminated UTF-16LE strings.
use crate::base::BaseCia;

const TOUCH: &str = "触摸下屏进入\nVirtual Console 菜单";
const HOME: &str = "\u{e073} 返回 HOME 菜单";
const HELP: &str = "还原点可保存当前的游戏进度\n和游戏内存档，随时可以读取。";
const WARN: &str = "读取还原点会覆盖当前进度\n和游戏内存档。\n详情请参阅说明书。";
const JOIN: &str = "请在其他主机上打开\n下载游玩，选择 Nintendo 3DS\n并按提示操作。";
const UPDATE: &str = "其他玩家如需更新主机，\n请先完成更新再加入。";
const MENU: &[&str] = &[
    "继续游戏",
    "读取\n还原点",
    "",
    "创建\n还原点",
    "重置",
    "要重置游戏吗？",
    "未保存的进度会消失。",
    "要创建还原点吗？\n将保存当前进度和游戏内存档。\n一个游戏只能创建一个还原点。",
    "在 \x01\x10YYYY/\x01\x11MM/\x01\x12DD \x01\x13HH:MN\n创建的还原点将被覆盖。",
    "\x01\x10YYYY/\x01\x11MM/\x01\x12DD (\x01\x13HH:MN)\n要读取此还原点吗？",
    "当前进度和游戏内存档\n都会被覆盖。",
    "已创建还原点。",
    "已读取还原点。",
    TOUCH,
    HOME,
    "\u{e000} 是",
    "\u{e001} 否",
    "\u{e000} Virtual Console 菜单",
    "",
    "\u{e001} 上一页",
    "\u{e000} 下一页",
    "读取还原点",
    "创建还原点",
    "还原点",
    HELP,
    "要启用还原点吗？",
    "\x02\x11每次创建还原点时，当前的游戏状态（包括游戏内存档）都会被保存。\n读取还原点会覆盖当前进度和游戏内存档。\n详情请参阅说明书。\x02\x10",
    "现在创建还原点吗？",
    "当前的游戏进度会消失。",
    HELP,
    "还原点",
    "了解还原点的用法吗？",
    "要启用还原点吗？",
    "在 Virtual Console 菜单中按\nSTART + \u{e002} + \u{e005}\n可随时开启/关闭此功能。",
    HELP,
    WARN,
    "\u{e000} 开始",
    "\u{e001} 取消",
    "正在准备下载游玩…",
    "开始下载游玩",
    "停止下载游玩",
    "正在等待其他玩家…",
    JOIN,
    UPDATE,
    "",
    "未连接",
    "开始下载游玩",
    "停止下载游玩",
    "正在准备下载游玩…",
    "开始下载游玩",
    "停止下载游玩",
    "正在等待其他玩家…",
    JOIN,
    UPDATE,
    "",
    "未连接",
    "开始下载游玩",
    "停止下载游玩",
    "继续游戏",
    "重置",
    "是否同意向任天堂提供游戏信息，\n以协助开发今后的产品及服务？",
    "设置",
    "设置",
    "设置",
    "原始分辨率",
    "分享游戏信息",
    "开",
    "关",
    "开",
    "关",
    "\u{e001} 返回",
];
const RESET: &str = "正在重置存档数据…";
const RESET2: &str = "正在重置存档数据…\n请勿关闭电源。";
const INIT: &str = "正在初始化存档数据…";
const INIT2: &str = "正在初始化存档数据。\n请勿关闭电源。";
const BAD_RESET: &str = "存档数据已损坏，将被重置。";
const BAD_INIT: &str = "存档数据已损坏，将被初始化。";
const DONE_RESET: &str = "存档数据已重置。";
const DONE_INIT: &str = "存档数据已初始化。";
const ERR: &[&str] = &[
    "\u{e000} 确定",
    "\u{e000} 是",
    "\u{e001} 否",
    "",
    RESET,
    BAD_RESET,
    "无法读取存档数据。\n请关闭电源后重新开始。",
    "",
    DONE_RESET,
    "正在准备启动游戏。\n请勿关闭电源。",
    RESET2,
    "无线通信已关闭，\n无法开始下载游玩。",
    "无法开始下载游玩。",
    "通信中断，下载游玩结束。",
    "无法开始下载游玩。\n请按 \u{e073} 返回 HOME 菜单。",
    "通信中断。\n请按 \u{e073} 返回 HOME 菜单。",
];
const NET: &[&str] = &[
    "邀请玩家",
    "接受邀请",
    "结束通信",
    "等待其他玩家加入…",
    "正在寻找玩家…",
    "找不到玩家。",
    "",
    "通信中断。",
    "通信中断，正在重置游戏。",
    "通信已结束。",
    "\u{e001} 取消",
    "\u{e000} 开始",
    "\u{e003} 重试",
    "请打开无线通信。",
    "发生错误。请稍后再试。\nsupport.nintendo.com",
    "本游戏不支持还原点\n和中断存档功能。",
    TOUCH,
    HOME,
    "\u{e000} 确定",
    "有附带信件。\n请勿传送个人信息或侵犯\n他人权利的内容。",
    "有附带信件。\n家长限制禁止分享长文，\n无法交换。",
    "有附带信件。\n其中一方的主机限制分享长文，\n无法交换。",
];
const DLP: &[&str] = &[
    "要开始下载游玩吗？\n游戏将重置，未保存的进度会消失。\n下载游玩期间无法使用还原点。",
    "要取消准备吗？",
    "正在准备下载游玩…",
    "准备完成。",
    "玩家 \x01\x14P 打开了\nVirtual Console 菜单。",
    "已取消下载游玩。\n请按 \u{e073} 结束游戏并返回 HOME 菜单。",
    "下载游玩已停止，游戏将重置。",
    "玩家 \x01\x14P 已断开连接，下载游玩将停止。\n请按 \u{e073} 结束游戏并返回 HOME 菜单。",
    "下载游玩已停止。\n请按 \u{e073} 结束游戏并返回 HOME 菜单。",
    "玩家 \x01\x14P 已断开连接。\n下载游玩将停止，游戏将重置。",
    "",
    "",
    "要停止下载游玩吗？",
];

fn translate(dir: &str, data: &[u8]) -> Option<Vec<u8>> {
    if !data.starts_with(&[0xff, 0xfe]) || data.len() % 2 != 0 {
        return None;
    }
    let units: Vec<_> = data[2..]
        .chunks_exact(2)
        .map(|b| u16::from_le_bytes([b[0], b[1]]))
        .collect();
    let text = String::from_utf16(&units).ok()?;
    let mut rows: Vec<_> = text.strip_suffix('\0')?.split('\0').collect();
    let count = rows.len();
    let table: &[&str] = match (dir, count) {
        ("lang" | "VCM/HVCVCM/VCM_DL/lang", 60)
        | ("VCM", 71)
        | ("VCM/CGBVCM/lang", 36)
        | ("VCM/HVCVCM/Menu/lang", 54) => MENU,
        ("ErrLang" | "ErrorMessage" | "VCM/ERRVCM/lang", 16) => ERR,
        ("BadSaveDataErrLang", 4) => &[BAD_RESET, RESET2, DONE_RESET, "按 HOME 键返回 HOME 菜单。"],
        ("NetLang", 19 | 22) => NET,
        ("VCM/HVCVCM/COMMON_WND/lang", 30) => &ERR[..3],
        _ => return None,
    };
    for (i, row) in rows.iter_mut().enumerate() {
        // Empty translations retain dynamic dates, player lists and unused slots.
        let mut s = match (count, i) {
            (30, 4..=29) => DLP[(i - 4) % 13],
            (54, 46..=51) => MENU[i - 8],
            _ => table.get(i).copied().unwrap_or_default(),
        };
        if matches!(dir, "ErrLang" | "ErrorMessage" | "VCM/ERRVCM/lang") {
            s = match i {
                4 if row.contains("Initializing") => INIT,
                5 if row.contains("initialized") => BAD_INIT,
                8 if row.contains("initialized") => DONE_INIT,
                10 if row.contains("Initializing") => INIT2,
                _ => s,
            };
        }
        if i == 31 && row.contains("Have you used") {
            s = "以前用过还原点功能吗？";
        }
        if i == 35 {
            if row.contains("Each time you create") {
                s = MENU[26];
            } else if row.contains("Depending on usage") {
                s = "根据使用情况，存档数据可能会被删除。\n详情请参阅电子说明书。";
            }
        }
        if i == 8 && row.contains("cannot be restored") {
            s = "在 \x01\x10YYYY/\x01\x11MM/\x01\x12DD \x01\x13HH:MN\n创建的还原点将被覆盖，无法恢复。";
        }
        if !s.is_empty() && !row.is_empty() {
            *row = s;
        }
    }
    Some(
        format!("\u{feff}{}\0", rows.join("\0"))
            .encode_utf16()
            .flat_map(u16::to_le_bytes)
            .collect(),
    )
}

pub(crate) fn apply(base: &mut BaseCia) {
    for (path, bytes) in base.romfs.iter_mut().flatten() {
        if let Some((dir, _)) = path
            .trim_start_matches('/')
            .strip_suffix(".lang")
            .and_then(|p| p.rsplit_once('/'))
        {
            if let Some(translated) = translate(dir, bytes) {
                *bytes = translated;
            }
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;

    #[test]
    fn bundled_menus_keep_indices_and_non_menu_files() {
        let root = std::path::Path::new(env!("CARGO_MANIFEST_DIR")).join("../../recursos");
        for name in [
            "gb_vc",
            "gb_vc_alternative",
            "gb_vc_linking",
            "gbc_vc_new",
            "nes_vc",
            "nes_vc_dlp_parent",
            "nes_vc_dlp_child",
            "snes_vc",
            "snes_vc_cx4",
            "snes_vc_sdd1",
        ] {
            let mut base = BaseCia::open(&std::fs::read(root.join(format!("base_cia_{name}"))).unwrap()).unwrap();
            let old = base.romfs.clone().unwrap();
            apply(&mut base);
            let mut menus = 0;
            for ((path, before), (_, after)) in old.iter().zip(base.romfs.unwrap()) {
                if !path.ends_with(".lang") {
                    assert_eq!(before, &after);
                    continue;
                }
                assert_ne!(before, &after, "{name} {path}");
                let decode = |b: &[u8]| {
                    String::from_utf16(
                        &b.chunks_exact(2)
                            .map(|x| u16::from_le_bytes([x[0], x[1]]))
                            .collect::<Vec<_>>(),
                    )
                    .unwrap()
                };
                let src = decode(before);
                let dst = decode(&after);
                assert!(dst.starts_with('\u{feff}') && dst.ends_with('\0'));
                assert_eq!(src.matches('\0').count(), dst.matches('\0').count(), "{name} {path}");
                if dst.contains("继续游戏") {
                    menus += 1;
                    assert!(dst.contains(TOUCH));
                    assert_eq!(src.split('\0').nth(18), dst.split('\0').nth(18));
                }
            }
            assert!(menus > 0, "{name}");
        }
    }
}
