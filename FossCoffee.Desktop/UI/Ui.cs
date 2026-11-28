using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using FossCoffee.Models;

namespace FossCoffee.UI
{
    public static class Ui
    {
        public const string AppName = "Foss Coffee";

        public static Label Label(string text, float size = 10, bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = Theme.Font(size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? Theme.Ink,
                Margin = new Padding(0, 6, 8, 4)
            };
        }

        public static Button Button(string text, Action onClick, Color? background = null, int width = 130)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = background ?? Theme.Green,
                ForeColor = Color.White,
                Font = Theme.Font(10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 3, 4, 3)
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (sender, e) => Run(onClick);
            return button;
        }

        public static TextBox TextBox(string text = "", int width = 220)
        {
            return new TextBox { Text = text, Width = width, Font = Theme.Font(11), Margin = new Padding(4, 6, 8, 5) };
        }

        public static ComboBox Combo(int width = 220)
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Font(), Width = width, Margin = new Padding(4, 6, 8, 5) };
        }

        public static NumericUpDown Number(decimal value, decimal min, decimal max, int decimals = 0)
        {
            return new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, value)),
                DecimalPlaces = decimals,
                ThousandsSeparator = true,
                Width = 120,
                Font = Theme.Font(11),
                Margin = new Padding(4, 4, 10, 4)
            };
        }

        public static DateTimePicker DatePicker(DateTime value)
        {
            return new DateTimePicker { Format = DateTimePickerFormat.Short, Value = value, Width = 125, Font = Theme.Font(), Margin = new Padding(3, 6, 6, 5) };
        }

        public static FlowLayoutPanel Toolbar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 3, 0, 0),
                BackColor = Theme.Background
            };
        }

        public static TableLayoutPanel Stack(int rows)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows, BackColor = Theme.Background };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return table;
        }

        public static void AddRow(TableLayoutPanel table, Control control, int height)
        {
            bool fill = height < 0;
            table.RowStyles.Add(new RowStyle(fill ? SizeType.Percent : SizeType.Absolute, fill ? 100 : height));
            control.Dock = DockStyle.Fill;
            table.Controls.Add(control, 0, table.RowStyles.Count - 1);
        }

        public static DataGridView Grid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 38,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                GridColor = Theme.Line,
                Font = Theme.Font(10)
            };
            grid.RowTemplate.Height = 34;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Deep;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Font(10, FontStyle.Bold);
            grid.DefaultCellStyle.ForeColor = Theme.Ink;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Selection;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Cream;
            return grid;
        }

        public static void Column(DataGridView grid, string property, string header, int weight = 100, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                Name = property,
                HeaderText = header,
                FillWeight = weight
            };
            if (format != null) column.DefaultCellStyle.Format = format;
            grid.Columns.Add(column);
        }

        public const string MoneyFormat = "'₱'#,##0.00";
        public const string DateFormat = "yyyy-MM-dd";
        public const string DateTimeFormat = "yyyy-MM-dd HH:mm";

        public static T Selected<T>(DataGridView grid) where T : class
        {
            T item = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as T;
            if (item == null) throw new BusinessRuleException("Select a record first.");
            return item;
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show(ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error. Check that SQL Server LocalDB is running.\n\n" + ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
