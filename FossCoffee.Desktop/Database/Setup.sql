IF DB_ID('FossCoffeeDB') IS NULL CREATE DATABASE FossCoffeeDB;
GO
USE FossCoffeeDB;
GO
-- Run on a new database. Do not run against an existing installation.
CREATE TABLE Categories(CategoryID INT IDENTITY PRIMARY KEY, CategoryName NVARCHAR(50) NOT NULL UNIQUE, ParentCategoryID INT NULL REFERENCES Categories(CategoryID));
CREATE TABLE Products(ProductID INT IDENTITY PRIMARY KEY, CategoryID INT NOT NULL REFERENCES Categories(CategoryID), ProductName NVARCHAR(100) NOT NULL, IsAvailable BIT NOT NULL DEFAULT 1, UNIQUE(CategoryID,ProductName));
CREATE TABLE ProductPrices(PriceID INT IDENTITY PRIMARY KEY,ProductID INT NOT NULL REFERENCES Products(ProductID),SizeName NVARCHAR(30) NOT NULL,Ounces INT NOT NULL CHECK(Ounces>0),Price DECIMAL(10,2) NOT NULL CHECK(Price>0),UNIQUE(ProductID,SizeName),UNIQUE(ProductID,PriceID));
CREATE TABLE AddOns(AddOnID INT IDENTITY PRIMARY KEY,AddOnName NVARCHAR(50) NOT NULL UNIQUE,Price DECIMAL(10,2) NOT NULL CHECK(Price>0));
CREATE TABLE Sales(SaleID INT IDENTITY PRIMARY KEY,ReceiptNumber VARCHAR(30) NOT NULL UNIQUE,SaleDateTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),Subtotal DECIMAL(10,2) NOT NULL CHECK(Subtotal>=0),Total DECIMAL(10,2) NOT NULL CHECK(Total>=0),Status VARCHAR(20) NOT NULL DEFAULT 'Completed' CHECK(Status IN('Completed','Cancelled','Voided')),RequestID VARCHAR(80) NOT NULL UNIQUE);
CREATE TABLE SaleItems(SaleItemID INT IDENTITY PRIMARY KEY,SaleID INT NOT NULL REFERENCES Sales(SaleID),ProductID INT NOT NULL REFERENCES Products(ProductID),PriceID INT NOT NULL,Quantity INT NOT NULL CHECK(Quantity>0),UnitPrice DECIMAL(10,2) NOT NULL CHECK(UnitPrice>0),LineTotal DECIMAL(10,2) NOT NULL CHECK(LineTotal>=0),ProductNameSnapshot NVARCHAR(100) NOT NULL,SizeNameSnapshot NVARCHAR(30) NOT NULL,FOREIGN KEY(ProductID,PriceID) REFERENCES ProductPrices(ProductID,PriceID));
CREATE TABLE SaleItemAddOns(SaleItemAddOnID INT IDENTITY PRIMARY KEY,SaleItemID INT NOT NULL REFERENCES SaleItems(SaleItemID),AddOnID INT NOT NULL REFERENCES AddOns(AddOnID),Quantity INT NOT NULL CHECK(Quantity>0),UnitPrice DECIMAL(10,2) NOT NULL CHECK(UnitPrice>0),AddOnNameSnapshot NVARCHAR(50) NOT NULL,UNIQUE(SaleItemID,AddOnID));
CREATE TABLE Expenses(ExpenseID INT IDENTITY PRIMARY KEY,ExpenseDate DATE NOT NULL,Category NVARCHAR(50) NOT NULL,Description NVARCHAR(150) NULL,Amount DECIMAL(10,2) NOT NULL CHECK(Amount>0));
CREATE TABLE Users(UserID INT IDENTITY PRIMARY KEY,Username NVARCHAR(50) NOT NULL UNIQUE,PasswordHash VARCHAR(255) NOT NULL,UserRole VARCHAR(20) NOT NULL CHECK(UserRole IN('Admin','Cashier')));
CREATE INDEX IX_Sales_Date ON Sales(SaleDateTime,Status);
CREATE INDEX IX_Expenses_Date ON Expenses(ExpenseDate);
CREATE INDEX IX_SaleItems_Sale ON SaleItems(SaleID);
CREATE INDEX IX_SaleItemAddOns_Item ON SaleItemAddOns(SaleItemID);
GO
INSERT Categories(CategoryName) VALUES(N'Cold Brew'),(N'Non-Coffee Frappe'),(N'Coffee Frappe'),(N'Berry Chill'),(N'Matcha'),(N'Hot Brew');
INSERT Products(CategoryID,ProductName) VALUES
(1,N'Iced Americano'),(1,N'Iced Cappuccino'),(1,N'Americano Black'),(1,N'Iced Vanilla'),(1,N'Hazelnut Latte'),(1,N'Salted Caramel'),(1,N'Iced Mocha'),(1,N'White Mocha'),(1,N'Iced Caramel'),
(2,N'Chocolate'),(2,N'Chocolate Chip'),(2,N'Cookies & Cream'),(2,N'Vanilla Oreo'),(2,N'Vanilla'),(2,N'Strawberry & Cream'),(2,N'Blueberries & Cream'),(2,N'Mixed Berries & Cream'),(2,N'Mango & Cream'),
(3,N'Caramel Macchiato'),(3,N'Espresso'),(3,N'Cookies & Cream'),(3,N'Coffee Jelly'),(3,N'Black Forest'),(3,N'Java Chips'),(3,N'Dark Mocha'),(4,N'Strawberry'),(4,N'Blueberry'),(5,N'Matcha'),(6,N'Hot Brew');
INSERT ProductPrices(ProductID,SizeName,Ounces,Price)
SELECT p.ProductID,s.SizeName,s.Ounces,CASE WHEN p.CategoryID IN(1,4) THEN 49 WHEN p.CategoryID=2 THEN 59 ELSE 69 END+s.Extra
FROM Products p CROSS JOIN (VALUES(N'Grande',16,0),(N'Eiffel',22,10),(N'Buy 1 Take 1',12,10)) s(SizeName,Ounces,Extra) WHERE p.CategoryID<>6;
INSERT ProductPrices(ProductID,SizeName,Ounces,Price) SELECT ProductID,N'Solo',12,39 FROM Products WHERE CategoryID=6;
INSERT AddOns(AddOnName,Price) VALUES(N'Chocolate Chips',15),(N'Nata de Coco',15),(N'Coffee Jelly',15),(N'Whipped Cream',15),(N'2 pcs Oreo',15);
GO
