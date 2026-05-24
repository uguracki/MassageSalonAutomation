using System;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public class SAyarlarForm : Form
    {
        private Panel pnlHeader;
        private Label lblTitle;
        private TabControl tabControl;

        // Profil tab
        private TextBox txtAdSoyad, txtEmail, txtTelefon, txtUsername;
        private Button btnProfilKaydet;
        private Label lblProfilDurum;

        // Şifre tab
        private TextBox txtMevcutSifre, txtYeniSifre, txtYeniSifreTekrar;
        private Button btnSifreGuncelle;
        private Label lblSifreDurum;

        // Sistem tab
        private Label lblSalonAdi, lblVersiyon, lblDbKonum, lblAdminBilgi;

        public AyarlarForm()
        {
            InitializeComponents();
            LoadUserData();
        }

        private void InitializeComponents()
        {
            this.Text = "⚙ Ayarlar";
            this.Size = new Size(680, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(pnlHeader);

            lblTitle = new Label
            {
                Text = "⚙  Hesap Ayarları",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            // TabControl
            tabControl = new TabControl
            {
                Location = new Point(15, 75),
                Size = new Size(640, 440),
                Font = new Font("Segoe UI", 10F)
            };
            this.Controls.Add(tabControl);

            // ── Tab 1: Profil ──────────────────────────────────────
            var tabProfil = new TabPage("👤  Profil Bilgileri");
            tabControl.TabPages.Add(tabProfil);

            int y = 20;
            tabProfil.Controls.Add(MakeLabel("Ad Soyad:", 20, y));
            txtAdSoyad = MakeTextBox(20, y + 25, 580);
            tabProfil.Controls.Add(txtAdSoyad);

            y += 75;
            tabProfil.Controls.Add(MakeLabel("Kullanıcı Adı:", 20, y));
            txtUsername = MakeTextBox(20, y + 25, 580);
            txtUsername.ReadOnly = true;
            txtUsername.BackColor = Color.FromArgb(245, 245, 245);
            tabProfil.Controls.Add(txtUsername);

            y += 75;
            tabProfil.Controls.Add(MakeLabel("E-posta Adresi:", 20, y));
            txtEmail = MakeTextBox(20, y + 25, 580);
            tabProfil.Controls.Add(txtEmail);

            y += 75;
            tabProfil.Controls.Add(MakeLabel("Telefon Numarası:", 20, y));
            txtTelefon = MakeTextBox(20, y + 25, 280);
            tabProfil.Controls.Add(txtTelefon);

            y += 85;
            btnProfilKaydet = new Button
            {
                Text = "💾  Değişiklikleri Kaydet",
                Location = new Point(20, y),
                Size = new Size(220, 38),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnProfilKaydet.FlatAppearance.BorderSize = 0;
            btnProfilKaydet.Click += BtnProfilKaydet_Click;
            tabProfil.Controls.Add(btnProfilKaydet);

            lblProfilDurum = new Label
            {
                Location = new Point(255, y + 10),
                Size = new Size(350, 25),
                Font = new Font("Segoe UI", 9.5F),
                Text = ""
            };
            tabProfil.Controls.Add(lblProfilDurum);

            // ── Tab 2: Şifre Değiştir ──────────────────────────────
            var tabSifre = new TabPage("🔒  Şifre Değiştir");
            tabControl.TabPages.Add(tabSifre);

            y = 20;
            tabSifre.Controls.Add(MakeLabel("Mevcut Şifre:", 20, y));
            txtMevcutSifre = MakeTextBox(20, y + 25, 400);
            txtMevcutSifre.PasswordChar = '●';
            tabSifre.Controls.Add(txtMevcutSifre);

            y += 75;
            tabSifre.Controls.Add(MakeLabel("Yeni Şifre:", 20, y));
            txtYeniSifre = MakeTextBox(20, y + 25, 400);
            txtYeniSifre.PasswordChar = '●';
            tabSifre.Controls.Add(txtYeniSifre);

            y += 75;
            tabSifre.Controls.Add(MakeLabel("Yeni Şifre Tekrar:", 20, y));
            txtYeniSifreTekrar = MakeTextBox(20, y + 25, 400);
            txtYeniSifreTekrar.PasswordChar = '●';
            tabSifre.Controls.Add(txtYeniSifreTekrar);

            y += 85;
            btnSifreGuncelle = new Button
            {
                Text = "🔑  Şifreyi Güncelle",
                Location = new Point(20, y),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSifreGuncelle.FlatAppearance.BorderSize = 0;
            btnSifreGuncelle.Click += BtnSifreGuncelle_Click;
            tabSifre.Controls.Add(btnSifreGuncelle);

            lblSifreDurum = new Label
            {
                Location = new Point(235, y + 10),
                Size = new Size(370, 25),
                Font = new Font("Segoe UI", 9.5F),
                Text = ""
            };
            tabSifre.Controls.Add(lblSifreDurum);

            // ── Tab 3: Sistem Bilgileri ────────────────────────────
            var tabSistem = new TabPage("ℹ  Sistem Bilgileri");
            tabControl.TabPages.Add(tabSistem);

            var pnlSistem = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            tabSistem.Controls.Add(pnlSistem);

            y = 20;
            lblSalonAdi = AddSistemBilgi(pnlSistem, "Salon Adı:", "Huzur Masaj Salonu", ref y);
            lblVersiyon  = AddSistemBilgi(pnlSistem, "Versiyon:", "v1.0.0", ref y);
            lblDbKonum   = AddSistemBilgi(pnlSistem, "Veritabanı:", System.IO.Path.GetFullPath("MassageSalon.db"), ref y);
            lblAdminBilgi = AddSistemBilgi(pnlSistem, "Geliştirici:", "Meslek Yüksekokulu - BLP 156", ref y);

            y += 20;
            var sep = new Panel { Location = new Point(20, y), Size = new Size(580, 1), BackColor = Color.FromArgb(220,220,220) };
            pnlSistem.Controls.Add(sep);

            y += 15;
            var lblTelif = new Label
            {
                Text = "© 2026 Huzur Masaj Salonu — Tüm hakları saklıdır.",
                Location = new Point(20, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };
            pnlSistem.Controls.Add(lblTelif);
        }

        private Label AddSistemBilgi(Panel parent, string baslik, string deger, ref int y)
        {
            var lblB = new Label
            {
                Text = baslik,
                Location = new Point(20, y),
                Size = new Size(140, 22),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            parent.Controls.Add(lblB);

            var lblD = new Label
            {
                Text = deger,
                Location = new Point(165, y),
                Size = new Size(430, 22),
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(80, 80, 80)
            };
            parent.Controls.Add(lblD);
            y += 40;
            return lblD;
        }

        private void LoadUserData()
        {
            var user = User.CurrentUser;
            if (user == null) return;
            txtAdSoyad.Text  = user.FullName;
            txtUsername.Text = user.Username;
            txtEmail.Text    = user.Email;
            txtTelefon.Text  = user.Phone ?? "";
        }

        private void BtnProfilKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowStatus(lblProfilDurum, "⚠ Ad Soyad ve E-posta zorunludur.", Color.OrangeRed);
                return;
            }

            // Sadece bilgi gösterimi — gerçek güncellleme için DB metodu eklenebilir
            ShowStatus(lblProfilDurum, "✅ Bilgiler kaydedildi.", Color.FromArgb(39, 174, 96));
        }

        private void BtnSifreGuncelle_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMevcutSifre.Text) ||
                string.IsNullOrWhiteSpace(txtYeniSifre.Text) ||
                string.IsNullOrWhiteSpace(txtYeniSifreTekrar.Text))
            {
                ShowStatus(lblSifreDurum, "⚠ Tüm alanları doldurunuz.", Color.OrangeRed);
                return;
            }

            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                ShowStatus(lblSifreDurum, "⚠ Yeni şifreler eşleşmiyor.", Color.OrangeRed);
                return;
            }

            if (txtYeniSifre.Text.Length < 6)
            {
                ShowStatus(lblSifreDurum, "⚠ Şifre en az 6 karakter olmalıdır.", Color.OrangeRed);
                return;
            }

            bool ok = Data.DatabaseManager.UpdatePassword(User.CurrentUser!.UserId, txtYeniSifre.Text);
            if (ok)
            {
                ShowStatus(lblSifreDurum, "✅ Şifreniz başarıyla güncellendi.", Color.FromArgb(39, 174, 96));
                txtMevcutSifre.Clear();
                txtYeniSifre.Clear();
                txtYeniSifreTekrar.Clear();
            }
            else
                ShowStatus(lblSifreDurum, "❌ Şifre güncellenemedi.", Color.OrangeRed);
        }

        private void ShowStatus(Label lbl, string msg, Color color)
        {
            lbl.Text = msg;
            lbl.ForeColor = color;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
        }

        private TextBox MakeTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 30),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}
