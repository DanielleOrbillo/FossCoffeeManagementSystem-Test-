using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class InventoryPage : CrudPage<Supply>
    {
        private static readonly string[] CupSizeChoices = { "All drinks", "12 oz cups only", "16 oz cups only", "22 oz cups only" };
        private static readonly int?[] CupSizeValues = { null, 12, 16, 22 };

        private readonly SupplyRepository supplies;

        public InventoryPage(User currentUser) : this(currentUser, new SupplyRepository())
        {
        }

        private InventoryPage(User currentUser, SupplyRepository supplies) : base(currentUser, AppModule.Inventory, supplies)
        {
            this.supplies = supplies;
        }

        public override string Title { get { return "Inventory"; } }
        public override string Subtitle { get { return "Supplies on hand. Cups, lids and straws are deducted automatically on every sale."; } }
        protected override string ItemName { get { return "supply"; } }

        protected override int GetId(Supply item)
        {
            return item.Id;
        }

        protected override void ConfigureColumns(DataGridView grid)
        {
            Ui.Column(grid, "Name", "Supply", 120);
            Ui.Column(grid, "Quantity", "On hand", 55, "#,##0.##");
            Ui.Column(grid, "Unit", "Unit", 40);
            Ui.Column(grid, "ReorderLevel", "Reorder at", 55, "#,##0.##");
            Ui.Column(grid, "StockStatus", "Status", 60);
            Ui.Column(grid, "UsagePerCup", "Used per cup", 60, "#,##0.##");
            Ui.Column(grid, "CupOunces", "Cup size (oz)", 60);
        }

        protected override void AddToolbarButtons(FlowLayoutPanel toolbar)
        {
            toolbar.Controls.Add(Ui.Button("Restock", Restock, Theme.Green, 100));
        }

        protected override Color? RowColor(Supply item)
        {
            if (item.Quantity == 0) return Theme.Pink;
            if (item.IsLowStock) return Theme.Cream;
            return null;
        }

        private void Restock()
        {
            Supply supply = SelectedItem;
            using (var dialog = new FormDialog("Restock " + supply.Name, 440, 330))
            {
                NumericUpDown amount = Ui.Number(1, 0.01m, 999999m, 2);
                dialog.AddNote("Currently on hand: " + supply.Quantity.ToString("#,##0.##") + " " + supply.Unit);
                dialog.AddField("Amount received (" + supply.Unit + ")", amount);
                dialog.AddSaveButton("Add to stock", () =>
                {
                    supplies.Restock(supply.Id, amount.Value);
                    dialog.SaveAndClose();
                });
                dialog.AddCancelButton();
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshData();
            }
        }

        protected override Supply ShowEditor(Supply existing)
        {
            Supply result = null;
            using (var dialog = new FormDialog(existing == null ? "Add supply" : "Edit supply", 480, 620))
            {
                TextBox name = Ui.TextBox(existing == null ? "" : existing.Name);
                name.MaxLength = 60;
                TextBox unit = Ui.TextBox(existing == null ? "pcs" : existing.Unit);
                unit.MaxLength = 20;
                NumericUpDown quantity = Ui.Number(existing == null ? 0 : existing.Quantity, 0, 999999m, 2);
                NumericUpDown reorder = Ui.Number(existing == null ? 10 : existing.ReorderLevel, 0, 999999m, 2);
                NumericUpDown usage = Ui.Number(existing == null ? 0 : existing.UsagePerCup, 0, 100m, 2);
                ComboBox cupSize = Ui.Combo();
                cupSize.Items.AddRange(CupSizeChoices);
                int index = existing == null ? 0 : System.Array.IndexOf(CupSizeValues, existing.CupOunces);
                cupSize.SelectedIndex = index < 0 ? 0 : index;

                dialog.AddField("Supply name", name);
                dialog.AddField("Unit (pcs, L, kg, bags)", unit);
                dialog.AddField("Quantity on hand", quantity);
                dialog.AddField("Warn when stock falls to", reorder);
                dialog.AddField("Used per cup sold (0 = not automatic)", usage);
                dialog.AddField("Applies to", cupSize);
                dialog.AddNote("Example: 16 oz Cups → 1 per cup, 16 oz cups only. Dome Lids → 1 per cup, all drinks.");
                dialog.AddSaveButton("Save supply", () =>
                {
                    int? ounces = CupSizeValues[cupSize.SelectedIndex];
                    if (existing == null)
                    {
                        result = new Supply(0, name.Text, unit.Text, quantity.Value, reorder.Value, usage.Value, ounces);
                    }
                    else
                    {
                        existing.Name = name.Text;
                        existing.Unit = unit.Text;
                        existing.Quantity = quantity.Value;
                        existing.ReorderLevel = reorder.Value;
                        existing.UsagePerCup = usage.Value;
                        existing.CupOunces = ounces;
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
