using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public class SupplyRepository : RepositoryBase, IRepository<Supply>
    {
        private const string SelectColumns =
            "SELECT SupplyID, SupplyName, Unit, Quantity, ReorderLevel, UsagePerCup, CupOunces FROM Supplies";

        public List<Supply> Search(string text)
        {
            DataTable table = Query(SelectColumns + " WHERE SupplyName LIKE @q ORDER BY SupplyName", Param("@q", Contains(text)));
            return table.AsEnumerable().Select(Map).ToList();
        }

        public List<Supply> GetLowStock()
        {
            DataTable table = Query(SelectColumns + " WHERE Quantity <= ReorderLevel ORDER BY Quantity, SupplyName");
            return table.AsEnumerable().Select(Map).ToList();
        }

        public Supply GetById(int id)
        {
            DataTable table = Query(SelectColumns + " WHERE SupplyID = @id", Param("@id", id));
            if (table.Rows.Count == 0) throw new BusinessRuleException("That supply no longer exists.");
            return Map(table.Rows[0]);
        }

        public void Add(Supply supply)
        {
            object id = Scalar(
                "INSERT Supplies(SupplyName, Unit, Quantity, ReorderLevel, UsagePerCup, CupOunces) OUTPUT INSERTED.SupplyID VALUES(@n, @u, @q, @r, @p, @o)",
                Parameters(supply));
            supply.Id = Convert.ToInt32(id);
        }

        public void Update(Supply supply)
        {
            var parameters = Parameters(supply).ToList();
            parameters.Add(Param("@id", supply.Id));
            int rows = Execute(
                "UPDATE Supplies SET SupplyName = @n, Unit = @u, Quantity = @q, ReorderLevel = @r, UsagePerCup = @p, CupOunces = @o WHERE SupplyID = @id",
                parameters.ToArray());
            if (rows == 0) throw new BusinessRuleException("That supply no longer exists.");
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM Supplies WHERE SupplyID = @id", Param("@id", id));
        }

        public void Restock(int id, decimal amount)
        {
            Supply supply = GetById(id);
            supply.Restock(amount);
            Execute("UPDATE Supplies SET Quantity = @q WHERE SupplyID = @id", Param("@q", supply.Quantity), Param("@id", id));
        }

        internal static List<Supply> LoadForUpdate(SqlConnection connection, SqlTransaction transaction)
        {
            DataTable table = QueryIn(connection, transaction,
                "SELECT SupplyID, SupplyName, Unit, Quantity, ReorderLevel, UsagePerCup, CupOunces FROM Supplies WITH (UPDLOCK, HOLDLOCK) WHERE UsagePerCup > 0");
            return table.AsEnumerable().Select(Map).ToList();
        }

        internal static void SaveQuantity(SqlConnection connection, SqlTransaction transaction, Supply supply)
        {
            ExecuteIn(connection, transaction, "UPDATE Supplies SET Quantity = @q WHERE SupplyID = @id",
                Param("@q", supply.Quantity), Param("@id", supply.Id));
        }

        private static SqlParameter[] Parameters(Supply supply)
        {
            return new[]
            {
                Param("@n", supply.Name),
                Param("@u", supply.Unit),
                Param("@q", supply.Quantity),
                Param("@r", supply.ReorderLevel),
                Param("@p", supply.UsagePerCup),
                Param("@o", supply.CupOunces.HasValue ? (object)supply.CupOunces.Value : null)
            };
        }

        private static Supply Map(DataRow row)
        {
            return new Supply(
                (int)row["SupplyID"],
                (string)row["SupplyName"],
                (string)row["Unit"],
                (decimal)row["Quantity"],
                (decimal)row["ReorderLevel"],
                (decimal)row["UsagePerCup"],
                row["CupOunces"] == DBNull.Value ? (int?)null : (int)row["CupOunces"]);
        }
    }
}
