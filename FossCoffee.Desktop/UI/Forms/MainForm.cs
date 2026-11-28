using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Pages;

namespace FossCoffee.UI.Forms
{
    public partial class MainForm : Form
    {
        private static readonly AppModule[] NavigationOrder =
        {
            AppModule.Overview, AppModule.NewOrder, AppModule.Transactions, AppModule.Inventory,
            AppModule.Expenses, AppModule.Reports, AppModule.Menu, AppModule.Account
        };

        private readonly User currentUser;
        private readonly Order currentOrder = new Order();
        private readonly Dictionary<AppModule, Button> navigationButtons = new Dictionary<AppModule, Button>();
        private PageBase currentPage;

        public MainForm(User currentUser)
        {
            this.currentUser = currentUser;
            InitializeComponent();
            staffLabel.Text = currentUser.Username + "\n" + currentUser.RoleName;
            BuildNavigation();
            Load += (sender, e) => Ui.Run(() => ShowPage(currentUser.HomeModule));
            FormClosing += MainForm_FormClosing;
        }

        public bool SignedOut { get; private set; }

        private static string MenuLabel(AppModule module)
        {
            switch (module)
            {
                case AppModule.Overview: return "Overview";
                case AppModule.NewOrder: return "New order";
                case AppModule.Transactions: return "Transactions";
                case AppModule.Inventory: return "Inventory";
                case AppModule.Expenses: return "Expenses";
                case AppModule.Reports: return "Sales reports";
                case AppModule.Menu: return "Menu management";
                default: return "Account";
            }
        }

        private void BuildNavigation()
        {
            foreach (AppModule module in NavigationOrder)
            {
                if (!currentUser.CanAccess(module)) continue;
                AppModule target = module;
                Button button = Ui.Button(MenuLabel(module), () => ShowPage(target), Theme.Deep, 193);
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(12, 0, 0, 0);
                button.Height = 45;
                navigationPanel.Controls.Add(button);
                navigationButtons.Add(module, button);
            }
        }

        private PageBase CreatePage(AppModule module)
        {
            switch (module)
            {
                case AppModule.Overview: return new DashboardPage(currentUser);
                case AppModule.NewOrder:
                    var orderPage = new OrderPage(currentUser, currentOrder);
                    orderPage.OrderCompleted += OrderPage_OrderCompleted;
                    return orderPage;
                case AppModule.Transactions: return new TransactionsPage(currentUser);
                case AppModule.Inventory: return new InventoryPage(currentUser);
                case AppModule.Expenses: return new ExpensesPage(currentUser);
                case AppModule.Reports: return new ReportsPage(currentUser);
                case AppModule.Menu: return new MenuPage(currentUser);
                default: return new AccountPage(currentUser);
            }
        }

        private void ShowPage(AppModule module)
        {
            PageBase page = CreatePage(module);
            if (currentPage != null)
            {
                workspacePanel.Controls.Remove(currentPage);
                currentPage.Dispose();
            }
            currentPage = page;
            workspacePanel.Controls.Add(page);
            pageTitleLabel.Text = page.Title;
            pageSubtitleLabel.Text = page.Subtitle;
            foreach (KeyValuePair<AppModule, Button> pair in navigationButtons)
                pair.Value.BackColor = pair.Key == module ? Theme.Green : Theme.Deep;
            page.RefreshData();
        }

        private void OrderPage_OrderCompleted(int saleId)
        {
            BeginInvoke((Action)(() => Ui.Run(() =>
            {
                ShowPage(AppModule.Transactions);
                ((TransactionsPage)currentPage).ShowReceipt(saleId);
            })));
        }

        private void signOutButton_Click(object sender, EventArgs e)
        {
            SignedOut = true;
            Close();
            if (!IsDisposed && Visible) SignedOut = false;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!currentOrder.IsEmpty && !Ui.Confirm("There is an unsaved order. Close anyway?"))
                e.Cancel = true;
        }
    }
}
