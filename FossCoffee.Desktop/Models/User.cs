using System;

namespace FossCoffee.Models
{
    public enum AppModule
    {
        Overview,
        NewOrder,
        Transactions,
        Expenses,
        Reports,
        Menu,
        Inventory,
        Account
    }

    public abstract class User
    {
        private readonly int id;
        private readonly string username;

        protected User(int id, string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.", "username");
            this.id = id;
            this.username = username.Trim();
        }

        public int Id { get { return id; } }
        public string Username { get { return username; } }

        public abstract string RoleName { get; }
        public abstract AppModule HomeModule { get; }
        public abstract bool CanAccess(AppModule module);

        public void Require(AppModule module)
        {
            if (!CanAccess(module))
                throw new AccessDeniedException(RoleName + " accounts cannot open this page.");
        }

        public static User Create(int id, string username, string role)
        {
            if (role == Admin.DatabaseRole) return new Admin(id, username);
            if (role == Cashier.DatabaseRole) return new Cashier(id, username);
            throw new ArgumentException("Unknown user role: " + role);
        }
    }

    public sealed class Admin : User
    {
        public const string DatabaseRole = "Admin";

        public Admin(int id, string username) : base(id, username)
        {
        }

        public override string RoleName { get { return "Manager"; } }
        public override AppModule HomeModule { get { return AppModule.Overview; } }

        public override bool CanAccess(AppModule module)
        {
            return true;
        }
    }

    public sealed class Cashier : User
    {
        public const string DatabaseRole = "Cashier";

        public Cashier(int id, string username) : base(id, username)
        {
        }

        public override string RoleName { get { return "Cashier"; } }
        public override AppModule HomeModule { get { return AppModule.NewOrder; } }

        public override bool CanAccess(AppModule module)
        {
            return module == AppModule.NewOrder
                || module == AppModule.Transactions
                || module == AppModule.Account;
        }
    }
}
