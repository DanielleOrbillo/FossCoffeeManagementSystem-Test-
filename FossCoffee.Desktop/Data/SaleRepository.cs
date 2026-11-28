using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public class SaleRepository : RepositoryBase
    {
        private const string SaleColumns =
            "SELECT SaleID, ReceiptNumber, SaleDateTime, Subtotal, Total, Status, CashierUsername FROM Sales";

        public int Checkout(Order order, User cashier)
        {
            order.EnsureReadyForCheckout();

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    object existing = ScalarIn(connection, transaction,
                        "SELECT SaleID FROM Sales WITH (UPDLOCK, HOLDLOCK) WHERE RequestID = @r",
                        Param("@r", order.RequestId));
                    if (existing != null)
                    {
                        transaction.Commit();
                        return (int)existing;
                    }

                    foreach (OrderLine line in order.Lines)
                        VerifyPrices(connection, transaction, line);

                    List<Supply> supplies = SupplyRepository.LoadForUpdate(connection, transaction);
                    foreach (Supply supply in supplies)
                        supply.Consume(supply.RequiredFor(order));

                    int saleId = InsertSale(connection, transaction, order, cashier);
                    foreach (OrderLine line in order.Lines)
                        InsertLine(connection, transaction, saleId, line);
                    foreach (Supply supply in supplies)
                        SupplyRepository.SaveQuantity(connection, transaction, supply);

                    transaction.Commit();
                    return saleId;
                }
                catch
                {
                    try { transaction.Rollback(); } catch (InvalidOperationException) { }
                    throw;
                }
            }
        }

        public List<Sale> Search(string receipt)
        {
            DataTable table = Query(
                SaleColumns + " WHERE ReceiptNumber LIKE @q OR ISNULL(CashierUsername, '') LIKE @q ORDER BY SaleDateTime DESC, SaleID DESC",
                Param("@q", Contains(receipt)));
            return table.AsEnumerable().Select(MapSale).ToList();
        }

        public List<Sale> GetRecent(int count)
        {
            DataTable table = Query(
                "SELECT TOP (@n) SaleID, ReceiptNumber, SaleDateTime, Subtotal, Total, Status, CashierUsername FROM Sales ORDER BY SaleDateTime DESC, SaleID DESC",
                Param("@n", count));
            return table.AsEnumerable().Select(MapSale).ToList();
        }

        public Sale GetSale(int id)
        {
            DataTable saleRows = Query(SaleColumns + " WHERE SaleID = @id", Param("@id", id));
            if (saleRows.Rows.Count == 0) throw new BusinessRuleException("That sale could not be found.");
            Sale sale = MapSale(saleRows.Rows[0]);

            DataTable itemRows = Query(
                "SELECT SaleItemID, ProductNameSnapshot, SizeNameSnapshot, Quantity, UnitPrice, LineTotal FROM SaleItems WHERE SaleID = @id ORDER BY SaleItemID",
                Param("@id", id));
            DataTable addOnRows = Query(
                "SELECT a.SaleItemID, a.AddOnNameSnapshot, a.Quantity, a.UnitPrice FROM SaleItemAddOns a " +
                "JOIN SaleItems i ON i.SaleItemID = a.SaleItemID WHERE i.SaleID = @id ORDER BY a.SaleItemAddOnID",
                Param("@id", id));

            foreach (DataRow row in itemRows.Rows)
            {
                var item = new SaleItem(
                    (string)row["ProductNameSnapshot"], (string)row["SizeNameSnapshot"],
                    (int)row["Quantity"], (decimal)row["UnitPrice"], (decimal)row["LineTotal"]);
                int itemId = (int)row["SaleItemID"];
                foreach (DataRow addOn in addOnRows.AsEnumerable().Where(a => (int)a["SaleItemID"] == itemId))
                    item.AddAddOn(new SaleAddOn((string)addOn["AddOnNameSnapshot"], (int)addOn["Quantity"], (decimal)addOn["UnitPrice"]));
                sale.AddItem(item);
            }
            return sale;
        }

        private static void VerifyPrices(SqlConnection connection, SqlTransaction transaction, OrderLine line)
        {
            DataTable current = QueryIn(connection, transaction,
                "SELECT pr.Price FROM Products p JOIN ProductPrices pr ON pr.ProductID = p.ProductID " +
                "WHERE p.IsAvailable = 1 AND p.ProductID = @p AND pr.PriceID = @id",
                Param("@p", line.Product.Id), Param("@id", line.Size.Id));
            if (current.Rows.Count != 1 || (decimal)current.Rows[0]["Price"] != line.Size.Price)
                throw new BusinessRuleException(line.Product.Name + " changed or is no longer available. Remove it and add it again.");

            foreach (AddOn addOn in line.AddOns)
            {
                object price = ScalarIn(connection, transaction, "SELECT Price FROM AddOns WHERE AddOnID = @id", Param("@id", addOn.Id));
                if (price == null || (decimal)price != addOn.Price)
                    throw new BusinessRuleException("The price of " + addOn.Name + " changed. Remove the drink and add it again.");
            }
        }

        private static int InsertSale(SqlConnection connection, SqlTransaction transaction, Order order, User cashier)
        {
            string receipt = "FC-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-" + order.RequestId.Substring(0, 4).ToUpperInvariant();
            return (int)ScalarIn(connection, transaction,
                "INSERT Sales(ReceiptNumber, Subtotal, Total, Status, RequestID, CashierUsername) OUTPUT INSERTED.SaleID " +
                "VALUES(@n, @s, @t, 'Completed', @r, @c)",
                Param("@n", receipt), Param("@s", order.Subtotal), Param("@t", order.Total),
                Param("@r", order.RequestId), Param("@c", cashier.Username));
        }

        private static void InsertLine(SqlConnection connection, SqlTransaction transaction, int saleId, OrderLine line)
        {
            int itemId = (int)ScalarIn(connection, transaction,
                "INSERT SaleItems(SaleID, ProductID, PriceID, Quantity, UnitPrice, LineTotal, ProductNameSnapshot, SizeNameSnapshot) " +
                "OUTPUT INSERTED.SaleItemID VALUES(@s, @p, @pr, @q, @u, @t, @n, @z)",
                Param("@s", saleId), Param("@p", line.Product.Id), Param("@pr", line.Size.Id), Param("@q", line.Quantity),
                Param("@u", line.Size.Price), Param("@t", line.LineTotal), Param("@n", line.Product.Name), Param("@z", line.Size.SizeName));

            foreach (AddOn addOn in line.AddOns)
                ExecuteIn(connection, transaction,
                    "INSERT SaleItemAddOns(SaleItemID, AddOnID, Quantity, UnitPrice, AddOnNameSnapshot) VALUES(@i, @a, @q, @p, @n)",
                    Param("@i", itemId), Param("@a", addOn.Id), Param("@q", line.AddOnQuantity * line.Quantity),
                    Param("@p", addOn.Price), Param("@n", addOn.Name));
        }

        private static Sale MapSale(DataRow row)
        {
            return new Sale(
                (int)row["SaleID"],
                (string)row["ReceiptNumber"],
                (DateTime)row["SaleDateTime"],
                (decimal)row["Subtotal"],
                (decimal)row["Total"],
                (string)row["Status"],
                row["CashierUsername"] as string);
        }
    }
}
