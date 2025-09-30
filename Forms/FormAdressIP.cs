using System;
using System.Windows.Forms;

namespace RDPChecker.Forms
{
    public class FormAdresseIP : Form
    {
        private TextBox txtNom;
        private TextBox txtIP;
        private Button btnOk;
        private Button btnCancel;
        private Label lblNom, lblIP;

        public string Nom => txtNom.Text.Trim();
        public string IP => txtIP.Text.Trim();

        public FormAdresseIP(string nom = "", string ip = "")
        {
            InitializeComponents();
            txtNom.Text = nom;
            txtIP.Text = ip;

            ApplyTranslations();
            TranslationProvider.LanguageChanged += (s, e) => ApplyTranslations();
        }

        private void InitializeComponents()
        {
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.ClientSize = new System.Drawing.Size(320, 150);
            this.Icon = new Icon("rdp_checker.ico");

            lblNom = new Label { Left = 10, Top = 20, Width = 80 };
            lblIP = new Label { Left = 10, Top = 60, Width = 80 };

            txtNom = new TextBox { Left = 100, Top = 20, Width = 200 };
            txtIP = new TextBox { Left = 100, Top = 60, Width = 200 };

            btnOk = new Button { Left = 140, Top = 100, Width = 80, DialogResult = DialogResult.OK };
            btnCancel = new Button { Left = 230, Top = 100, Width = 70, DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblNom, lblIP, txtNom, txtIP, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }

        private void ApplyTranslations()
        {
            this.Text = TranslationProvider.T("form_add_ip_title");
            lblNom.Text = TranslationProvider.T("label_name");
            lblIP.Text = TranslationProvider.T("label_ip");
            btnOk.Text = TranslationProvider.T("btn_ok");
            btnCancel.Text = TranslationProvider.T("btn_cancel");
        }
    }
}
