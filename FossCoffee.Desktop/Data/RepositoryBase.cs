using System;
using System.Data;
using System.Data.SqlClient;

namespace FossCoffee.Data
{
    public abstract class RepositoryBase
    {
        protected static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        protected static string Contains(string search)
        {
            string safe = (search ?? "").Trim()
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");
            return "%" + safe + "%";
        }

        protected DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.OpenConnection())
                return QueryIn(connection, null, sql, parameters);
        }

        protected int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.OpenConnection())
                return ExecuteIn(connection, null, sql, parameters);
        }

        protected object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Database.OpenConnection())
                return ScalarIn(connection, null, sql, parameters);
        }

        protected static DataTable QueryIn(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
            using (var adapter = new SqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        protected static int ExecuteIn(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
                return command.ExecuteNonQuery();
        }

        protected static object ScalarIn(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = CreateCommand(connection, transaction, sql, parameters))
                return command.ExecuteScalar();
        }

        private static SqlCommand CreateCommand(SqlConnection connection, SqlTransaction transaction, string sql, SqlParameter[] parameters)
        {
            var command = new SqlCommand(sql, connection, transaction);
            command.CommandTimeout = 30;
            if (parameters != null) command.Parameters.AddRange(parameters);
            return command;
        }
    }
}
