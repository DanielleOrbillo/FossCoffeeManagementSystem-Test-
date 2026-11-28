# Foss Coffee — Order, Sales & Inventory System

A C# Windows Forms desktop app for a Foss Coffee branch. Cashiers take orders and print receipts. Managers also track supplies, expenses, the menu and sales reports. Everything is saved in a SQL Server LocalDB database, so records are still there after the app is closed and reopened.

OOP Final Project · .NET Framework 4.8 · C# 7.3 · WinForms · SQL Server LocalDB (ADO.NET)

## 1. Requirements

- Windows 10 or 11
- Visual Studio 2022 or newer with the **.NET desktop development** workload
- **.NET Framework 4.8 targeting pack** (Visual Studio Installer → Individual components)
- **SQL Server Express LocalDB** (Visual Studio Installer → Individual components → search "LocalDB")

No NuGet packages are needed.

## 2. Run it

1. Clone the repo or download the ZIP and extract it to a normal folder (not inside OneDrive if possible).
2. Open **`FossCoffee.sln`** in Visual Studio.
3. Press **F5**.
4. On the first run the app creates the `FossCoffeeDB` database, all tables, the menu, the starting inventory and two accounts. It never deletes existing data.

| Account | Username | First-run password | Can open |
|---|---|---|---|
| Manager | `admin` | `demo1234` | Everything |
| Cashier | `cashier` | `demo1234` | New order, Transactions, Account |

**Already ran the old version?** That's fine. On startup, `Database/Upgrade.sql` adds the new `Supplies` table and the `Sales.CashierUsername` column to your existing database without touching your data.

**If LocalDB will not start:** open Command Prompt and run `sqllocaldb create MSSQLLocalDB` and then `sqllocaldb start MSSQLLocalDB`.

**To see the data:** View → SQL Server Object Explorer → `(localdb)\MSSQLLocalDB` → Databases → `FossCoffeeDB`.

## 3. Features

| Module | What it does | Who |
|---|---|---|
| **Overview** | Today's sales, orders, expenses, estimated profit, low-stock warnings, recent orders | Manager |
| **New order (POS)** | Search and filter the menu, choose size or Buy 1 Take 1, add-ons, quantity; edit the cart; checkout saved in one SQL transaction | Both |
| **Transactions** | Search past orders, open the receipt, save it as TXT or print it | Both |
| **Inventory** | Full CRUD for supplies, restock, low-stock highlighting. Cups, lids and straws are **deducted automatically on every sale**, and a sale is blocked when stock runs out | Manager |
| **Expenses** | Full CRUD for shop expenses | Manager |
| **Sales reports** | Today / this week / this month / custom range, chart, estimated profit, CSV export | Manager |
| **Menu management** | Add drinks, edit prices per size, hide unavailable drinks, edit add-on prices | Manager |
| **Account** | Change password (stored as salted PBKDF2 hashes, never plain text) | Both |

## 4. Project structure

```
FossCoffee.sln
FossCoffee.Desktop/
├── Program.cs              Starts the app: database setup → login → main window
├── App.config              LocalDB connection string
├── Database/               Setup.sql (new DB), Upgrade.sql (safe to re-run), Reports.sql, Verify.sql
├── Models/                 Business objects and rules — no SQL, no UI
├── Data/                   Everything that talks to SQL Server
├── Services/               Login and password hashing
└── UI/
    ├── Forms/              LoginForm, MainForm (open in the Designer), ReceiptForm
    ├── Pages/              One screen per module
    └── Controls/           Reusable pieces: dialog, metric card, chart, cup drawing
```

How a click flows through the layers:

```
Button in a Page  →  Model object (validates the rule)  →  Repository (runs parameterized SQL)  →  FossCoffeeDB
```

## 5. Where the OOP concepts are

| Concept | Where to point during the defense |
|---|---|
| **Encapsulation** | `Models/Supply.cs`: private fields, and the `Quantity` setter rejects negative stock. `Models/Order.cs`: the line list is private and exposed read-only, so the only way to change it is `Add`, `RemoveAt` or `ChangeQuantity`. |
| **Constructors** | `Models/Expense.cs` has two constructors, one chaining to the other with `: this(...)`. Every model validates in its constructor. `AuthService` has a default constructor that chains to one that takes its dependencies. |
| **Inheritance** | `Admin` and `Cashier` inherit from `User`. `BundleSize` inherits from `ProductSize`. Every repository inherits from `RepositoryBase`. Every screen inherits from `PageBase`. `ExpensesPage` and `InventoryPage` inherit from `CrudPage<T>`. `AccessDeniedException` inherits from `BusinessRuleException`, which inherits from `Exception`. |
| **Polymorphism** | `User.CanAccess()` is overridden, so the same call allows a manager and blocks a cashier. `ProductSize.CupsPerUnit` returns 1, but `BundleSize` overrides it to 2, so inventory deduction for Buy 1 Take 1 needs no `if`. `MainForm` handles every screen as a `PageBase`. |
| **Abstraction / interface** | `IRepository<T>` (Search, GetById, Add, Update, Delete) is implemented by `ExpenseRepository` and `SupplyRepository`. `CrudPage<T>` only knows the interface, so one class runs the CRUD screen for both. |
| **Separation of concerns** | Click handlers are a few lines long. Rules live in `Models/`, SQL lives in `Data/`. |

## 6. Database

The original 9 tables are `Categories`, `Products`, `ProductPrices`, `AddOns`, `Sales`, `SaleItems`, `SaleItemAddOns`, `Expenses` and `Users`. Two changes are new:

- **`Supplies`**: `SupplyName`, `Unit`, `Quantity`, `ReorderLevel`, `UsagePerCup`, and `CupOunces` (NULL means all drinks)
- **`Sales.CashierUsername`**: which staff account made the sale

Design choices worth knowing for the defense:
- **All SQL uses parameters** (`@name`), so typed text can never become SQL (no SQL injection).
- **Checkout is one transaction.** The sale, its items, its add-ons and the stock deduction are saved together, or none of them are.
- **Prices are checked again at checkout.** If a manager changes a price while a cashier has the drink in the cart, the cashier is told to re-add it.
- **`RequestID` makes checkout safe to retry.** If the connection drops mid-save, pressing Retry can't create a duplicate sale.
- **Receipts keep snapshots of names and prices.** Old receipts don't change when the menu changes.

## 7. Acceptance test (run before the presentation)

See `docs/TEST-CASES.md` for the full list. The quick version:

1. Sign in as `admin`. Overview should show ₱0.00 on a fresh database.
2. New order: Iced Mocha, Grande (₱49), with Coffee Jelly (₱15) and quantity 2 → line total **₱128**. Add Strawberry, Buy 1 Take 1 (₱59), quantity 1 → total **₱187**, **4 cups**.
3. Complete the order. Transactions opens with the receipt.
4. Inventory: 16 oz Cups dropped by 2, 12 oz Cups by 2, Dome Lids and Straws by 4.
5. **Close the app and open it again.** The sale, the receipt and the new stock levels are still there.
6. Expenses: add ₱30 → Sales reports for Today shows gross ₱187, expenses ₱30, profit ₱157. Edit the expense, then delete it.
7. Sign out, then sign in as `cashier`. Only New order, Transactions and Account are visible.
