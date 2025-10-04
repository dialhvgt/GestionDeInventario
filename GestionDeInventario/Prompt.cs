using System.Windows.Forms;

namespace GestionDeInventario
{
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption, string defaultValue = "")
        {
            var prompt = new Form();
            prompt.Width = 400;
            prompt.Height = 150;
            prompt.Text = caption;
            prompt.StartPosition = FormStartPosition.CenterParent;
            var textLabel = new Label();
            textLabel.Left = 10;
            textLabel.Top = 10;
            textLabel.Text = text;
            textLabel.Width = 360;
            var textBox = new TextBox();
            textBox.Left = 10;
            textBox.Top = 35;
            textBox.Width = 360;
            textBox.Text = defaultValue;
            var confirmation = new Button();
            confirmation.Text = "Ok";
            confirmation.Left = 220;
            confirmation.Width = 75;
            confirmation.Top = 70;
            confirmation.DialogResult = DialogResult.OK;
            var cancel = new Button();
            cancel.Text = "Cancelar";
            cancel.Left = 300;
            cancel.Width = 75;
            cancel.Top = 70;
            cancel.DialogResult = DialogResult.Cancel;
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;
            var result = prompt.ShowDialog();
            return result == DialogResult.OK ? textBox.Text : string.Empty;
        }
    }
}
