USE FossCoffeeDB;
GO
SELECT COUNT(*) AS ProductCount FROM Products;
SELECT COUNT(*) AS AddOnCount FROM AddOns;
SELECT TOP 20 SaleID, ReceiptNumber, SaleDateTime, Subtotal, Total, Status FROM Sales ORDER BY SaleID DESC;
DECLARE @Latest INT = (SELECT MAX(SaleID) FROM Sales);
SELECT * FROM SaleItems WHERE SaleID=@Latest;
SELECT a.* FROM SaleItemAddOns a JOIN SaleItems i ON a.SaleItemID=i.SaleItemID WHERE i.SaleID=@Latest;
SELECT s.SaleID,s.Total,SUM(i.LineTotal) AS CalculatedTotal FROM Sales s JOIN SaleItems i ON i.SaleID=s.SaleID GROUP BY s.SaleID,s.Total HAVING s.Total<>SUM(i.LineTotal);
