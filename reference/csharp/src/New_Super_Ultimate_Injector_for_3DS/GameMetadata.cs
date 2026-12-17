namespace New_Super_Ultimate_Injector_for_3DS
{
	public class GameMetadata
	{
		public Platform platform;

		public string description;

		public string year;

		public string publisher;

		public string img_database_entry;

		public override string ToString()
		{
			if (!string.IsNullOrEmpty(img_database_entry))
			{
				if (string.IsNullOrEmpty(description))
				{
					return img_database_entry;
				}
				return description;
			}
			return description + " (No image)";
		}
	}
}
