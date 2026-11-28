using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using FossCoffee.Models;
using FossCoffee.Services;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class AccountPage : PageBase
    {
        private readonly AuthService auth = new AuthService();
        private readonly TextBox currentPassword = PasswordBox();
        private readonly TextBox newPassword = PasswordBox();
        private readonly TextBox repeatPassword = PasswordBox();

        public AccountPage(User currentUser) : base(currentUser, AppModule.Account)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(4),
                BackColor = Theme.Background
            };
            panel.Controls.Add(Ui.Label("Signed in as " + currentUser.Username, 14, true, Theme.Deep));
            panel.Controls.Add(Ui.Label("Role: " + currentUser.RoleName, 10, false, Theme.Muted));
            panel.Controls.Add(Ui.Label(" ", 6));
            panel.Controls.Add(Ui.Label("Change password", 12, true));
            panel.Controls.Add(Ui.Label("Current password", 10, true));
            panel.Controls.Add(currentPassword);
            panel.Controls.Add(Ui.Label("New password (at least " + AuthService.MinimumPasswordLength + " characters)", 10, true));
            panel.Controls.Add(newPassword);
            panel.Controls.Add(Ui.Label("Repeat new password", 10, true));
            panel.Controls.Add(repeatPassword);
            panel.Controls.Add(Ui.Button("Save new password", ChangePassword, Theme.Green, 200));
            Controls.Add(panel);
        }

        public override string Title { get { return "Account"; } }
        public override string Subtitle { get { return "Your staff account and password."; } }

        private static TextBox PasswordBox()
        {
            TextBox box = Ui.TextBox("", 300);
            box.UseSystemPasswordChar = true;
            box.MaxLength = 128;
            return box;
        }

        private void ChangePassword()
        {
            auth.ChangePassword(CurrentUser, currentPassword.Text, newPassword.Text, repeatPassword.Text);
            currentPassword.Clear();
            newPassword.Clear();
            repeatPassword.Clear();
            Ui.Info("Password changed.");
        }
    }
}
