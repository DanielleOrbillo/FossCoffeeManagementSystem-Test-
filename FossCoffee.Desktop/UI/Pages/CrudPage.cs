using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using FossCoffee.Data;
using FossCoffee.Models;

namespace FossCoffee.UI.Pages
{
    [DesignerCategory("Code")]
    public abstract class CrudPage<T> : PageBase where T : class
    {
        private readonly IRepository<T> repository;
        private readonly DataGridView grid;
        private readonly TextBox searchBox;

        protected CrudPage(User currentUser, AppModule module, IRepository<T> repository) : base(currentUser, module)
        {
            this.repository = repository;

            TableLayoutPanel layout = Ui.Stack(2);
            FlowLayoutPanel toolbar = Ui.Toolbar();
            searchBox = Ui.TextBox("", 210);
            searchBox.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter) Ui.Run(RefreshData);
            };
            toolbar.Controls.Add(searchBox);
            toolbar.Controls.Add(Ui.Button("Search", RefreshData, Theme.Deep, 85));
            toolbar.Controls.Add(Ui.Button("+ Add " + ItemName, AddItem, Theme.Green, 150));
            toolbar.Controls.Add(Ui.Button("Edit", EditItem, Theme.Deep, 75));
            toolbar.Controls.Add(Ui.Button("Delete", DeleteItem, Theme.Coral, 85));
            AddToolbarButtons(toolbar);
            Ui.AddRow(layout, toolbar, 52);

            grid = Ui.Grid();
            ConfigureColumns(grid);
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) Ui.Run(EditItem);
            };
            Ui.AddRow(layout, grid, -1);
            Controls.Add(layout);
        }

        protected IRepository<T> Repository { get { return repository; } }
        protected T SelectedItem { get { return Ui.Selected<T>(grid); } }

        protected abstract string ItemName { get; }
        protected abstract int GetId(T item);
        protected abstract void ConfigureColumns(DataGridView grid);
        protected abstract T ShowEditor(T existing);

        protected virtual void AddToolbarButtons(FlowLayoutPanel toolbar)
        {
        }

        protected virtual Color? RowColor(T item)
        {
            return null;
        }

        public override void RefreshData()
        {
            List<T> items = repository.Search(searchBox.Text);
            grid.DataSource = items;
            foreach (DataGridViewRow row in grid.Rows)
            {
                Color? color = RowColor(items[row.Index]);
                if (color.HasValue) row.DefaultCellStyle.BackColor = color.Value;
            }
        }

        private void AddItem()
        {
            T item = ShowEditor(null);
            if (item == null) return;
            repository.Add(item);
            RefreshData();
        }

        private void EditItem()
        {
            T current = repository.GetById(GetId(SelectedItem));
            T edited = ShowEditor(current);
            if (edited == null) return;
            repository.Update(edited);
            RefreshData();
        }

        private void DeleteItem()
        {
            T selected = SelectedItem;
            if (!Ui.Confirm("Permanently delete this " + ItemName + "?")) return;
            repository.Delete(GetId(selected));
            RefreshData();
        }
    }
}
