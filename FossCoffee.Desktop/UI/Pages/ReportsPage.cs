using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class ReportsPage : PageBase
    {
        private readonly ReportRepository reports = new ReportRepository();
        private readonly ComboBox periodPicker = Ui.Combo(130);
        private readonly DateTimePicker startPicker = Ui.DatePicker(DateTime.Today);
        private readonly DateTimePicker endPicker = Ui.DatePicker(DateTime.Today);
        private readonly MetricCard grossCard = new MetricCard("Gross sales");
        private readonly MetricCard expensesCard = new MetricCard("Expenses");
        private readonly MetricCard profitCard = new MetricCard("Est. profit", true);
        private readonly MetricCard ordersCard = new MetricCard("Transactions");
        private readonly SalesChart chart = new SalesChart();
        private readonly DataGridView grid = Ui.Grid();
        private SalesReport current;

        public ReportsPage(User currentUser) : base(currentUser, AppModule.Reports)
        {
            TableLayoutPanel layout = Ui.Stack(5);

            FlowLayoutPanel toolbar = Ui.Toolbar();
            periodPicker.Items.AddRange(new object[] { "Today", "This week", "This month", "Custom" });
            periodPicker.SelectedIndexChanged += (sender, e) => Ui.Run(PeriodChanged);
            toolbar.Controls.Add(periodPicker);
            toolbar.Controls.Add(startPicker);
            toolbar.Controls.Add(Ui.Label("to"));
            toolbar.Controls.Add(endPicker);
            toolbar.Controls.Add(Ui.Button("Apply", LoadReport, Theme.Green, 80));
            toolbar.Controls.Add(Ui.Button("Export CSV", ExportCsv, Theme.Deep, 120));
            Ui.AddRow(layout, toolbar, 52);

            Ui.AddRow(layout, MetricCard.Row(grossCard, expensesCard, profitCard, ordersCard), 95);
            Ui.AddRow(layout, chart, 170);
            Ui.AddRow(layout, Ui.Label("Estimated profit = completed sales − recorded expenses for the same dates.", 9, false, Theme.Muted), 28);

            Ui.Column(grid, "Date", "Date", 60, Ui.DateFormat);
            Ui.Column(grid, "Transactions", "Transactions", 50);
            Ui.Column(grid, "GrossSales", "Gross sales", 60, Ui.MoneyFormat);
            Ui.AddRow(layout, grid, -1);
            Controls.Add(layout);
        }

        public override string Title { get { return "Sales reports"; } }
        public override string Subtitle { get { return "Sales, expenses and estimated profit for any period."; } }

        public override void RefreshData()
        {
            if (periodPicker.SelectedIndex < 0) periodPicker.SelectedIndex = 0;
            else LoadReport();
        }

        private ReportPeriod SelectedPeriod()
        {
            switch (periodPicker.SelectedIndex)
            {
                case 0: return ReportPeriod.Today();
                case 1: return ReportPeriod.ThisWeek();
                case 2: return ReportPeriod.ThisMonth();
                default: return ReportPeriod.Custom(startPicker.Value, endPicker.Value);
            }
        }

        private void PeriodChanged()
        {
            bool custom = periodPicker.SelectedIndex == 3;
            startPicker.Enabled = custom;
            endPicker.Enabled = custom;
            if (!custom)
            {
                ReportPeriod period = SelectedPeriod();
                startPicker.Value = period.Start;
                endPicker.Value = period.End;
            }
            LoadReport();
        }

        private void LoadReport()
        {
            current = reports.GetReport(SelectedPeriod());
            grossCard.Value = Peso.Format(current.GrossSales);
            expensesCard.Value = Peso.Format(current.Expenses);
            profitCard.Value = Peso.Format(current.EstimatedProfit);
            ordersCard.Value = current.Transactions.ToString();
            chart.SetData(current.Days);
            grid.DataSource = current.Days;
        }

        private void ExportCsv()
        {
            if (current == null) return;
            using (var save = new SaveFileDialog { Filter = "CSV report|*.csv", FileName = "Foss-Sales-" + current.Period.Start.ToString("yyyyMMdd") + ".csv" })
            {
                if (save.ShowDialog(this) != DialogResult.OK) return;
                var csv = new StringBuilder();
                csv.AppendLine("Date,Transactions,Gross sales (PHP)");
                foreach (DailySales day in current.Days)
                    csv.AppendLine(day.Date.ToString("yyyy-MM-dd") + "," + day.Transactions + "," + Peso.Plain(day.GrossSales));
                csv.AppendLine();
                csv.AppendLine("Period," + current.Period.Start.ToString("yyyy-MM-dd") + " to " + current.Period.End.ToString("yyyy-MM-dd"));
                csv.AppendLine("Gross sales,," + Peso.Plain(current.GrossSales));
                csv.AppendLine("Expenses,," + Peso.Plain(current.Expenses));
                csv.AppendLine("Estimated profit,," + Peso.Plain(current.EstimatedProfit));
                File.WriteAllText(save.FileName, csv.ToString(), new UTF8Encoding(true));
                Ui.Info("Report saved.");
            }
        }
    }
}
