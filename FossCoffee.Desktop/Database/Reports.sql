USE FossCoffeeDB;
GO
-- Half-open date range: start inclusive; end exclusive.
DECLARE @StartDate DATE = CAST(GETDATE() AS DATE), @EndDate DATE = DATEADD(DAY,1,CAST(GETDATE() AS DATE));
SELECT CAST(SaleDateTime AS DATE) AS SalesDate, SUM(Total) AS TotalSales, COUNT(*) AS TotalTransactions
FROM Sales WHERE Status='Completed' AND SaleDateTime>=@StartDate AND SaleDateTime<@EndDate GROUP BY CAST(SaleDateTime AS DATE);
SELECT COALESCE(SUM(Amount),0) AS TotalExpenses FROM Expenses WHERE ExpenseDate>=@StartDate AND ExpenseDate<@EndDate;
SELECT COALESCE((SELECT SUM(Total) FROM Sales WHERE Status='Completed' AND SaleDateTime>=@StartDate AND SaleDateTime<@EndDate),0) - COALESCE((SELECT SUM(Amount) FROM Expenses WHERE ExpenseDate>=@StartDate AND ExpenseDate<@EndDate),0) AS EstimatedProfit;
