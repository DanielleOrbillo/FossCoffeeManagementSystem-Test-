using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class MenuPage : PageBase
    {
        private static readonly string[] SizeNames = { "Grande", "Eiffel", BundleSize.BundleName, "Solo" };
        private static readonly int[] SizeOunces = { 16, 22, 12, 12 };
        private static readonly decimal[] DefaultPrices = { 49, 59, 59, 39 };

        private readonly ProductRepository products = new ProductRepository();
        private readonly TextBox searchBox = Ui.TextBox("", 210);
        private readonly DataGridView grid = Ui.Grid();

        public MenuPage(User currentUser) : base(currentUser, AppModule.Menu)
        {
            TableLayoutPanel layout = Ui.Stack(2);
            FlowLayoutPanel toolbar = Ui.Toolbar();
            toolbar.Controls.Add(searchBox);
            toolbar.Controls.Add(Ui.Button("Search", RefreshData, Theme.Deep, 85));
            toolbar.Controls.Add(Ui.Button("+ Add drink", () => EditProduct(null), Theme.Green, 125));
            toolbar.Controls.Add(Ui.Button("Edit drink / prices", () => EditProduct(Ui.Selected<Product>(grid)), Theme.Deep, 165));
            toolbar.Controls.Add(Ui.Button("Add-on prices", EditAddOns, Theme.Deep, 135));
            searchBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter) Ui.Run(RefreshData);
            };
            Ui.AddRow(layout, toolbar, 52);

            Ui.Column(grid, "Name", "Drink", 120);
            Ui.Column(grid, "CategoryName", "Category", 80);
            grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsAvailable", Name = "IsAvailable", HeaderText = "Available", FillWeight = 40 });
            Ui.Column(grid, "StartingPrice", "Starting price", 60, Ui.MoneyFormat);
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) Ui.Run(() => EditProduct(Ui.Selected<Product>(grid)));
            };
            Ui.AddRow(layout, grid, -1);
            Controls.Add(layout);
        }

        public override string Title { get { return "Menu management"; } }
        public override string Subtitle { get { return "Add drinks, change prices, and hide drinks that are not available."; } }

        public override void RefreshData()
        {
            grid.DataSource = products.GetProducts(searchBox.Text, false);
        }

        private void EditProduct(Product selected)
        {
            Product product = selected == null ? null : products.GetById(selected.Id);
            List<Category> categories = products.GetCategories();

            using (var dialog = new FormDialog(product == null ? "Add drink" : "Edit drink", 480, 640))
            {
                TextBox name = Ui.TextBox(product == null ? "" : product.Name);
                name.MaxLength = 100;

                ComboBox category = Ui.Combo();
                category.Items.AddRange(categories.ToArray());
                category.SelectedItem = product == null ? categories.FirstOrDefault() : categories.FirstOrDefault(c => c.Id == product.CategoryId);
                category.Enabled = product == null;

                var available = new CheckBox { Text = "Available for sale", Checked = product == null || product.IsAvailable, AutoSize = true, Font = Theme.Font() };

                var priceInputs = new NumericUpDown[SizeNames.Length];
                dialog.AddField("Drink name", name);
                dialog.AddField("Category", category);
                dialog.AddField("Availability", available);
                for (int i = 0; i < SizeNames.Length; i++)
                {
                    ProductSize existing = product == null ? null : product.FindSize(SizeNames[i]);
                    priceInputs[i] = Ui.Number(existing == null ? DefaultPrices[i] : existing.Price, 0.01m, 99999m, 2);
                    dialog.AddField(SizeNames[i] + " price (PHP)", priceInputs[i]);
                }
                dialog.AddNote("Hot Brew only uses Solo. Other drinks use Grande, Eiffel and Buy 1 Take 1.");

                System.Action updateEnabledSizes = () =>
                {
                    var chosen = category.SelectedItem as Category;
                    bool hotBrew = chosen != null && chosen.Name == Product.HotBrewCategory;
                    for (int i = 0; i < SizeNames.Length; i++)
                        priceInputs[i].Enabled = hotBrew ? SizeNames[i] == "Solo" : SizeNames[i] != "Solo";
                };
                category.SelectedIndexChanged += (sender, e) => updateEnabledSizes();
                updateEnabledSizes();

                dialog.AddSaveButton("Save drink", () =>
                {
                    var chosen = category.SelectedItem as Category;
                    if (chosen == null) throw new BusinessRuleException("Choose a category.");

                    Product target = product ?? new Product(0, name.Text, chosen.Id, chosen.Name, available.Checked);
                    target.Name = name.Text;
                    target.IsAvailable = available.Checked;
                    for (int i = 0; i < SizeNames.Length; i++)
                    {
                        if (!priceInputs[i].Enabled) continue;
                        ProductSize size = target.FindSize(SizeNames[i]);
                        if (size == null)
                            target.AddSize(ProductSize.Create(0, SizeNames[i], SizeOunces[i], priceInputs[i].Value));
                        else
                            size.UpdatePrice(priceInputs[i].Value);
                    }
                    products.Save(target);
                    dialog.SaveAndClose();
                });
                dialog.AddCancelButton();
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshData();
            }
        }

        private void EditAddOns()
        {
            List<AddOn> addOns = products.GetAddOns();
            if (addOns.Count == 0) throw new BusinessRuleException("There are no add-ons yet.");

            using (var dialog = new FormDialog("Add-on prices", 460, 340))
            {
                ComboBox picker = Ui.Combo();
                picker.Items.AddRange(addOns.ToArray());
                NumericUpDown price = Ui.Number(addOns[0].Price, 0.01m, 99999m, 2);
                picker.SelectedIndexChanged += (sender, e) => price.Value = ((AddOn)picker.SelectedItem).Price;
                picker.SelectedIndex = 0;

                dialog.AddField("Add-on", picker);
                dialog.AddField("Price (PHP)", price);
                dialog.AddSaveButton("Save price", () =>
                {
                    var addOn = (AddOn)picker.SelectedItem;
                    addOn.UpdatePrice(price.Value);
                    products.UpdateAddOn(addOn);
                    dialog.SaveAndClose();
                });
                dialog.AddCancelButton();
                dialog.ShowDialog(this);
            }
        }
    }
}
