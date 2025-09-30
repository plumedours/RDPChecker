using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace RDPChecker
{
    public class AboutForm : Form
    {
        private Button btnOk;
        private Label lblAppName;
        private Label lblVersion;
        private LinkLabel linkAuthor;

        public AboutForm()
        {
            InitializeComponents();
            ApplyTranslations();
            TranslationProvider.LanguageChanged += (s, e) => ApplyTranslations();
        }

        private void InitializeComponents()
        {
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.ClientSize = new Size(360, 200);
            this.Icon = new Icon("rdp_checker.ico");
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblAppName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 20)
            };

            lblVersion = new Label
            {
                AutoSize = true,
                Location = new Point(20, 55)
            };

            linkAuthor = new LinkLabel
            {
                AutoSize = true,
                Location = new Point(20, 85),
                LinkColor = Color.RoyalBlue
            };
            linkAuthor.Click += (s, e) =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo("https://github.com/plumedours")
                    {
                        UseShellExecute = true
                    });
                }
                catch
                {
                    MessageBox.Show("Impossible d’ouvrir le navigateur.");
                }
            };

            btnOk = new Button
            {
                Size = new Size(80, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                DialogResult = DialogResult.OK,
                Location = new Point(this.ClientSize.Width - 100, this.ClientSize.Height - 50)
            };
            this.AcceptButton = btnOk;

            this.Controls.Add(lblAppName);
            this.Controls.Add(lblVersion);
            this.Controls.Add(linkAuthor);
            this.Controls.Add(btnOk);
        }

        private void ApplyTranslations()
        {
            this.Text = TranslationProvider.T("about_title");
            lblAppName.Text = TranslationProvider.T("about_appname");
            lblVersion.Text = TranslationProvider.T("about_version");
            linkAuthor.Text = TranslationProvider.T("about_author");
            btnOk.Text = TranslationProvider.T("btn_ok");
        }
    }
}