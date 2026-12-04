using Gymcim.FormUI.Views;
using Pendo.Desktop.WinForms;
using System;
using System.Windows.Forms;

namespace Gymcim.FormUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            PendoWinForms.Initialize("864fea98-16f9-4eac-b32e-1142acc64703", "https://data.pendo-dev.pendo-dev.com");
            Application.Run(new frmLogin());
        }
    }
}
