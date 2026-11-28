using System.ComponentModel;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Forms;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class TransactionsPage : PageBase
    {
        private readonly SaleRepository sales = new SaleRepository();
        private readonly TextBox searchBox = Ui.TextBox("", 260);
        private readonly DataGridView grid = Ui.Grid();

        public TransactionsPage(User currentUser) : base(currentUser, AppModule.Transactions)
        {
            TableLayoutPanel layout = Ui.Stack(2);
            FlowLayoutPanel toolbar = Ui.Toolbar();
            toolbar.Controls.Add(Ui.Label("Receipt or cashier", 10, true));
            toolbar.Controls.Add(searchBox);
            toolbar.Controls.Add(Ui.Button("Search", RefreshData, Theme.Deep, 85));
            toolbar.Controls.Add(Ui.Button("View receipt", ViewSelected, Theme.Green, 140));
            searchBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter) Ui.Run(RefreshData);
            };
            Ui.AddRow(layout, toolbar, 52);

            Ui.Column(grid, "ReceiptNumber", "Receipt", 120);
            Ui.Column(grid, "SoldAt", "Date and time", 80, Ui.DateTimeFormat);
            Ui.Column(grid, "Cashier", "Cashier", 55);
            Ui.Column(grid, "Subtotal", "Drinks", 55, Ui.MoneyFormat);
            Ui.Column(grid, "Total", "Total", 55, Ui.MoneyFormat);
            Ui.Column(grid, "Status", "Status", 50);
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) Ui.Run(ViewSelected);
            };
            Ui.AddRow(layout, grid, -1);
            Controls.Add(layout);
        }

        public override string Title { get { return "Transactions"; } }
        public override string Subtitle { get { return "Saved orders and their receipts. Double-click a row to open it."; } }

        public override void RefreshData()
        {
            grid.DataSource = sales.Search(searchBox.Text);
        }

        private void ViewSelected()
        {
            ShowReceipt(Ui.Selected<Sale>(grid).Id);
        }

        public void ShowReceipt(int saleId)
        {
            using (var receipt = new ReceiptForm(sales.GetSale(saleId)))
                receipt.ShowDialog(this);
        }
    }
}
