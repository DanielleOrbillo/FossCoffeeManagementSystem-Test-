using System;
using System.Collections.Generic;
using System.Linq;

namespace FossCoffee.Models
{
    public sealed class ReportPeriod
    {
        private ReportPeriod(string label, DateTime start, DateTime end)
        {
            if (end.Date < start.Date)
                throw new BusinessRuleException("End date must be on or after the start date.");
            Label = label;
            Start = start.Date;
            End = end.Date;
        }

        public string Label { get; private set; }
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public DateTime EndExclusive { get { return End.AddDays(1); } }

        public static ReportPeriod Today()
        {
            return new ReportPeriod("Today", DateTime.Today, DateTime.Today);
        }

        public static ReportPeriod ThisWeek()
        {
            DateTime today = DateTime.Today;
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime monday = today.AddDays(-daysSinceMonday);
            return new ReportPeriod("This week", monday, monday.AddDays(6));
        }

        public static ReportPeriod ThisMonth()
        {
            DateTime first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return new ReportPeriod("This month", first, first.AddMonths(1).AddDays(-1));
        }

        public static ReportPeriod Custom(DateTime start, DateTime end)
        {
            return new ReportPeriod("Custom", start, end);
        }
    }

    public sealed class DailySales
    {
        public DailySales(DateTime date, int transactions, decimal grossSales)
        {
            Date = date;
            Transactions = transactions;
            GrossSales = grossSales;
        }

        public DateTime Date { get; private set; }
        public int Transactions { get; private set; }
        public decimal GrossSales { get; private set; }
    }

    public sealed class SalesReport
    {
        private readonly List<DailySales> days;

        public SalesReport(ReportPeriod period, IEnumerable<DailySales> days, decimal expenses)
        {
            Period = period;
            this.days = days.ToList();
            Expenses = expenses;
        }

        public ReportPeriod Period { get; private set; }
        public IReadOnlyList<DailySales> Days { get { return days.AsReadOnly(); } }
        public decimal Expenses { get; private set; }
        public decimal GrossSales { get { return days.Sum(d => d.GrossSales); } }
        public int Transactions { get { return days.Sum(d => d.Transactions); } }
        public decimal EstimatedProfit { get { return GrossSales - Expenses; } }
    }
}
