using System;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;
using MassageSalonAutomation.Services;

namespace MassageSalonAutomation.Forms
{
    /// <summary>
    /// Şifremi Unuttum akışı — 3 adım:
    ///   1. E-posta gir → token üret → e-posta gönder
    ///   2. Gelen 6 haneli kodu gir → doğrula
    ///   3. Yeni şifre belirle → hashlenmiş kaydet
    /// </summary>
    public class ForgotPasswordForm : Form
    {
        // ── Adım izleyici ──────────────────────────────────────────────
        private int _currentStep = 1; // 1 | 2 | 3
        private User? _foundUser = null;
        private PasswordResetToken? _validToken = null;

        // ── Kontroller ─────────────────────────────────────────────────
        private Panel pnlHeader;
        private Label lblHeader, lblSubHeader;

        // Adım göstergesi
        private Panel pnlSteps;
        private Label lbl1, lbl2, lbl3;
        private Panel line12, line23;

        // İçerik panelleri (her adım için ayrı)
        private Panel pnlStep1, pnlStep2, pnlStep3;

        // Adım 1
        private Label lblEmailInfo;
        private TextBox txtEmail;
        private Button btnSendCode;
        private Label lblSendStatus;

        // Adım 2
        private Label lblCodeInfo;
        private TextBox[] txtCodeDigits = new TextBox[6];
        private Button btnVerifyCode;
        private Button btnResend;
        private Label lblCodeStatus;
        private System.Windows.Forms.Timer timerCountdown;
        private int _resendSeconds = 60;

        // Adım 3
        private Label lblNewPassInfo;
        private TextBox txtNewPass, txtConfirmPass;
        private Button btnResetPassword;
        private Label lblPassRule;

        // Alt butonlar
        private Button btnBack, btnCancel;

        public ForgotPasswordForm()
        {
            InitializeComponents();
            ShowStep(1);
        }

        // ═══════════════════════════════════════════════════════════════
        // UI KURULUM
        // ═══════════════════════════════════════════════════════════════
        private void InitializeComponents()
        {
            this.Text = "Şifremi Unuttum";
            this.Size = new Size(520, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // ── Header ────────────────────────────────────────────────
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70,
                BackColor = Color.FromArgb(79, 129, 189) };
            lblHeader = new Label {
                Text = "🔑  Şifre Sıfırlama",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(20, 12) };
            lblSubHeader = new Label {
                Text = "Hesabınıza erişimi geri kazanın",
                Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(200, 220, 255),
                AutoSize = true, Location = new Point(22, 44) };
            pnlHeader.Controls.AddRange(new Control[] { lblHeader, lblSubHeader });
            this.Controls.Add(pnlHeader);

            // ── Adım Göstergesi ───────────────────────────────────────
            pnlSteps = new Panel { Location = new Point(0, 70), Size = new Size(520, 55),
                BackColor = Color.FromArgb(245, 247, 250) };

            lbl1 = MakeStepLabel("1\nE-posta",  60);
            lbl2 = MakeStepLabel("2\nKodu Gir", 210);
            lbl3 = MakeStepLabel("3\nYeni Şifre",355);
            line12 = new Panel { Location = new Point(100, 18), Size = new Size(110, 2),
                BackColor = Color.FromArgb(200, 200, 200) };
            line23 = new Panel { Location = new Point(250, 18), Size = new Size(110, 2),
                BackColor = Color.FromArgb(200, 200, 200) };

            pnlSteps.Controls.AddRange(new Control[] { lbl1, lbl2, lbl3, line12, line23 });
            this.Controls.Add(pnlSteps);

            // ── Adım Panelleri ────────────────────────────────────────
            BuildStep1();
            BuildStep2();
            BuildStep3();

            // ── Alt Butonlar ──────────────────────────────────────────
            btnBack = new Button {
                Text = "◀ Geri", Size = new Size(100, 35),
                Location = new Point(30, 490), FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F), Cursor = Cursors.Hand };
            btnBack.Click += (s, e) => GoBack();
            this.Controls.Add(btnBack);

            btnCancel = new Button {
                Text = "İptal", Size = new Size(100, 35),
                Location = new Point(390, 490), FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F), Cursor = Cursors.Hand };
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            // Countdown Timer
            timerCountdown = new System.Windows.Forms.Timer { Interval = 1000 };
            timerCountdown.Tick += TimerCountdown_Tick;
        }

        private Label MakeStepLabel(string text, int x)
            => new Label {
                Text = text, Location = new Point(x, 8), Size = new Size(70, 38),
                Font = new Font("Segoe UI", 8F), TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.Gray };

        // ── Adım 1: E-posta Girişi ────────────────────────────────────
        private void BuildStep1()
        {
            pnlStep1 = new Panel { Location = new Point(40, 135), Size = new Size(440, 320),
                BackColor = Color.White };

            lblEmailInfo = new Label {
                Text = "Kayıtlı e-posta adresinize 6 haneli bir doğrulama kodu göndereceğiz.",
                Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(0, 10), Size = new Size(440, 40), AutoSize = false };
            pnlStep1.Controls.Add(lblEmailInfo);

            var lblE = new Label { Text = "E-posta Adresiniz *", Font = new Font("Segoe UI", 9.5F),
                Location = new Point(0, 60), AutoSize = true };
            pnlStep1.Controls.Add(lblE);

            txtEmail = new TextBox { Font = new Font("Segoe UI", 11F),
                Location = new Point(0, 83), Size = new Size(440, 30), PlaceholderText = "ornek@email.com" };
            txtEmail.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) BtnSendCode_Click(null!, null!); };
            pnlStep1.Controls.Add(txtEmail);

            btnSendCode = new Button {
                Text = "📧  Doğrulama Kodu Gönder", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Location = new Point(0, 130), Size = new Size(440, 42),
                BackColor = Color.FromArgb(79, 129, 189), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSendCode.FlatAppearance.BorderSize = 0;
            btnSendCode.Click += BtnSendCode_Click;
            pnlStep1.Controls.Add(btnSendCode);

            lblSendStatus = new Label {
                Text = "", Font = new Font("Segoe UI", 9F),
                Location = new Point(0, 185), Size = new Size(440, 40), AutoSize = false };
            pnlStep1.Controls.Add(lblSendStatus);

            this.Controls.Add(pnlStep1);
        }

        // ── Adım 2: Kod Doğrulama ─────────────────────────────────────
        private void BuildStep2()
        {
            pnlStep2 = new Panel { Location = new Point(40, 135), Size = new Size(440, 320),
                BackColor = Color.White, Visible = false };

            lblCodeInfo = new Label {
                Text = "E-postanıza gönderilen 6 haneli kodu girin:",
                Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(0, 10), AutoSize = true };
            pnlStep2.Controls.Add(lblCodeInfo);

            // 6 ayrı TextBox — daha kullanıcı dostu görünüm
            int startX = 20;
            for (int i = 0; i < 6; i++)
            {
                int idx = i;
                var tb = new TextBox {
                    MaxLength = 1, Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    Size = new Size(52, 44), Location = new Point(startX + i * 62, 55),
                    TextAlign = HorizontalAlignment.Center,
                    BorderStyle = BorderStyle.FixedSingle };
                tb.KeyPress += (s, e) => {
                    if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                        e.Handled = true;
                };
                tb.TextChanged += (s, e) => {
                    if (tb.Text.Length == 1 && idx < 5)
                        txtCodeDigits[idx + 1].Focus();
                };
                txtCodeDigits[i] = tb;
                pnlStep2.Controls.Add(tb);
            }

            btnVerifyCode = new Button {
                Text = "✔  Kodu Doğrula", Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Location = new Point(0, 120), Size = new Size(440, 42),
                BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnVerifyCode.FlatAppearance.BorderSize = 0;
            btnVerifyCode.Click += BtnVerifyCode_Click;
            pnlStep2.Controls.Add(btnVerifyCode);

            btnResend = new Button {
                Text = "Tekrar Gönder (60s)", Font = new Font("Segoe UI", 9F),
                Location = new Point(130, 175), Size = new Size(180, 30),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Enabled = false };
            btnResend.Click += BtnResend_Click;
            pnlStep2.Controls.Add(btnResend);

            lblCodeStatus = new Label {
                Text = "", Font = new Font("Segoe UI", 9.5F),
                Location = new Point(0, 215), Size = new Size(440, 40), AutoSize = false };
            pnlStep2.Controls.Add(lblCodeStatus);

            this.Controls.Add(pnlStep2);
        }

        // ── Adım 3: Yeni Şifre ────────────────────────────────────────
        private void BuildStep3()
        {
            pnlStep3 = new Panel { Location = new Point(40, 135), Size = new Size(440, 320),
                BackColor = Color.White, Visible = false };

            lblNewPassInfo = new Label {
                Text = "Yeni şifrenizi belirleyin:",
                Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(80,80,80),
                Location = new Point(0, 10), AutoSize = true };
            pnlStep3.Controls.Add(lblNewPassInfo);

            var lblNP = new Label { Text = "Yeni Şifre *", Font = new Font("Segoe UI", 9.5F),
                Location = new Point(0, 45), AutoSize = true };
            pnlStep3.Controls.Add(lblNP);
            txtNewPass = new TextBox { Font = new Font("Segoe UI", 11F),
                Location = new Point(0, 68), Size = new Size(440, 30), PasswordChar = '•' };
            txtNewPass.TextChanged += (s, e) => UpdateStrengthLabel();
            pnlStep3.Controls.Add(txtNewPass);

            lblPassRule = new Label {
                Text = $"En az {AppConfig.PasswordMinLength} karakter",
                Font = new Font("Segoe UI", 8.5F), ForeColor = Color.Gray,
                Location = new Point(0, 100), AutoSize = true };
            pnlStep3.Controls.Add(lblPassRule);

            var lblCP = new Label { Text = "Yeni Şifre (Tekrar) *", Font = new Font("Segoe UI", 9.5F),
                Location = new Point(0, 125), AutoSize = true };
            pnlStep3.Controls.Add(lblCP);
            txtConfirmPass = new TextBox { Font = new Font("Segoe UI", 11F),
                Location = new Point(0, 148), Size = new Size(440, 30), PasswordChar = '•' };
            pnlStep3.Controls.Add(txtConfirmPass);

            btnResetPassword = new Button {
                Text = "🔒  Şifreyi Yenile", Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(0, 195), Size = new Size(440, 45),
                BackColor = Color.FromArgb(79, 129, 189), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.Click += BtnResetPassword_Click;
            pnlStep3.Controls.Add(btnResetPassword);

            this.Controls.Add(pnlStep3);
        }

        // ═══════════════════════════════════════════════════════════════
        // ADIM YÖNETİMİ
        // ═══════════════════════════════════════════════════════════════
        private void ShowStep(int step)
        {
            _currentStep = step;
            pnlStep1.Visible = step == 1;
            pnlStep2.Visible = step == 2;
            pnlStep3.Visible = step == 3;
            btnBack.Visible  = step > 1 && step < 3; // Adım 3'te geri yok (token tek kullanımlık)

            // Adım göstergelerini güncelle
            UpdateStepIndicators(step);
        }

        private void UpdateStepIndicators(int active)
        {
            var activeColor  = Color.FromArgb(79, 129, 189);
            var doneColor    = Color.FromArgb(39, 174, 96);
            var inactiveColor= Color.Gray;

            lbl1.ForeColor = active > 1 ? doneColor : (active == 1 ? activeColor : inactiveColor);
            lbl2.ForeColor = active > 2 ? doneColor : (active == 2 ? activeColor : inactiveColor);
            lbl3.ForeColor = active == 3 ? activeColor : inactiveColor;

            lbl1.Font = new Font("Segoe UI", 8F, active == 1 ? FontStyle.Bold : FontStyle.Regular);
            lbl2.Font = new Font("Segoe UI", 8F, active == 2 ? FontStyle.Bold : FontStyle.Regular);
            lbl3.Font = new Font("Segoe UI", 8F, active == 3 ? FontStyle.Bold : FontStyle.Regular);

            line12.BackColor = active > 1 ? doneColor : Color.FromArgb(200, 200, 200);
            line23.BackColor = active > 2 ? doneColor : Color.FromArgb(200, 200, 200);
        }

        private void GoBack()
        {
            if (_currentStep == 2) ShowStep(1);
        }

        // ═══════════════════════════════════════════════════════════════
        // ADIM 1: KOD GÖNDER
        // ═══════════════════════════════════════════════════════════════
        private async void BtnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email) || !email.Contains('@'))
            {
                ShowStatus(lblSendStatus, "⚠ Geçerli bir e-posta adresi girin.", Color.OrangeRed);
                return;
            }

            // Kullanıcıyı bul
            User? user = DatabaseManager.FindUserByEmail(email);
            if (user == null)
            {
                // Güvenlik: "kayıtlı değil" yerine genel mesaj veriyoruz
                ShowStatus(lblSendStatus,
                    "✅ Eğer bu e-posta kayıtlıysa, kod gönderildi.\n(Test: Konsol penceresini kontrol edin)",
                    Color.FromArgb(39, 174, 96));
                return;
            }

            _foundUser = user;
            btnSendCode.Enabled = false;
            btnSendCode.Text = "Gönderiliyor...";

            try
            {
                // Token oluştur ve veritabanına kaydet
                string token = DatabaseManager.CreatePasswordResetToken(user.UserId);

                // E-posta göndermeyi arka planda dene
                string sendResult = await Task.Run(() =>
                {
                    try
                    {
                        EmailService.SendPasswordResetEmail(user.Email, user.FullName, token);
                        return "mail_ok";
                    }
                    catch (Exception ex)
                    {
                        return "mail_fail:" + ex.Message;
                    }
                });

                if (sendResult == "mail_ok")
                {
                    ShowStatus(lblSendStatus,
                        $"✅ Kod {MaskEmail(user.Email)} adresine gönderildi.",
                        Color.FromArgb(39, 174, 96));
                }
                else
                {
                    // E-posta gönderilemedi — geliştirme/test modunda kodu dialog'da göster
                    string failMsg = sendResult.Replace("mail_fail:", "");
                    string devMsg = $"[TEST MODU] SMTP hatası: {failMsg}\n\nDoğrulama kodunuz:\n\n{token}\n\n" +
                                   $"(AppConfig.cs dosyasına SMTP bilgilerini girerek e-posta gönderimini aktifleştirin.)";
                    MessageBox.Show(devMsg, "Geliştirici Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowStatus(lblSendStatus, "⚠ SMTP ayarlanmadı — kod yukarıdaki pencerede gösterildi.",
                        Color.OrangeRed);
                }

                // Countdown başlat ve bir sonraki adıma geç
                StartCountdown();
                ShowStep(2);
                txtCodeDigits[0].Focus();
            }
            catch (Exception ex)
            {
                ShowStatus(lblSendStatus, "❌ Hata: " + ex.Message, Color.Red);
                btnSendCode.Enabled = true;
                btnSendCode.Text = "📧  Doğrulama Kodu Gönder";
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // ADIM 2: KOD DOĞRULA
        // ═══════════════════════════════════════════════════════════════
        private void BtnVerifyCode_Click(object sender, EventArgs e)
        {
            string enteredToken = "";
            foreach (var tb in txtCodeDigits) enteredToken += tb.Text;

            if (enteredToken.Length < 6)
            {
                ShowStatus(lblCodeStatus, "⚠ Lütfen 6 haneli kodun tamamını girin.", Color.OrangeRed);
                return;
            }

            // Token doğrula (DB'den kontrol + süre kontrolü)
            PasswordResetToken? prt = DatabaseManager.ValidateResetToken(enteredToken);

            if (prt == null)
            {
                ShowStatus(lblCodeStatus,
                    "❌ Geçersiz veya süresi dolmuş kod.\nYeni kod için 'Tekrar Gönder'e tıklayın.",
                    Color.Red);
                ClearCodeBoxes();
                return;
            }

            // Kullanıcı eşleşmesi kontrolü
            if (_foundUser != null && prt.UserId != _foundUser.UserId)
            {
                ShowStatus(lblCodeStatus, "❌ Geçersiz token.", Color.Red);
                return;
            }

            _validToken = prt;
            timerCountdown.Stop();
            ShowStep(3);
            txtNewPass.Focus();
        }

        // ═══════════════════════════════════════════════════════════════
        // ADIM 3: ŞİFRE YENİLE
        // ═══════════════════════════════════════════════════════════════
        private void BtnResetPassword_Click(object sender, EventArgs e)
        {
            if (_validToken == null || _foundUser == null)
            {
                MessageBox.Show("Oturum hatası. Lütfen işlemi baştan başlatın.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ShowStep(1);
                return;
            }

            string newPass     = txtNewPass.Text;
            string confirmPass = txtConfirmPass.Text;

            // ── Şifre Kuralları ──────────────────────────────────────
            var (valid, msg) = PasswordService.ValidatePassword(newPass);
            if (!valid)
            {
                MessageBox.Show(msg, "Şifre Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ── Şifreler Aynı mı ─────────────────────────────────────
            if (newPass != confirmPass)
            {
                MessageBox.Show("Şifreler uyuşmuyor! Lütfen tekrar kontrol edin.",
                    "Şifre Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPass.Clear();
                txtConfirmPass.Focus();
                return;
            }

            // ── Token'ı geçersiz kıl (tek kullanımlık) ───────────────
            DatabaseManager.MarkTokenAsUsed(_validToken.Id);

            // ── Şifreyi hashlenmiş halde güncelle ────────────────────
            bool ok = DatabaseManager.UpdatePassword(_foundUser.UserId, newPass);

            if (ok)
            {
                MessageBox.Show(
                    "✅ Şifreniz başarıyla güncellendi!\n\nYeni şifrenizle giriş yapabilirsiniz.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("❌ Şifre güncellenemedi. Lütfen tekrar deneyin.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // YARDIMCI METODLAR
        // ═══════════════════════════════════════════════════════════════
        private void StartCountdown()
        {
            _resendSeconds = 60;
            btnResend.Enabled = false;
            btnResend.Text = $"Tekrar Gönder ({_resendSeconds}s)";
            timerCountdown.Start();
        }

        private void TimerCountdown_Tick(object? sender, EventArgs e)
        {
            _resendSeconds--;
            if (_resendSeconds <= 0)
            {
                timerCountdown.Stop();
                btnResend.Enabled = true;
                btnResend.Text = "Tekrar Gönder";
            }
            else
            {
                btnResend.Text = $"Tekrar Gönder ({_resendSeconds}s)";
            }
        }

        private async void BtnResend_Click(object sender, EventArgs e)
        {
            if (_foundUser == null) { ShowStep(1); return; }

            string token = DatabaseManager.CreatePasswordResetToken(_foundUser.UserId);
            ClearCodeBoxes();

            await Task.Run(() => {
                try { EmailService.SendPasswordResetEmail(_foundUser.Email, _foundUser.FullName, token); }
                catch (Exception ex) {
                    string devMsg = $"[TEST MODU] Yeni kod: {token}\nSMTP Hatası: {ex.Message}";
                    this.Invoke(() => MessageBox.Show(devMsg, "Yeni Kod", MessageBoxButtons.OK, MessageBoxIcon.Information));
                }
            });

            ShowStatus(lblCodeStatus, "✅ Yeni kod gönderildi.", Color.FromArgb(39, 174, 96));
            StartCountdown();
            txtCodeDigits[0].Focus();
        }

        private void ClearCodeBoxes()
        {
            foreach (var tb in txtCodeDigits) tb.Clear();
            txtCodeDigits[0].Focus();
        }

        private void UpdateStrengthLabel()
        {
            string pw = txtNewPass.Text;
            var (valid, msg) = PasswordService.ValidatePassword(pw);
            if (string.IsNullOrEmpty(pw))
            {
                lblPassRule.Text = $"En az {AppConfig.PasswordMinLength} karakter";
                lblPassRule.ForeColor = Color.Gray;
            }
            else if (!valid)
            {
                lblPassRule.Text = "⚠ " + msg;
                lblPassRule.ForeColor = Color.OrangeRed;
            }
            else if (pw.Length < 10)
            {
                lblPassRule.Text = "✔ Orta güçlükte";
                lblPassRule.ForeColor = Color.Orange;
            }
            else
            {
                lblPassRule.Text = "✔ Güçlü şifre";
                lblPassRule.ForeColor = Color.FromArgb(39, 174, 96);
            }
        }

        private void ShowStatus(Label lbl, string msg, Color color)
        {
            lbl.Text = msg; lbl.ForeColor = color;
        }

        private string MaskEmail(string email)
        {
            int at = email.IndexOf('@');
            if (at <= 2) return email;
            return email[0] + new string('*', at - 2) + email.Substring(at - 1);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerCountdown?.Stop();
            base.OnFormClosed(e);
        }
    }
}
