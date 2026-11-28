USE FossCoffeeDB;
GO
IF COL_LENGTH('dbo.Sales', 'CashierUsername') IS NULL
    ALTER TABLE dbo.Sales ADD CashierUsername NVARCHAR(50) NULL;
GO
IF OBJECT_ID('dbo.Supplies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Supplies(
        SupplyID INT IDENTITY PRIMARY KEY,
        SupplyName NVARCHAR(60) NOT NULL UNIQUE,
        Unit NVARCHAR(20) NOT NULL,
        Quantity DECIMAL(12,2) NOT NULL CHECK (Quantity >= 0),
        ReorderLevel DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (ReorderLevel >= 0),
        UsagePerCup DECIMAL(8,2) NOT NULL DEFAULT 0 CHECK (UsagePerCup >= 0),
        CupOunces INT NULL CHECK (CupOunces > 0));

    INSERT dbo.Supplies(SupplyName, Unit, Quantity, ReorderLevel, UsagePerCup, CupOunces) VALUES
        (N'12 oz Cups', N'pcs', 300, 50, 1, 12),
        (N'16 oz Cups', N'pcs', 300, 50, 1, 16),
        (N'22 oz Cups', N'pcs', 200, 40, 1, 22),
        (N'Dome Lids', N'pcs', 600, 100, 1, NULL),
        (N'Straws', N'pcs', 600, 100, 1, NULL),
        (N'Coffee Beans', N'kg', 5, 1, 0, NULL),
        (N'Fresh Milk', N'L', 20, 5, 0, NULL),
        (N'Ice', N'bags', 10, 3, 0, NULL);
END
GO
