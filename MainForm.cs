using Cassia;
using RDPChecker.Forms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RDPChecker
{
    public partial class MainForm : Form
    {
        private ComboBox comboBoxPostes;
        private Button buttonVerifier;
        private Label labelTitle;
        private Panel panelStatus;
        private Label labelStatus;
        private Button buttonConnect;
        private PictureBox pictureBoxStatus;

        private string currentIpAddress;
        private string currentPosteName;

        private string filePathPostes => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "postes.json");
        private string filePathConfig => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
        private string langFolder => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lang");

        // Menus stockés comme champs
        private ToolStripMenuItem fichierMenu, outilsMenu, langMenu;
        private ToolStripMenuItem menuAbout, menuQuit;
        private ToolStripMenuItem menuAddIp, menuEditIp, menuDeleteIp;
        private ToolStripMenuItem menuAddTranslation;

        public MainForm()
        {
            InitializeComponent();

            // Initialisation langues
            TranslationProvider.LangFolder = langFolder;
            string lang = LoadConfigLang();
            TranslationProvider.LanguageChanged += (s, e) =>
            {
                ApplyTranslations();
                BuildLanguageMenu();
            };
            TranslationProvider.Load(lang);

            LoadPostes();
            BuildLanguageMenu();
            ApplyTranslations();
        }

        // ---------------- CONFIG ----------------
        private string LoadConfigLang()
        {
            try
            {
                if (!File.Exists(filePathConfig))
                {
                    var def = new { language = "fr" };
                    File.WriteAllText(filePathConfig, JsonSerializer.Serialize(def, new JsonSerializerOptions { WriteIndented = true }));
                    return "fr";
                }

                var json = File.ReadAllText(filePathConfig);
                var cfg = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                if (cfg != null && cfg.ContainsKey("language"))
                    return cfg["language"];
            }
            catch { }

            return "fr";
        }

        private void SaveConfigLang(string langCode)
        {
            try
            {
                var cfg = new Dictionary<string, string> { { "language", langCode } };
                File.WriteAllText(filePathConfig, JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }

        // ---------------- LANGUAGE & UI ----------------
        private void ApplyTranslations()
        {
            if (TranslationProvider.Translations == null || fichierMenu == null) return;

            this.Text = TranslationProvider.T("main_window_title");
            labelTitle.Text = TranslationProvider.T("label_select_poste");
            buttonVerifier.Text = TranslationProvider.T("btn_verify");
            buttonConnect.Text = TranslationProvider.T("btn_connect");

            fichierMenu.Text = TranslationProvider.T("menu_file");
            menuAbout.Text = TranslationProvider.T("menu_about");
            menuQuit.Text = TranslationProvider.T("menu_quit");

            outilsMenu.Text = TranslationProvider.T("menu_tools");
            menuAddIp.Text = TranslationProvider.T("menu_add_ip");
            menuEditIp.Text = TranslationProvider.T("menu_edit_ip");
            menuDeleteIp.Text = TranslationProvider.T("menu_delete_ip");

            langMenu.Text = TranslationProvider.T("menu_language");
            if (menuAddTranslation != null)
                menuAddTranslation.Text = TranslationProvider.T("menu_add_translation");
        }

        private void BuildLanguageMenu()
        {
            langMenu.DropDownItems.Clear();

            if (Directory.Exists(langFolder))
            {
                foreach (var file in Directory.GetFiles(langFolder, "*.json"))
                {
                    string code = Path.GetFileNameWithoutExtension(file);
                    var mi = new ToolStripMenuItem(code.ToUpper())
                    {
                        Checked = (code.Equals(TranslationProvider.CurrentLang, StringComparison.OrdinalIgnoreCase))
                    };
                    mi.Click += (s, e) =>
                    {
                        TranslationProvider.Load(code);
                        SaveConfigLang(code);
                    };
                    langMenu.DropDownItems.Add(mi);
                }
            }

            langMenu.DropDownItems.Add(new ToolStripSeparator());
            menuAddTranslation = new ToolStripMenuItem(TranslationProvider.T("menu_add_translation"));
            menuAddTranslation.Click += (s, e) =>
            {
                new FormTraduction().ShowDialog();
                BuildLanguageMenu();
            };
            langMenu.DropDownItems.Add(menuAddTranslation);
        }

        // ---------------- POSTES ----------------
        private void LoadPostes()
        {
            if (!File.Exists(filePathPostes))
                File.WriteAllText(filePathPostes, "[]");

            var json = File.ReadAllText(filePathPostes);
            var postes = JsonSerializer.Deserialize<List<PosteInfo>>(json) ?? new List<PosteInfo>();

            foreach (var p in postes)
            {
                if (string.IsNullOrWhiteSpace(p.Name))
                    p.Name = $"Poste {p.IP}";
                else
                    p.Name = new string(p.Name.Where(c => !char.IsControl(c)).ToArray()).Trim();
            }

            comboBoxPostes.DataSource = null;
            comboBoxPostes.DataSource = postes;
            comboBoxPostes.DisplayMember = "Name";
            comboBoxPostes.ValueMember = "IP";
        }

        private void SavePostes()
        {
            var postes = (List<PosteInfo>)comboBoxPostes.DataSource;
            var json = JsonSerializer.Serialize(postes, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePathPostes, json);
        }

        // ---------------- EVENTS ----------------
        private async void buttonVerifier_Click(object sender, EventArgs e)
        {
            if (comboBoxPostes.SelectedItem is PosteInfo selected)
            {
                currentIpAddress = selected.IP;
                currentPosteName = new string(selected.Name.Where(c => !char.IsControl(c)).ToArray()).Trim();

                panelStatus.Visible = true;
                labelStatus.Text = TranslationProvider.T("status_checking");
                pictureBoxStatus.Image = null;
                panelStatus.BackColor = Color.White;
                buttonConnect.Enabled = false;

                buttonVerifier.Enabled = false;
                comboBoxPostes.Enabled = false;

                var result = await Task.Run(() => CheckRdpStatus(currentIpAddress));
                bool isOccupied = result.Item1;

                buttonVerifier.Enabled = true;
                comboBoxPostes.Enabled = true;

                if (isOccupied)
                {
                    labelStatus.Text = string.Format(TranslationProvider.T("status_busy"), currentPosteName);
                    panelStatus.BackColor = Color.MistyRose;
                    pictureBoxStatus.Image = CreateStatusCircle(Color.Red);
                    buttonConnect.Enabled = false;
                }
                else
                {
                    labelStatus.Text = string.Format(TranslationProvider.T("status_free"), currentPosteName);
                    panelStatus.BackColor = Color.Honeydew;
                    pictureBoxStatus.Image = CreateStatusCircle(Color.Green);
                    buttonConnect.Enabled = true;
                }
            }
        }

        private Tuple<bool, string> CheckRdpStatus(string ipAddress)
        {
            try
            {
                if (!PingServer(ipAddress))
                    return new Tuple<bool, string>(false, "Serveur inaccessible.");

                using (var server = new TerminalServicesManager().GetRemoteServer(ipAddress))
                {
                    server.Open();
                    var sessions = server.GetSessions();
                    bool isRdpActive = sessions.Any(s =>
                        !string.IsNullOrEmpty(s.UserName) &&
                        s.UserName.ToLower() != "system" &&
                        s.UserName.ToLower() != "network service" &&
                        s.UserName.ToLower() != "local service" &&
                        s.SessionId > 0 &&
                        (s.ConnectionState == ConnectionState.Active || s.ConnectionState == ConnectionState.Connected));
                    return new Tuple<bool, string>(isRdpActive, "");
                }
            }
            catch
            {
                return new Tuple<bool, string>(false, "Erreur de connexion RDP.");
            }
        }

        private bool PingServer(string ipAddress)
        {
            try
            {
                var ping = new Ping();
                var reply = ping.Send(ipAddress);
                return reply.Status == IPStatus.Success;
            }
            catch { return false; }
        }

        private Image CreateStatusCircle(Color color)
        {
            Bitmap bmp = new(16, 16);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (SolidBrush brush = new(color))
                g.FillEllipse(brush, 0, 0, 15, 15);
            using (Pen pen = new(Color.DarkGray, 1))
                g.DrawEllipse(pen, 0, 0, 15, 15);
            return bmp;
        }

        private void buttonConnect_Click(object sender, EventArgs e)
        {
            if (comboBoxPostes.SelectedItem is PosteInfo selected)
            {
                Process.Start("mstsc.exe", $"/v:{selected.IP}");
                this.Close();
            }
        }

        private void OnAboutClick(object sender, EventArgs e) => new AboutForm().ShowDialog();

        private void OnAddIpClick(object sender, EventArgs e)
        {
            var form = new FormAdresseIP();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var postes = (List<PosteInfo>)comboBoxPostes.DataSource;
                if (!postes.Any(p => p.Name.Equals(form.Nom, StringComparison.OrdinalIgnoreCase)))
                {
                    postes.Add(new PosteInfo { Name = form.Nom.Trim(), IP = form.IP.Trim() });
                    SavePostes();
                    LoadPostes();
                }
                else
                {
                    MessageBox.Show(TranslationProvider.T("msg_duplicate_poste"));
                }
            }
        }

        private void OnEditIpClick(object sender, EventArgs e)
        {
            if (comboBoxPostes.SelectedItem is PosteInfo selected)
            {
                var form = new FormAdresseIP(selected.Name, selected.IP);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var postes = (List<PosteInfo>)comboBoxPostes.DataSource;
                    var item = postes.FirstOrDefault(p => p.Name == selected.Name && p.IP == selected.IP);
                    if (item != null)
                    {
                        item.Name = form.Nom.Trim();
                        item.IP = form.IP.Trim();
                    }
                    SavePostes();
                    LoadPostes();
                }
            }
        }

        private void OnDeleteIpClick(object sender, EventArgs e)
        {
            if (comboBoxPostes.SelectedItem is PosteInfo selected)
            {
                if (MessageBox.Show(string.Format(TranslationProvider.T("msg_confirm_delete"), selected.Name),
                    TranslationProvider.T("menu_tools"), MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var postes = (List<PosteInfo>)comboBoxPostes.DataSource;
                    postes.RemoveAll(p => p.Name == selected.Name && p.IP == selected.IP);
                    SavePostes();
                    LoadPostes();
                }
            }
        }

        private void InitializeComponent()
        {
            this.comboBoxPostes = new();
            this.buttonVerifier = new();
            this.labelTitle = new();
            this.panelStatus = new();
            this.pictureBoxStatus = new();
            this.labelStatus = new();
            this.buttonConnect = new();
            var menuStrip = new MenuStrip();

            // Fichier
            fichierMenu = new();
            menuAbout = new("?", null, OnAboutClick);
            menuQuit = new("X", null, (s, e) => this.Close());
            fichierMenu.DropDownItems.Add(menuAbout);
            fichierMenu.DropDownItems.Add(menuQuit);

            // Outils
            outilsMenu = new();
            menuAddIp = new("?", null, OnAddIpClick);
            menuEditIp = new("?", null, OnEditIpClick);
            menuDeleteIp = new("?", null, OnDeleteIpClick);
            outilsMenu.DropDownItems.Add(menuAddIp);
            outilsMenu.DropDownItems.Add(menuEditIp);
            outilsMenu.DropDownItems.Add(menuDeleteIp);

            // Langue
            langMenu = new();

            // Ajout au menuStrip
            menuStrip.Items.Add(fichierMenu);
            menuStrip.Items.Add(outilsMenu);
            menuStrip.Items.Add(langMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelTitle.Location = new Point(30, 40);

            comboBoxPostes.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPostes.Location = new Point(30, 70);
            comboBoxPostes.Size = new Size(300, 23);

            buttonVerifier.Location = new Point(30, 110);
            buttonVerifier.Size = new Size(300, 35);
            buttonVerifier.Click += new EventHandler(this.buttonVerifier_Click);

            panelStatus.BorderStyle = BorderStyle.FixedSingle;
            panelStatus.Location = new Point(30, 160);
            panelStatus.Size = new Size(300, 70);
            panelStatus.Visible = true;
            panelStatus.BackColor = Color.White;

            pictureBoxStatus.Location = new Point(10, 25);
            pictureBoxStatus.Size = new Size(20, 20);

            labelStatus.AutoSize = true;
            labelStatus.MaximumSize = new Size(260, 0);
            labelStatus.Location = new Point(35, 25);

            panelStatus.Controls.Add(pictureBoxStatus);
            panelStatus.Controls.Add(labelStatus);

            buttonConnect.Location = new Point(30, 240);
            buttonConnect.Size = new Size(300, 35);
            buttonConnect.Click += new EventHandler(this.buttonConnect_Click);
            buttonConnect.Visible = true;
            buttonConnect.Enabled = false;

            this.ClientSize = new Size(380, 300);
            this.Controls.Add(buttonConnect);
            this.Controls.Add(panelStatus);
            this.Controls.Add(labelTitle);
            this.Controls.Add(buttonVerifier);
            this.Controls.Add(comboBoxPostes);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "RDP Checker";
            this.Icon = new Icon("rdp_checker.ico");
        }
    }
}