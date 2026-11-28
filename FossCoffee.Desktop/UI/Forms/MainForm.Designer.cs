namespace FossCoffee.UI.Forms
{
    partial class MainForm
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
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.navigationPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.staffPanel = new System.Windows.Forms.Panel();
            this.signOutButton = new System.Windows.Forms.Button();
            this.staffLabel = new System.Windows.Forms.Label();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.taglineLabel = new System.Windows.Forms.Label();
            this.brandLabel = new System.Windows.Forms.Label();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.workspacePanel = new System.Windows.Forms.Panel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.pageSubtitleLabel = new System.Windows.Forms.Label();
            this.pageTitleLabel = new System.Windows.Forms.Label();
            this.sidebarPanel.SuspendLayout();
            this.staffPanel.SuspendLayout();
            this.brandPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // sidebarPanel
            //
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(92)))), ((int)(((byte)(82)))));
            this.sidebarPanel.Controls.Add(this.navigationPanel);
            this.sidebarPanel.Controls.Add(this.staffPanel);
            this.sidebarPanel.Controls.Add(this.brandPanel);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(224, 780);
            this.sidebarPanel.TabIndex = 1;
            //
            // navigationPanel
            //
            this.navigationPanel.AutoScroll = true;
            this.navigationPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navigationPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navigationPanel.Location = new System.Drawing.Point(0, 110);
            this.navigationPanel.Name = "navigationPanel";
            this.navigationPanel.Padding = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.navigationPanel.Size = new System.Drawing.Size(224, 545);
            this.navigationPanel.TabIndex = 0;
            this.navigationPanel.WrapContents = false;
            //
            // staffPanel
            //
            this.staffPanel.Controls.Add(this.signOutButton);
            this.staffPanel.Controls.Add(this.staffLabel);
            this.staffPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.staffPanel.Location = new System.Drawing.Point(0, 655);
            this.staffPanel.Name = "staffPanel";
            this.staffPanel.Size = new System.Drawing.Size(224, 125);
            this.staffPanel.TabIndex = 1;
            //
            // signOutButton
            //
            this.signOutButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(138)))), ((int)(((byte)(120)))));
            this.signOutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signOutButton.FlatAppearance.BorderSize = 0;
            this.signOutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signOutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.signOutButton.ForeColor = System.Drawing.Color.White;
            this.signOutButton.Location = new System.Drawing.Point(15, 65);
            this.signOutButton.Name = "signOutButton";
            this.signOutButton.Size = new System.Drawing.Size(193, 40);
            this.signOutButton.TabIndex = 1;
            this.signOutButton.Text = "Sign out";
            this.signOutButton.UseVisualStyleBackColor = false;
            this.signOutButton.Click += new System.EventHandler(this.signOutButton_Click);
            //
            // staffLabel
            //
            this.staffLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.staffLabel.ForeColor = System.Drawing.Color.White;
            this.staffLabel.Location = new System.Drawing.Point(17, 10);
            this.staffLabel.Name = "staffLabel";
            this.staffLabel.Size = new System.Drawing.Size(190, 48);
            this.staffLabel.TabIndex = 0;
            this.staffLabel.Text = "Staff";
            //
            // brandPanel
            //
            this.brandPanel.Controls.Add(this.taglineLabel);
            this.brandPanel.Controls.Add(this.brandLabel);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(224, 110);
            this.brandPanel.TabIndex = 2;
            //
            // taglineLabel
            //
            this.taglineLabel.AutoSize = true;
            this.taglineLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.taglineLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(180)))), ((int)(((byte)(177)))));
            this.taglineLabel.Location = new System.Drawing.Point(20, 61);
            this.taglineLabel.Name = "taglineLabel";
            this.taglineLabel.Size = new System.Drawing.Size(120, 23);
            this.taglineLabel.TabIndex = 1;
            this.taglineLabel.Text = "SHOP MANAGER";
            //
            // brandLabel
            //
            this.brandLabel.AutoSize = true;
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.brandLabel.ForeColor = System.Drawing.Color.White;
            this.brandLabel.Location = new System.Drawing.Point(16, 22);
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.Size = new System.Drawing.Size(190, 45);
            this.brandLabel.TabIndex = 0;
            this.brandLabel.Text = "FOSS COFFEE";
            //
            // mainPanel
            //
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.mainPanel.Controls.Add(this.workspacePanel);
            this.mainPanel.Controls.Add(this.headerPanel);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(224, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(1096, 780);
            this.mainPanel.TabIndex = 0;
            //
            // workspacePanel
            //
            this.workspacePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workspacePanel.Location = new System.Drawing.Point(0, 94);
            this.workspacePanel.Name = "workspacePanel";
            this.workspacePanel.Padding = new System.Windows.Forms.Padding(22, 16, 22, 18);
            this.workspacePanel.Size = new System.Drawing.Size(1096, 686);
            this.workspacePanel.TabIndex = 1;
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.pageSubtitleLabel);
            this.headerPanel.Controls.Add(this.pageTitleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1096, 94);
            this.headerPanel.TabIndex = 0;
            //
            // pageSubtitleLabel
            //
            this.pageSubtitleLabel.AutoSize = true;
            this.pageSubtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pageSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.pageSubtitleLabel.Location = new System.Drawing.Point(27, 58);
            this.pageSubtitleLabel.Name = "pageSubtitleLabel";
            this.pageSubtitleLabel.Size = new System.Drawing.Size(66, 23);
            this.pageSubtitleLabel.TabIndex = 1;
            this.pageSubtitleLabel.Text = "Subtitle";
            //
            // pageTitleLabel
            //
            this.pageTitleLabel.AutoSize = true;
            this.pageTitleLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.pageTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.pageTitleLabel.Location = new System.Drawing.Point(24, 10);
            this.pageTitleLabel.Name = "pageTitleLabel";
            this.pageTitleLabel.Size = new System.Drawing.Size(90, 50);
            this.pageTitleLabel.TabIndex = 0;
            this.pageTitleLabel.Text = "Page";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 780);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Foss Coffee | Order, Sales & Inventory";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.sidebarPanel.ResumeLayout(false);
            this.staffPanel.ResumeLayout(false);
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.FlowLayoutPanel navigationPanel;
        private System.Windows.Forms.Panel staffPanel;
        private System.Windows.Forms.Button signOutButton;
        private System.Windows.Forms.Label staffLabel;
        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Label taglineLabel;
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel workspacePanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label pageSubtitleLabel;
        private System.Windows.Forms.Label pageTitleLabel;
    }
}
