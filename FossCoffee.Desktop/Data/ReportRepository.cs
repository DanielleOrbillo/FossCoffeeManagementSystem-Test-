using System;
using System.Data;
using System.Linq;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public class ReportRepository : RepositoryBase
    {
        public SalesReport GetReport(ReportPeriod period)
        {
            DataTable rows = Query(
                "SELECT CAST(SaleDateTime AS date) AS SaleDate, COUNT(*) AS Transactions, SUM(Total) AS Gross " +
                "FROM Sales WHERE Status = 'Completed' AND SaleDateTime >= @s AND SaleDateTime < @e " +
                "GROUP BY CAST(SaleDateTime AS date) ORDER BY SaleDate",
                Param("@s", period.Start), Param("@e", period.EndExclusive));

            var days = rows.AsEnumerable().Select(r => new DailySales(
                (DateTime)r["SaleDate"], (int)r["Transactions"], (decimal)r["Gross"]));

            decimal expenses = Convert.ToDecimal(Scalar(
                "SELECT COALESCE(SUM(Amount), 0) FROM Expenses WHERE ExpenseDate >= @s AND ExpenseDate < @e",
                Param("@s", period.Start), Param("@e", period.EndExclusive)));

            return new SalesReport(period, days, expenses);
        }
    }
}
