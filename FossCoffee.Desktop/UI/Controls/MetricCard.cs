using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace FossCoffee.UI.Controls
{
    [DesignerCategory("Code")]
    public class MetricCard : Panel
    {
        private readonly Label titleLabel;
        private readonly Label valueLabel;

        public MetricCard(string title, bool highlighted = false)
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 0, 10, 8);
            BackColor = highlighted ? Theme.Deep : Color.White;

            titleLabel = Ui.Label(title.ToUpperInvariant(), 9, true, highlighted ? Theme.Pink : Theme.Muted);
            titleLabel.Location = new Point(12, 10);

            valueLabel = Ui.Label("—", 16, true, highlighted ? Color.White : Theme.Deep);
            valueLabel.AutoSize = false;
            valueLabel.SetBounds(12, 36, 220, 36);
            valueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

            Controls.Add(titleLabel);
            Controls.Add(valueLabel);
        }

        public string Value
        {
            get { return valueLabel.Text; }
            set { valueLabel.Text = value; }
        }

        public static TableLayoutPanel Row(params MetricCard[] cards)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = cards.Length, RowCount = 1 };
            for (int i = 0; i < cards.Length; i++)
            {
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cards.Length));
                row.Controls.Add(cards[i], i, 0);
            }
            return row;
        }
    }
}
