using System;

namespace FossCoffee.Models
{
    public class Expense
    {
        public static readonly string[] CommonCategories =
        {
            "Ingredients", "Supplies", "Packaging", "Ice", "Salary", "Utilities", "Rent", "Other"
        };

        private int id;
        private DateTime expenseDate;
        private string category;
        private string description;
        private decimal amount;

        public Expense(DateTime expenseDate, string category, string description, decimal amount)
            : this(0, expenseDate, category, description, amount)
        {
        }

        public Expense(int id, DateTime expenseDate, string category, string description, decimal amount)
        {
            this.id = id;
            ExpenseDate = expenseDate;
            Category = category;
            Description = description;
            Amount = amount;
        }

        public int Id
        {
            get { return id; }
            internal set { id = value; }
        }

        public DateTime ExpenseDate
        {
            get { return expenseDate; }
            set
            {
                if (value.Date > DateTime.Today)
                    throw new BusinessRuleException("Expense date cannot be in the future.");
                expenseDate = value.Date;
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length == 0 || trimmed.Length > 50)
                    throw new BusinessRuleException("Enter a category (up to 50 characters).");
                category = trimmed;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length > 150)
                    throw new BusinessRuleException("Description must be 150 characters or fewer.");
                description = trimmed;
            }
        }

        public decimal Amount
        {
            get { return amount; }
            set
            {
                if (value <= 0)
                    throw new BusinessRuleException("Amount must be greater than zero.");
                amount = value;
            }
        }
    }
}
