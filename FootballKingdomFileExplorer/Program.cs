using System;
using System.Windows.Forms;

namespace FootballKingdomFileExplorer
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            FilesSelectionSettings s = FilesSelectionSettings.Load();

            if (!s.HasRequired())
            {
                using (frmFilesSelection sel = new frmFilesSelection())
                {
                    if (sel.ShowDialog() != DialogResult.OK)
                        return;
                }
            }

            Application.Run(new frmMain());
        }
    }
}
