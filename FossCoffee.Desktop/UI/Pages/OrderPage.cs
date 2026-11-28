using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;
using FossCoffee.UI.Controls;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public class OrderPage : PageBase
    {
        private const string AllCategories = "All categories";

        private readonly ProductRepository productRepository = new ProductRepository();
        private readonly SaleRepository saleRepository = new SaleRepository();
        private readonly Order order;

        private List<Product> menu = new List<Product>();
        private List<AddOn> addOns = new List<AddOn>();
        private TextBox searchBox;
        private ComboBox categoryFilter;
        private FlowLayoutPanel cards;
        private DataGridView cartGrid;
        private Label countLabel;
        private Label totalLabel;
        private Button checkoutButton;
        private bool saving;
        private bool checkoutUncertain;

        public event Action<int> OrderCompleted;

        public OrderPage(User currentUser, Order order) : base(currentUser, AppModule.NewOrder)
        {
            this.order = order;
            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
            split.Controls.Add(BuildMenuPanel(), 0, 0);
            split.Controls.Add(BuildCartPanel(), 1, 0);
            Controls.Add(split);
        }

        public override string Title { get { return "New order"; } }
        public override string Subtitle { get { return "Select a drink, customize it, and complete the order."; } }

        public override void RefreshData()
        {
            menu = productRepository.GetProducts("", true);
            addOns = productRepository.GetAddOns();
            categoryFilter.Items.Clear();
            categoryFilter.Items.Add(AllCategories);
            foreach (Category category in productRepository.GetCategories())
                categoryFilter.Items.Add(category.Name);
            categoryFilter.SelectedIndex = 0;
            RenderCards();
            RefreshCart();
        }

        private Control BuildMenuPanel()
        {
            TableLayoutPanel left = Ui.Stack(3);
            left.Margin = new Padding(0, 0, 14, 0);

            FlowLayoutPanel filters = Ui.Toolbar();
            searchBox = Ui.TextBox("", 235);
            searchBox.MaxLength = 100;
            searchBox.TextChanged += (sender, e) => RenderCards();
            categoryFilter = Ui.Combo(180);
            categoryFilter.SelectedIndexChanged += (sender, e) => RenderCards();
            filters.Controls.Add(Ui.Label("Search", 10, true));
            filters.Controls.Add(searchBox);
            filters.Controls.Add(categoryFilter);
            Ui.AddRow(left, filters, 51);

            Ui.AddRow(left, Ui.Label("DRINK MENU  /  Choose your favorite", 12, true, Theme.Deep), 36);

            cards = new FlowLayoutPanel { AutoScroll = true, WrapContents = true, BackColor = Theme.Background };
            Ui.AddRow(left, cards, -1);
            return left;
        }

        private Control BuildCartPanel()
        {
            TableLayoutPanel right = Ui.Stack(5);
            right.BackColor = Color.White;
            right.Padding = new Padding(12);
            right.Margin = new Padding(0);

            Ui.AddRow(right, Ui.Label("Current order", 18, true, Theme.Deep), 43);
            countLabel = Ui.Label("", 10, false, Theme.Muted);
            Ui.AddRow(right, countLabel, 29);

            cartGrid = Ui.Grid();
            Ui.Column(cartGrid, "Drink", "Drink / size", 58);
            Ui.Column(cartGrid, "Qty", "Qty", 15);
            Ui.Column(cartGrid, "Amount", "Amount", 27);
            cartGrid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            cartGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            Ui.AddRow(right, cartGrid, -1);

            FlowLayoutPanel edits = Ui.Toolbar();
            edits.BackColor = Color.White;
            edits.Controls.Add(Ui.Button("−", () => ChangeQuantity(-1), Theme.Deep, 45));
            edits.Controls.Add(Ui.Button("+", () => ChangeQuantity(1), Theme.Deep, 45));
            edits.Controls.Add(Ui.Button("Remove", RemoveLine, Theme.Coral, 90));
            edits.Controls.Add(Ui.Button("Clear", ClearOrder, Theme.Muted, 70));
            Ui.AddRow(right, edits, 50);

            TableLayoutPanel bottom = Ui.Stack(2);
            bottom.BackColor = Theme.Cream;
            totalLabel = Ui.Label("", 17, true, Theme.Deep);
            Ui.AddRow(bottom, totalLabel, 58);
            checkoutButton = Ui.Button("Complete order", CompleteOrder, Theme.Green, 300);
            Ui.AddRow(bottom, checkoutButton, 50);
            Ui.AddRow(right, bottom, 112);
            return right;
        }

        private void RenderCards()
        {
            if (cards == null || categoryFilter.SelectedItem == null) return;
            cards.SuspendLayout();
            foreach (Control old in cards.Controls.Cast<Control>().ToArray())
                old.Dispose();

            string category = (string)categoryFilter.SelectedItem;
            string search = searchBox.Text.Trim();
            IEnumerable<Product> shown = menu.Where(p =>
                (category == AllCategories || p.CategoryName == category)
                && (p.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    || p.CategoryName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));

            foreach (Product product in shown)
                cards.Controls.Add(BuildCard(product));
            if (cards.Controls.Count == 0)
                cards.Controls.Add(Ui.Label("No matching drinks. Try another search."));
            cards.ResumeLayout();
        }

        private Control BuildCard(Product product)
        {
            var card = new Panel
            {
                Width = 172,
                Height = 216,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 10, 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            card.Controls.Add(new CupArt(product.CategoryName, product.Name) { Location = new Point(7, 7), Size = new Size(156, 90) });

            Label name = Ui.Label(product.Name, 11, true);
            name.AutoSize = false;
            name.SetBounds(9, 102, 153, 39);
            card.Controls.Add(name);

            Label price = Ui.Label("From " + Peso.Format(product.StartingPrice), 10, true, Theme.Green);
            price.Location = new Point(9, 141);
            card.Controls.Add(price);

            Button add = Ui.Button("Customize +", () => Customize(product), Theme.Green, 152);
            add.SetBounds(8, 170, 153, 35);
            card.Controls.Add(add);
            return card;
        }

        private void Customize(Product product)
        {
            EnsureCartEditable();
            if (product.Sizes.Count == 0)
                throw new BusinessRuleException("No price is set for " + product.Name + ".");

            using (var dialog = new FormDialog(product.Name, 500, 650))
            {
                ComboBox size = Ui.Combo();
                size.Items.AddRange(product.Sizes.ToArray());
                size.SelectedIndex = 0;
                NumericUpDown quantity = Ui.Number(1, 1, OrderLine.MaxQuantity);
                var extras = new CheckedListBox { CheckOnClick = true, Height = 124, IntegralHeight = false, Font = Theme.Font() };
                foreach (AddOn addOn in addOns)
                    extras.Items.Add(addOn);
                NumericUpDown extraQuantity = Ui.Number(1, 1, OrderLine.MaxAddOnQuantity);
                Label preview = Ui.Label("", 14, true, Theme.Deep);

                Func<OrderLine> buildLine = () => new OrderLine(
                    product,
                    size.SelectedItem as ProductSize,
                    (int)quantity.Value,
                    extras.CheckedItems.Cast<AddOn>(),
                    (int)extraQuantity.Value);

                Action updatePreview = () =>
                {
                    if (dialog.IsDisposed) return;
                    try { preview.Text = Peso.Format(buildLine().LineTotal); }
                    catch (BusinessRuleException ex) { preview.Text = ex.Message; }
                };

                size.SelectedIndexChanged += (sender, e) => updatePreview();
                quantity.ValueChanged += (sender, e) => updatePreview();
                extraQuantity.ValueChanged += (sender, e) => updatePreview();
                extras.ItemCheck += (sender, e) => dialog.BeginInvoke(updatePreview);

                dialog.AddNote(product.CategoryName + " · Buy 1 Take 1 gives two cups of the same flavor.");
                dialog.AddField("Size / bundle", size);
                dialog.AddField("Quantity", quantity);
                dialog.AddField("Optional add-ons", extras);
                dialog.AddField("Each add-on per drink", extraQuantity);
                dialog.AddField("Line total", preview);
                dialog.AddSaveButton("Add to order", () =>
                {
                    order.Add(buildLine());
                    dialog.SaveAndClose();
                });
                dialog.AddCancelButton();
                updatePreview();
                if (dialog.ShowDialog(this) == DialogResult.OK) RefreshCart();
            }
        }

        private void RefreshCart()
        {
            int selected = cartGrid.CurrentRow == null ? -1 : cartGrid.CurrentRow.Index;
            cartGrid.Rows.Clear();
            foreach (OrderLine line in order.Lines)
                cartGrid.Rows.Add(line.Describe(), line.Quantity, Peso.Format(line.LineTotal));
            if (selected >= 0 && selected < cartGrid.Rows.Count)
                cartGrid.CurrentCell = cartGrid.Rows[selected].Cells[0];

            countLabel.Text = order.TotalUnits + " item(s) · " + order.TotalCups + " cup(s)";
            totalLabel.Text = "Total  " + Peso.Format(order.Total);
            checkoutButton.Enabled = !saving && !order.IsEmpty;
            checkoutButton.Text = checkoutUncertain ? "Retry checkout" : "Complete order";
        }

        private int SelectedLine()
        {
            if (cartGrid.CurrentRow == null)
                throw new BusinessRuleException("Select an item in the current order first.");
            return cartGrid.CurrentRow.Index;
        }

        private void EnsureCartEditable()
        {
            if (checkoutUncertain)
                throw new BusinessRuleException("Retry the pending checkout first, or clear the order.");
        }

        private void ChangeQuantity(int delta)
        {
            EnsureCartEditable();
            order.ChangeQuantity(SelectedLine(), delta);
            RefreshCart();
        }

        private void RemoveLine()
        {
            EnsureCartEditable();
            order.RemoveAt(SelectedLine());
            RefreshCart();
        }

        private void ClearOrder()
        {
            if (order.IsEmpty) return;
            string question = checkoutUncertain
                ? "The last save could not be confirmed and may already be in Transactions. Clear this order anyway?"
                : "Clear the current order?";
            if (!Ui.Confirm(question)) return;
            order.Clear();
            checkoutUncertain = false;
            RefreshCart();
        }

        private void CompleteOrder()
        {
            if (saving) return;
            order.EnsureReadyForCheckout();
            if (!checkoutUncertain && !Ui.Confirm("Save this order?\nTotal: " + Peso.Format(order.Total)))
                return;

            int saleId;
            saving = true;
            RefreshCart();
            try
            {
                saleId = saleRepository.Checkout(order, CurrentUser);
            }
            catch (SqlException ex)
            {
                checkoutUncertain = true;
                MessageBox.Show("The order could not be confirmed as saved. Keep this order and press Retry checkout. It will not be saved twice.\n\n" + ex.Message,
                    Ui.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                saving = false;
                RefreshCart();
            }

            checkoutUncertain = false;
            order.Clear();
            RefreshCart();
            if (OrderCompleted != null) OrderCompleted(saleId);
        }
    }
}
