using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public class ProductRepository : RepositoryBase
    {
        public List<Category> GetCategories()
        {
            return Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryID")
                .AsEnumerable()
                .Select(r => new Category((int)r["CategoryID"], (string)r["CategoryName"]))
                .ToList();
        }

        public List<Product> GetProducts(string search, bool availableOnly)
        {
            DataTable productRows = Query(
                "SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName, p.IsAvailable " +
                "FROM Products p JOIN Categories c ON c.CategoryID = p.CategoryID " +
                "WHERE (@all = 1 OR p.IsAvailable = 1) AND (p.ProductName LIKE @q OR c.CategoryName LIKE @q) " +
                "ORDER BY p.CategoryID, p.ProductName",
                Param("@all", availableOnly ? 0 : 1), Param("@q", Contains(search)));

            var products = productRows.AsEnumerable().Select(MapProduct).ToDictionary(p => p.Id);
            if (products.Count == 0) return new List<Product>();

            DataTable sizeRows = Query("SELECT PriceID, ProductID, SizeName, Ounces, Price FROM ProductPrices ORDER BY PriceID");
            foreach (DataRow row in sizeRows.Rows)
            {
                Product product;
                if (products.TryGetValue((int)row["ProductID"], out product))
                    product.AddSize(MapSize(row));
            }
            return products.Values.ToList();
        }

        public Product GetById(int id)
        {
            DataTable rows = Query(
                "SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName, p.IsAvailable " +
                "FROM Products p JOIN Categories c ON c.CategoryID = p.CategoryID WHERE p.ProductID = @id",
                Param("@id", id));
            if (rows.Rows.Count == 0) throw new BusinessRuleException("That drink no longer exists.");

            Product product = MapProduct(rows.Rows[0]);
            foreach (DataRow row in Query("SELECT PriceID, ProductID, SizeName, Ounces, Price FROM ProductPrices WHERE ProductID = @id ORDER BY PriceID", Param("@id", id)).Rows)
                product.AddSize(MapSize(row));
            return product;
        }

        public int Save(Product product)
        {
            if (product.Sizes.Count == 0)
                throw new BusinessRuleException("A drink needs at least one size and price.");

            using (SqlConnection connection = Database.OpenConnection())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    int id = product.Id;
                    if (id == 0)
                    {
                        id = Convert.ToInt32(ScalarIn(connection, transaction,
                            "INSERT Products(CategoryID, ProductName, IsAvailable) OUTPUT INSERTED.ProductID VALUES(@c, @n, @a)",
                            Param("@c", product.CategoryId), Param("@n", product.Name), Param("@a", product.IsAvailable)));
                    }
                    else
                    {
                        ExecuteIn(connection, transaction,
                            "UPDATE Products SET ProductName = @n, IsAvailable = @a WHERE ProductID = @id",
                            Param("@n", product.Name), Param("@a", product.IsAvailable), Param("@id", id));
                    }

                    foreach (ProductSize size in product.Sizes)
                    {
                        if (size.Id == 0)
                            ExecuteIn(connection, transaction,
                                "INSERT ProductPrices(ProductID, SizeName, Ounces, Price) VALUES(@p, @s, @o, @price)",
                                Param("@p", id), Param("@s", size.SizeName), Param("@o", size.Ounces), Param("@price", size.Price));
                        else
                            ExecuteIn(connection, transaction,
                                "UPDATE ProductPrices SET Price = @price WHERE PriceID = @id AND ProductID = @p",
                                Param("@price", size.Price), Param("@id", size.Id), Param("@p", id));
                    }

                    transaction.Commit();
                    return id;
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    transaction.Rollback();
                    throw new BusinessRuleException("A drink with that name already exists in this category.");
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<AddOn> GetAddOns()
        {
            return Query("SELECT AddOnID, AddOnName, Price FROM AddOns ORDER BY AddOnID")
                .AsEnumerable()
                .Select(r => new AddOn((int)r["AddOnID"], (string)r["AddOnName"], (decimal)r["Price"]))
                .ToList();
        }

        public void UpdateAddOn(AddOn addOn)
        {
            Execute("UPDATE AddOns SET Price = @p WHERE AddOnID = @id", Param("@p", addOn.Price), Param("@id", addOn.Id));
        }

        private static Product MapProduct(DataRow row)
        {
            return new Product(
                (int)row["ProductID"],
                (string)row["ProductName"],
                (int)row["CategoryID"],
                (string)row["CategoryName"],
                (bool)row["IsAvailable"]);
        }

        private static ProductSize MapSize(DataRow row)
        {
            return ProductSize.Create(
                (int)row["PriceID"],
                (string)row["SizeName"],
                (int)row["Ounces"],
                (decimal)row["Price"]);
        }
    }
}
