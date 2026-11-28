using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using FossCoffee.Models;

namespace FossCoffee.Data
{
    public class ExpenseRepository : RepositoryBase, IRepository<Expense>
    {
        private const string SelectColumns = "SELECT ExpenseID, ExpenseDate, Category, Description, Amount FROM Expenses";

        public List<Expense> Search(string text)
        {
            DataTable table = Query(
                SelectColumns + " WHERE Category LIKE @q OR ISNULL(Description, '') LIKE @q ORDER BY ExpenseDate DESC, ExpenseID DESC",
                Param("@q", Contains(text)));
            return table.AsEnumerable().Select(Map).ToList();
        }

        public Expense GetById(int id)
        {
            DataTable table = Query(SelectColumns + " WHERE ExpenseID = @id", Param("@id", id));
            if (table.Rows.Count == 0) throw new BusinessRuleException("That expense no longer exists.");
            return Map(table.Rows[0]);
        }

        public void Add(Expense expense)
        {
            object id = Scalar(
                "INSERT Expenses(ExpenseDate, Category, Description, Amount) OUTPUT INSERTED.ExpenseID VALUES(@d, @c, @n, @a)",
                Param("@d", expense.ExpenseDate), Param("@c", expense.Category),
                Param("@n", expense.Description), Param("@a", expense.Amount));
            expense.Id = Convert.ToInt32(id);
        }

        public void Update(Expense expense)
        {
            int rows = Execute(
                "UPDATE Expenses SET ExpenseDate = @d, Category = @c, Description = @n, Amount = @a WHERE ExpenseID = @id",
                Param("@d", expense.ExpenseDate), Param("@c", expense.Category),
                Param("@n", expense.Description), Param("@a", expense.Amount), Param("@id", expense.Id));
            if (rows == 0) throw new BusinessRuleException("That expense no longer exists.");
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM Expenses WHERE ExpenseID = @id", Param("@id", id));
        }

        private static Expense Map(DataRow row)
        {
            return new Expense(
                (int)row["ExpenseID"],
                (DateTime)row["ExpenseDate"],
                (string)row["Category"],
                row["Description"] as string,
                (decimal)row["Amount"]);
        }
    }
}
