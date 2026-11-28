using System;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Services;
using FossCoffee.UI.Forms;

namespace FossCoffee
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Database.Initialize();
                new AuthService().EnsureDefaultAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database setup failed. Make sure SQL Server Express LocalDB is installed (see README.md).\n\n" + ex.Message,
                    "Foss Coffee", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    using (var main = new MainForm(login.LoggedInUser))
                    {
                        Application.Run(main);
                        if (!main.SignedOut) return;
                    }
                }
            }
        }
    }
}
