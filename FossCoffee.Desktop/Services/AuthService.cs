using FossCoffee.Data;
using FossCoffee.Models;

namespace FossCoffee.Services
{
    public class AuthService
    {
        public const string DefaultPassword = "demo1234";
        public const int MinimumPasswordLength = 8;

        private readonly UserRepository users;
        private readonly PasswordHasher hasher;

        public AuthService() : this(new UserRepository(), new PasswordHasher())
        {
        }

        public AuthService(UserRepository users, PasswordHasher hasher)
        {
            this.users = users;
            this.hasher = hasher;
        }

        public void EnsureDefaultAccounts()
        {
            if (users.HasAnyUsers()) return;
            users.Add("admin", hasher.Hash(DefaultPassword), Admin.DatabaseRole);
            users.Add("cashier", hasher.Hash(DefaultPassword), Cashier.DatabaseRole);
        }

        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                throw new BusinessRuleException("Enter your username and password.");
            StoredAccount account = users.FindByUsername(username);
            if (account == null || !hasher.Verify(password, account.PasswordHash))
                return null;
            return account.User;
        }

        public void ChangePassword(User user, string currentPassword, string newPassword, string repeatPassword)
        {
            if (newPassword != repeatPassword)
                throw new BusinessRuleException("The new passwords do not match.");
            if (newPassword == null || newPassword.Length < MinimumPasswordLength || newPassword.Length > 128)
                throw new BusinessRuleException("Use " + MinimumPasswordLength + " to 128 characters for the new password.");
            if (Login(user.Username, currentPassword) == null)
                throw new BusinessRuleException("Your current password is incorrect.");
            users.UpdatePasswordHash(user.Id, hasher.Hash(newPassword));
        }
    }
}
