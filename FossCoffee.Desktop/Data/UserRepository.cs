using System;
using System.Data;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public sealed class StoredAccount
    {
        public StoredAccount(User user, string passwordHash)
        {
            User = user;
            PasswordHash = passwordHash;
        }

        public User User { get; private set; }
        public string PasswordHash { get; private set; }
    }

    public class UserRepository : RepositoryBase
    {
        public bool HasAnyUsers()
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users")) > 0;
        }

        public StoredAccount FindByUsername(string username)
        {
            DataTable rows = Query(
                "SELECT UserID, Username, PasswordHash, UserRole FROM Users WHERE Username = @u",
                Param("@u", (username ?? "").Trim()));
            if (rows.Rows.Count != 1) return null;
            DataRow row = rows.Rows[0];
            User user = User.Create((int)row["UserID"], (string)row["Username"], (string)row["UserRole"]);
            return new StoredAccount(user, (string)row["PasswordHash"]);
        }

        public void Add(string username, string passwordHash, string role)
        {
            Execute("INSERT Users(Username, PasswordHash, UserRole) VALUES(@u, @p, @r)",
                Param("@u", username), Param("@p", passwordHash), Param("@r", role));
        }

        public void UpdatePasswordHash(int userId, string passwordHash)
        {
            Execute("UPDATE Users SET PasswordHash = @p WHERE UserID = @id", Param("@p", passwordHash), Param("@id", userId));
        }
    }
}
