namespace Dota2ConfigCloner
{
	internal class SteamAccount
	{
		public string SteamId { get; set; }

		public string SteamId64 { get; set; }

		public string Nick { get; set; }

		// Preenchido so na entrada "Config base", que copia de uma pasta salva.
		public string BaseFolder { get; set; }

		public override string ToString()
		{
			if (BaseFolder != null)
			{
				return "★ Config base (" + Nick + ")";
			}
			return Nick + "  (" + SteamId + ")";
		}
	}
}
