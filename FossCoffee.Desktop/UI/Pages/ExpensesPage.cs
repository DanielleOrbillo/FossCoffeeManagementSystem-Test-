using System;
using System.ComponentModel;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class ExpensesPage : CrudPage<Expense>
    {
        public ExpensesPage(User currentUser) : base(currentUser, AppModule.Expenses, new ExpenseRepository())
        {
        }

        public override string Title { get { return "Expenses"; } }
        public override string Subtitle { get { return "Track the costs of running the shop."; } }
        protected override string ItemName { get { return "expense"; } }

        protected override int GetId(Expense item)
        {
            return item.Id;
        }

        protected override void ConfigureColumns(DataGridView grid)
        {
            Ui.Column(grid, "ExpenseDate", "Date", 60, Ui.DateFormat);
            Ui.Column(grid, "Category", "Category", 70);
            Ui.Column(grid, "Description", "Description", 140);
            Ui.Column(grid, "Amount", "Amount", 60, Ui.MoneyFormat);
        }

        protected override Expense ShowEditor(Expense existing)
        {
            Expense result = null;
            using (var dialog = new FormDialog(existing == null ? "Add expense" : "Edit expense", 470, 480))
            {
                DateTimePicker date = Ui.DatePicker(existing == null ? DateTime.Today : existing.ExpenseDate);
                date.MaxDate = DateTime.Today;

                ComboBox category = Ui.Combo();
                category.DropDownStyle = ComboBoxStyle.DropDown;
                category.MaxLength = 50;
                category.Items.AddRange(Expense.CommonCategories);
                category.Text = existing == null ? "Supplies" : existing.Category;

                TextBox description = Ui.TextBox(existing == null ? "" : existing.Description);
                description.MaxLength = 150;

                NumericUpDown amount = Ui.Number(existing == null ? 100 : existing.Amount, 0.01m, 99999999.99m, 2);

                dialog.AddField("Expense date", date);
                dialog.AddField("Category", category);
                dialog.AddField("Description", description);
                dialog.AddField("Amount (PHP)", amount);
                dialog.AddSaveButton("Save expense", () =>
                {
                    if (existing == null)
                    {
                        result = new Expense(date.Value, category.Text, description.Text, amount.Value);
                    }
                    else
                    {
                        existing.ExpenseDate = date.Value;
                        existing.Category = category.Text;
                        existing.Description = description.Text;
                        existing.Amount = amount.Value;
                        result = existing;
                    }
                    dialog.SaveAndClose();
                });
                dialog.AddCancelButton();
                return dialog.ShowDialog(this) == DialogResult.OK ? result : null;
            }
        }
    }
}
