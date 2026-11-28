using System;
using System.Windows.Forms;
using FossCoffee.Models;
using FossCoffee.Services;

namespace FossCoffee.UI.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        public User LoggedInUser { get; private set; }

        private void signInButton_Click(object sender, EventArgs e)
        {
            signInButton.Enabled = false;
            try
            {
                User user = auth.Login(usernameTextBox.Text, passwordTextBox.Text);
                if (user == null)
                {
                    statusLabel.Text = "Incorrect username or password.";
                    passwordTextBox.Clear();
                    passwordTextBox.Focus();
                    return;
                }
                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessRuleException ex)
            {
                statusLabel.Text = ex.Message;
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Unable to sign in: " + ex.Message;
            }
            finally
            {
                signInButton.Enabled = true;
            }
        }
    }
}
