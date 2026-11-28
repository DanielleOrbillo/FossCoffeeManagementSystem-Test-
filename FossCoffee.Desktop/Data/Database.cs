using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FossCoffee.Data
{
    public static class Database
    {
        public const string DatabaseName = "FossCoffeeDB";

        private static readonly string[] CoreTables =
        {
            "Categories", "Products", "ProductPrices", "AddOns", "Sales",
            "SaleItems", "SaleItemAddOns", "Expenses", "Users"
        };

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["FossCoffee"];
                if (setting == null)
                    throw new InvalidOperationException("The FossCoffee connection string is missing from App.config.");
                return setting.ConnectionString;
            }
        }

        public static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static void Initialize()
        {
            CreateDatabaseIfMissing();
            using (SqlConnection connection = OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    if (CountCoreTables(connection, transaction) == 0)
                        RunScript(connection, transaction, "Setup.sql");
                    RunScript(connection, transaction, "Upgrade.sql");
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private static void CreateDatabaseIfMissing()
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            if (!string.Equals(builder.InitialCatalog, DatabaseName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Initial Catalog in App.config must be " + DatabaseName + ".");
            builder.InitialCatalog = "master";
            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                using (var check = new SqlCommand("SELECT DB_ID(@name)", connection))
                {
                    check.Parameters.AddWithValue("@name", DatabaseName);
                    if (check.ExecuteScalar() != DBNull.Value) return;
                }
                using (var create = new SqlCommand("CREATE DATABASE " + DatabaseName, connection))
                    create.ExecuteNonQuery();
            }
        }

        private static int CountCoreTables(SqlConnection connection, SqlTransaction transaction)
        {
            string names = string.Join(",", CoreTables.Select(t => "'" + t + "'"));
            using (var command = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name IN (" + names + ")", connection, transaction))
                return Convert.ToInt32(command.ExecuteScalar());
        }

        private static void RunScript(SqlConnection connection, SqlTransaction transaction, string fileName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException("Database script not found. Rebuild the project so the Database folder is copied.", path);

            string script = File.ReadAllText(path);
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (string batch in batches)
            {
                string sql = batch.Trim();
                if (sql.Length == 0 || IsDatabaseSwitch(sql)) continue;
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.CommandTimeout = 60;
                    command.ExecuteNonQuery();
                }
            }
        }

        private static bool IsDatabaseSwitch(string sql)
        {
            return sql.StartsWith("USE ", StringComparison.OrdinalIgnoreCase)
                || sql.IndexOf("CREATE DATABASE", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
