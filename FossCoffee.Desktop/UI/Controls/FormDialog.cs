using System;
using System.Drawing;
using System.Windows.Forms;

namespace FossCoffee.UI.Controls
{
    public class FormDialog : Form
    {
        private readonly FlowLayoutPanel fields;
        private readonly FlowLayoutPanel actions;

        public FormDialog(string title, int width = 480, int height = 520)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(width, height);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Theme.Background;
            Font = Theme.Font();

            TableLayoutPanel layout = Ui.Stack(3);
            layout.Padding = new Padding(20);
            Ui.AddRow(layout, Ui.Label(title, 18, true, Theme.Deep), 45);

            fields = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Theme.Background
            };
            Ui.AddRow(layout, fields, -1);

            actions = Ui.Toolbar();
            Ui.AddRow(layout, actions, 50);
            Controls.Add(layout);
        }

        private int FieldWidth { get { return ClientSize.Width - 75; } }

        public void AddField(string label, Control input)
        {
            fields.Controls.Add(Ui.Label(label, 10, true));
            input.Width = FieldWidth;
            fields.Controls.Add(input);
        }

        public void AddNote(string text)
        {
            Label note = Ui.Label(text, 9, false, Theme.Muted);
            note.MaximumSize = new Size(FieldWidth, 0);
            fields.Controls.Add(note);
        }

        public void AddSaveButton(string text, Action onSave)
        {
            Button button = Ui.Button(text, onSave, Theme.Green, 180);
            actions.Controls.Add(button);
            AcceptButton = button;
        }

        public void AddCancelButton()
        {
            Button button = Ui.Button("Cancel", Close, Theme.Muted, 95);
            actions.Controls.Add(button);
            CancelButton = button;
        }

        public void SaveAndClose()
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
