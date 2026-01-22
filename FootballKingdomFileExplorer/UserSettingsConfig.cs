using System.Configuration;

namespace FootballKingdomFileExplorer
{
    public sealed class FilesSelectionSettings
    {
        public string GameTblPath;
        public string GameBinPath;
        public string BgmDatPath;
        public string CallDatPath;
        public string CommDatPath;
        public string SuppDatPath;

        public static FilesSelectionSettings Load()
        {
            FilesSelectionSettings s = new FilesSelectionSettings
            {
                GameTblPath = Get("gameTBLPath", ""),
                GameBinPath = Get("gameBinPath", ""),
                BgmDatPath = Get("bgmDatPath", ""),
                CallDatPath = Get("callDatPath", ""),
                CommDatPath = Get("commDatPath", ""),
                SuppDatPath = Get("suppDatPath", "")
            };

            return s;
        }

        public void Save()
        {
            Configuration cfg = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            KeyValueConfigurationCollection app = cfg.AppSettings.Settings;

            Set(app, "gameTBLPath", GameTblPath);
            Set(app, "gameBinPath", GameBinPath);
            Set(app, "bgmDatPath", BgmDatPath);
            Set(app, "callDatPath", CallDatPath);
            Set(app, "commDatPath", CommDatPath);
            Set(app, "suppDatPath", SuppDatPath);

            cfg.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static string Get(string key, string def)
        {
            return ConfigurationManager.AppSettings[key] ?? def;
        }
        public bool HasRequired()
        {
            return !string.IsNullOrEmpty(GameTblPath) && !string.IsNullOrEmpty(GameBinPath);
        }

        private static void Set(KeyValueConfigurationCollection app, string key, string value)
        {
            if (value == null) value = "";

            if (app[key] == null) app.Add(key, value);
            else app[key].Value = value;
        }
    }
}
