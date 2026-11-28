using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class DashboardPage : PageBase
    {
        private readonly ReportRepository reports = new ReportRepository();
        private readonly SaleRepository sales = new SaleRepository();
        private readonly SupplyRepository supplies = new SupplyRepository();

        private readonly MetricCard salesCard = new MetricCard("Today's sales");
        private readonly MetricCard ordersCard = new MetricCard("Orders today");
        private readonly MetricCard expensesCard = new MetricCard("Expenses today");
        private readonly MetricCard profitCard = new MetricCard("Est. profit today", true);
        private readonly MetricCard stockCard = new MetricCard("Low-stock supplies");
        private readonly DataGridView recentGrid = Ui.Grid();
        private readonly DataGridView lowStockGrid = Ui.Grid();

        public DashboardPage(User currentUser) : base(currentUser, AppModule.Overview)
        {
            TableLayoutPanel layout = Ui.Stack(4);

            FlowLayoutPanel toolbar = Ui.Toolbar();
            toolbar.Controls.Add(Ui.Button("Refresh", RefreshData, Theme.Deep, 100));
            Ui.AddRow(layout, toolbar, 50);
            Ui.AddRow(layout, MetricCard.Row(salesCard, ordersCard, expensesCard, profitCard, stockCard), 95);

            var labels = new TableLayoutPanel { ColumnCount = 2, RowCount = 1 };
            labels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            labels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            labels.Controls.Add(Ui.Label("Recent orders", 12, true, Theme.Deep), 0, 0);
            labels.Controls.Add(Ui.Label("Supplies to restock", 12, true, Theme.Deep), 1, 0);
            Ui.AddRow(layout, labels, 36);

            Ui.Column(recentGrid, "ReceiptNumber", "Receipt", 110);
            Ui.Column(recentGrid, "SoldAt", "Time", 80, Ui.DateTimeFormat);
            Ui.Column(recentGrid, "Cashier", "Cashier", 50);
            Ui.Column(recentGrid, "Total", "Total", 55, Ui.MoneyFormat);

            Ui.Column(lowStockGrid, "Name", "Supply", 100);
            Ui.Column(lowStockGrid, "Quantity", "On hand", 50, "#,##0.##");
            Ui.Column(lowStockGrid, "Unit", "Unit", 40);
            Ui.Column(lowStockGrid, "StockStatus", "Status", 60);

            var grids = new TableLayoutPanel { ColumnCount = 2, RowCount = 1 };
            grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            recentGrid.Margin = new Padding(0, 0, 10, 0);
            grids.Controls.Add(recentGrid, 0, 0);
            grids.Controls.Add(lowStockGrid, 1, 0);
            Ui.AddRow(layout, grids, -1);

            Controls.Add(layout);
        }

        public override string Title { get { return "Overview"; } }
        public override string Subtitle { get { return "Today at Foss Coffee at a glance."; } }

        public override void RefreshData()
        {
            SalesReport today = reports.GetReport(ReportPeriod.Today());
            List<Supply> lowStock = supplies.GetLowStock();

            salesCard.Value = Peso.Format(today.GrossSales);
            ordersCard.Value = today.Transactions.ToString();
            expensesCard.Value = Peso.Format(today.Expenses);
            profitCard.Value = Peso.Format(today.EstimatedProfit);
            stockCard.Value = lowStock.Count == 0 ? "All good" : lowStock.Count + " item(s)";

            recentGrid.DataSource = sales.GetRecent(15);
            lowStockGrid.DataSource = lowStock;
        }
    }
}
