using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FossCoffee.Models;

namespace FossCoffee.UI.Forms
{
    [DesignerCategory("Code")]
    public class ReceiptForm : Form
    {
        private readonly Sale sale;
        private readonly string receiptText;

        public ReceiptForm(Sale sale)
        {
            this.sale = sale;
            receiptText = sale.ToReceiptText();

            Text = "Receipt " + sale.ReceiptNumber;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 640);
            MinimumSize = new Size(480, 440);
            BackColor = Theme.Background;
            Font = Theme.Font();

            TableLayoutPanel layout = Ui.Stack(3);
            layout.Padding = new Padding(20);
            Ui.AddRow(layout, Ui.Label("Order receipt", 18, true, Theme.Deep), 45);
            var box = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 11),
                Text = receiptText,
                BackColor = Color.White
            };
            Ui.AddRow(layout, box, -1);

            FlowLayoutPanel buttons = Ui.Toolbar();
            buttons.Controls.Add(Ui.Button("Save as TXT", SaveText, Theme.Green, 125));
            buttons.Controls.Add(Ui.Button("Print", Print, Theme.Deep, 90));
            buttons.Controls.Add(Ui.Button("Close", Close, Theme.Muted, 90));
            Ui.AddRow(layout, buttons, 55);
            Controls.Add(layout);
        }

        private void SaveText()
        {
            using (var dialog = new SaveFileDialog { FileName = sale.ReceiptNumber + ".txt", Filter = "Text receipt|*.txt" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    File.WriteAllText(dialog.FileName, receiptText, new UTF8Encoding(true));
            }
        }

        private void Print()
        {
            using (var document = new PrintDocument())
            using (var font = new Font("Consolas", 10))
            using (var dialog = new PrintDialog())
            {
                int position = 0;
                document.DocumentName = sale.ReceiptNumber;
                document.BeginPrint += (sender, e) => position = 0;
                document.PrintPage += (sender, e) =>
                {
                    string remaining = receiptText.Substring(position);
                    int characters;
                    int lines;
                    e.Graphics.MeasureString(remaining, font, e.MarginBounds.Size, StringFormat.GenericTypographic, out characters, out lines);
                    if (characters <= 0)
                    {
                        e.Cancel = true;
                        return;
                    }
                    e.Graphics.DrawString(remaining.Substring(0, characters), font, Brushes.Black, e.MarginBounds, StringFormat.GenericTypographic);
                    position += characters;
                    e.HasMorePages = position < receiptText.Length;
                };
                dialog.Document = document;
                dialog.UseEXDialog = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    document.Print();
            }
        }
    }
}
