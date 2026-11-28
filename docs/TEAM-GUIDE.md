# Team Guide — Roles, Module Ownership & Defense Prep

The guidelines need one primary role per member, each with **real C# work they can explain and modify live**. This split gives every member their own folder or files. Fill in your names, then copy the table into section 07 of the project brief.

## Suggested ownership

| Role | Owns (files) | Feature to demo |
|---|---|---|
| **1 · Group Leader & Integrator** | `Program.cs`, `UI/Forms/MainForm.cs`, `UI/Pages/PageBase.cs`, `UI/Pages/TransactionsPage.cs`, `UI/Forms/ReceiptForm.cs`, `Services/AuthService.cs` | Login → role-based navigation → checkout → receipt (save TXT / print) |
| **2 · UI / Windows Forms Developer** | `UI/Forms/LoginForm*.cs`, `UI/Theme.cs`, `UI/Ui.cs`, `UI/Controls/*`, `UI/Pages/OrderPage.cs`, `UI/Pages/DashboardPage.cs` | POS screen (menu cards, customize dialog, cart) and the Overview dashboard |
| **3 · OOP & Feature Developer** | `Models/*` (User, Product, ProductSize, Order, OrderLine, Supply, Expense, ReportPeriod), `UI/Pages/CrudPage.cs`, `UI/Pages/MenuPage.cs` | Pricing rules, Buy 1 Take 1 polymorphism, menu management |
| **4 · Database Developer** | `Database/*.sql`, `Data/*` (Database, RepositoryBase, IRepository, all repositories), `UI/Pages/InventoryPage.cs` | Checkout transaction with stock deduction, inventory CRUD + restock, data surviving a restart |
| **5 · QA & Documentation** *(5-member groups)* | `UI/Pages/ExpensesPage.cs`, `Data/ExpenseRepository.cs`, `UI/Pages/ReportsPage.cs`, `docs/TEST-CASES.md`, README, PDF report | Expenses CRUD, sales reports + CSV export, running the test cases |

**4-member group:** Member 5's files go to Members 3 (Expenses) and 4 (Reports). Testing and the report become shared work.

Everyone must still understand the **whole flow**, because the instructor may ask anyone. Read section "Walk-through of one order" below together.

## Walk-through of one order (everyone should be able to explain this)

1. `Program.Main` calls `Database.Initialize()`, which creates the database and tables if they're missing, then shows `LoginForm`.
2. `LoginForm` calls `AuthService.Login`. It loads the stored hash through `UserRepository` and checks it with `PasswordHasher.Verify`. Then `User.Create` returns an **`Admin` or a `Cashier`** object.
3. `MainForm` builds the sidebar from `user.CanAccess(module)`. That method is **polymorphic**, so a cashier never sees manager pages.
4. On `OrderPage`, choosing a drink builds an **`OrderLine`**. Its constructor validates quantity and add-ons, and its `LineTotal` property calculates the price. The line goes into the **`Order`** object, which the page can't modify directly.
5. **Complete order** calls `SaleRepository.Checkout(order, user)`. Inside **one SQL transaction**, it:
   - checks the `RequestID`, so a retry can't create a duplicate sale,
   - re-checks every price against the database,
   - loads the auto-used supplies and calls `supply.Consume(supply.RequiredFor(order))`, which throws if stock is too low,
   - inserts `Sales`, `SaleItems` and `SaleItemAddOns`, then updates `Supplies`,
   - commits. If anything fails, it rolls back and nothing is saved.
6. `MainForm` opens Transactions and the receipt, which `Sale.ToReceiptText()` builds.

## Likely defense questions, with where to point

**"Show me encapsulation."** Open `Models/Supply.cs`. The fields are `private`, and the `Quantity` setter throws if the value is negative. The only way to add stock is `Restock()`, which rejects zero or negative amounts.

**"Where is inheritance and why?"** In `Models/User.cs`, `Admin` and `Cashier` extend the abstract `User`. They share Id and Username but answer `CanAccess` differently. Also in `ProductSize.cs`, `BundleSize` extends `ProductSize`, because Buy 1 Take 1 is a size that gives 2 cups.

**"Where is polymorphism?"** `CupsPerUnit` is `virtual` in `ProductSize` and overridden in `BundleSize`. `OrderLine.Cups` simply calls `size.CupsPerUnit * quantity`, and the right answer comes out without an `if`. Another example: `MainForm.ShowPage` treats every screen as a `PageBase`.

**"What is an interface here?"** `Data/IRepository.cs`. `CrudPage<T>` only uses `IRepository<T>`, so the same page code runs both Expenses and Inventory.

**"Why not put the SQL in the button?"** The guidelines forbid it, and it would mix concerns. Buttons call a model or a repository. All SQL sits in `Data/`, and all rules sit in `Models/`.

**"How do you stop SQL injection?"** Every query uses `SqlParameter` (`Param("@name", value)`). User text is never concatenated into SQL.

**"What happens if the app closes in the middle of a sale?"** The transaction is never committed, so SQL Server rolls it back and no half-saved sale exists.

**"Prove the data is saved."** Make a sale, close the app, reopen it, and open Transactions. Or show the rows in SQL Server Object Explorer.

**"Add a new field / change a rule live."** Practice small changes in your own module. For example: change the low-stock rule in `Supply.IsLowStock`, add a new expense category in `Expense.CommonCategories`, or change the minimum password length in `AuthService`.
