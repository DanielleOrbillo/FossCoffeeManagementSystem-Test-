namespace FossCoffee.UI.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.heroPanel = new System.Windows.Forms.Panel();
            this.captionLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.brandLabel = new System.Windows.Forms.Label();
            this.bodyPanel = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.signInButton = new System.Windows.Forms.Button();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.introLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.heroPanel.SuspendLayout();
            this.bodyPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // heroPanel
            //
            this.heroPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(92)))), ((int)(((byte)(82)))));
            this.heroPanel.Controls.Add(this.captionLabel);
            this.heroPanel.Controls.Add(this.subtitleLabel);
            this.heroPanel.Controls.Add(this.brandLabel);
            this.heroPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.heroPanel.Location = new System.Drawing.Point(0, 0);
            this.heroPanel.Name = "heroPanel";
            this.heroPanel.Size = new System.Drawing.Size(310, 460);
            this.heroPanel.TabIndex = 1;
            //
            // captionLabel
            //
            this.captionLabel.AutoSize = true;
            this.captionLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.captionLabel.ForeColor = System.Drawing.Color.White;
            this.captionLabel.Location = new System.Drawing.Point(34, 335);
            this.captionLabel.Name = "captionLabel";
            this.captionLabel.Size = new System.Drawing.Size(196, 40);
            this.captionLabel.TabIndex = 2;
            this.captionLabel.Text = "Your counter. Your coffee.\r\nOne connected workspace.";
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(180)))), ((int)(((byte)(177)))));
            this.subtitleLabel.Location = new System.Drawing.Point(34, 225);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(232, 50);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "ORDER, SALES &&\r\nINVENTORY SYSTEM";
            //
            // brandLabel
            //
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.brandLabel.ForeColor = System.Drawing.Color.White;
            this.brandLabel.Location = new System.Drawing.Point(28, 70);
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.Size = new System.Drawing.Size(196, 130);
            this.brandLabel.TabIndex = 0;
            this.brandLabel.Text = "FOSS\r\nCOFFEE";
            //
            // bodyPanel
            //
            this.bodyPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.bodyPanel.Controls.Add(this.statusLabel);
            this.bodyPanel.Controls.Add(this.signInButton);
            this.bodyPanel.Controls.Add(this.passwordTextBox);
            this.bodyPanel.Controls.Add(this.passwordLabel);
            this.bodyPanel.Controls.Add(this.usernameTextBox);
            this.bodyPanel.Controls.Add(this.usernameLabel);
            this.bodyPanel.Controls.Add(this.introLabel);
            this.bodyPanel.Controls.Add(this.welcomeLabel);
            this.bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bodyPanel.Location = new System.Drawing.Point(310, 0);
            this.bodyPanel.Name = "bodyPanel";
            this.bodyPanel.Size = new System.Drawing.Size(380, 460);
            this.bodyPanel.TabIndex = 0;
            //
            // statusLabel
            //
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(92)))), ((int)(((byte)(82)))));
            this.statusLabel.Location = new System.Drawing.Point(36, 387);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(300, 55);
            this.statusLabel.TabIndex = 7;
            this.statusLabel.Text = "First run: admin or cashier / demo1234";
            //
            // signInButton
            //
            this.signInButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(138)))), ((int)(((byte)(120)))));
            this.signInButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signInButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Location = new System.Drawing.Point(36, 326);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(300, 44);
            this.signInButton.TabIndex = 6;
            this.signInButton.Text = "Sign in";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);
            //
            // passwordTextBox
            //
            this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.passwordTextBox.Location = new System.Drawing.Point(36, 269);
            this.passwordTextBox.MaxLength = 128;
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(300, 34);
            this.passwordTextBox.TabIndex = 5;
            this.passwordTextBox.UseSystemPasswordChar = true;
            //
            // passwordLabel
            //
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.passwordLabel.Location = new System.Drawing.Point(36, 241);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(91, 23);
            this.passwordLabel.TabIndex = 4;
            this.passwordLabel.Text = "PASSWORD";
            //
            // usernameTextBox
            //
            this.usernameTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.usernameTextBox.Location = new System.Drawing.Point(36, 194);
            this.usernameTextBox.MaxLength = 50;
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(300, 34);
            this.usernameTextBox.TabIndex = 3;
            //
            // usernameLabel
            //
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.usernameLabel.Location = new System.Drawing.Point(36, 166);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(91, 23);
            this.usernameLabel.TabIndex = 2;
            this.usernameLabel.Text = "USERNAME";
            //
            // introLabel
            //
            this.introLabel.AutoSize = true;
            this.introLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.introLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.introLabel.Location = new System.Drawing.Point(36, 106);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(232, 25);
            this.introLabel.TabIndex = 1;
            this.introLabel.Text = "Sign in to your shop workspace.";
            //
            // welcomeLabel
            //
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.welcomeLabel.Location = new System.Drawing.Point(32, 54);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(266, 60);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "Welcome back.";
            //
            // LoginForm
            //
            this.AcceptButton = this.signInButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 460);
            this.Controls.Add(this.bodyPanel);
            this.Controls.Add(this.heroPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Foss Coffee | Staff sign in";
            this.heroPanel.ResumeLayout(false);
            this.heroPanel.PerformLayout();
            this.bodyPanel.ResumeLayout(false);
            this.bodyPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel heroPanel;
        private System.Windows.Forms.Label captionLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Panel bodyPanel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label introLabel;
        private System.Windows.Forms.Label welcomeLabel;
    }
}
