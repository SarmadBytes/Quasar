using System;
using System.Drawing;
using System.Windows.Forms;

namespace Quasar.Server.Helper
{
    internal static class PasswordPrompt
    {
        public static bool TryGet(IWin32Window owner, string title, string prompt, out string password)
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(380, 130);
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.ShowInTaskbar = false;

                var label = new Label
                {
                    Text = prompt,
                    Location = new Point(12, 12),
                    AutoSize = true,
                    MaximumSize = new Size(350, 0)
                };
                var textBox = new TextBox
                {
                    Location = new Point(12, 55),
                    Width = 356,
                    UseSystemPasswordChar = true
                };
                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(212, 92) };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(293, 92) };
                form.AcceptButton = ok;
                form.CancelButton = cancel;
                form.Controls.Add(label);
                form.Controls.Add(textBox);
                form.Controls.Add(ok);
                form.Controls.Add(cancel);

                if (form.ShowDialog(owner) == DialogResult.OK && !string.IsNullOrWhiteSpace(textBox.Text))
                {
                    password = textBox.Text;
                    return true;
                }

                password = null;
                return false;
            }
        }
    }
}
