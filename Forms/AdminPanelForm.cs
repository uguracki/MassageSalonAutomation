using System;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public class AdminPanelForm : Form
    {
        private Panel pnlSidebar, pnlHeader, pnlContent;
        private Label lblTitle, lblCurrentTab, lblWelcome;
        private Button btnMasorYonetim, btnKullaniciYonetim, btnAyarlar, btnCikis;
        private Form? activeChildForm = null;

        public AdminPanelForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Huzur Masaj - Admin Paneli";
            this.Size = new Size(1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
            this.BackColor = Color.White;

            // ── Sol Sidebar ───────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(pnlSidebar);

            lblTitle = new Label
            {
                Text = "⚙ Admin Paneli",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 30),
                Size = new Size(200, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlSidebar.Controls.Add(lblTitle);

            lblWelcome = new Label
            {
                Text = "👤 " + (User.CurrentUser?.FullName ?? "Admin"),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(189, 195, 199),
                Location = new Point(15, 75),
                Size = new Size(200, 25)
            };
            pnlSidebar.Controls.Add(lblWelcome);

            // Separator
            var sep = new Panel { Location = new Point(0, 110), Size = new Size(230, 2), BackColor = Color.FromArgb(52, 73, 94) };
            pnlSidebar.Controls.Add(sep);

            // Menü butonları
            btnMasorYonetim = CreateSidebarButton("🧑‍⚕️  Masör Yönetimi", 130);
            btnMasorYonetim.Click += (s, e) => OpenChildForm(new MasorYonetimForm(), "Masör Yönetimi", btnMasorYonetim);
            pnlSidebar.Controls.Add(btnMasorYonetim);

            btnKullaniciYonetim = CreateSidebarButton("👥  Kullanıcı Yönetimi", 185);
            btnKullaniciYonetim.Click += (s, e) => OpenChildForm(new KullaniciYonetimForm(), "Kullanıcı Yönetimi", btnKullaniciYonetim);
            pnlSidebar.Controls.Add(btnKullaniciYonetim);

            btnAyarlar = CreateSidebarButton("⚙  Ayarlar", 240);
            btnAyarlar.Click += (s, e) => { var f = new AyarlarForm(); f.ShowDialog(this); };
            pnlSidebar.Controls.Add(btnAyarlar);

            btnCikis = CreateSidebarButton("🚪  Çıkış Yap", 620);
            btnCikis.Click += BtnCikis_Click;
            pnlSidebar.Controls.Add(btnCikis);

            // ── Üst Header ────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            this.Controls.Add(pnlHeader);

            lblCurrentTab = new Label
            {
                Text = "Admin Paneli",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 12),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblCurrentTab);

            // ── İçerik Alanı ─────────────────────────────────────
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 250)
            };
            this.Controls.Add(pnlContent);

            // Varsayılan: Masör Yönetimini aç
            this.Load += (s, e) => OpenChildForm(new MasorYonetimForm(), "Masör Yönetimi", btnMasorYonetim);
        }

        private Button CreateSidebarButton(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                Location = new Point(0, y),
                Size = new Size(230, 45),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 73, 94);
            return btn;
        }

        private void OpenChildForm(Form childForm, string tabName, Button activeBtn)
        {
            // Önceki formu kapat
            if (activeChildForm != null)
            {
                activeChildForm.Close();
            }

            // Buton renklerini sıfırla
            ResetButtonColors();
            activeBtn.BackColor = Color.FromArgb(52, 152, 219);

            activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            lblCurrentTab.Text = tabName;
        }

        private void ResetButtonColors()
        {
            btnMasorYonetim.BackColor = Color.Transparent;
            btnKullaniciYonetim.BackColor = Color.Transparent;
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                User.CurrentUser = null;
                this.Close();
                new LoginForm().Show();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (Application.OpenForms.Count == 0)
                Application.Exit();
        }
    }
}
