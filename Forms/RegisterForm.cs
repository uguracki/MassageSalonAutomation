using System;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) ||
                string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtConfirmPassword.Text) ||
                string.IsNullOrEmpty(txtFullName.Text) ||
                string.IsNullOrEmpty(txtEmail.Text))
            {
                MessageBox.Show("Lütfen zorunlu alanları doldurunuz.", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User newUser = new User
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Role = "User",
                SecurityQuestion = txtSecurityQuestion.Text.Trim(),
                SecurityAnswer = txtSecurityAnswer.Text.Trim()
            };

            bool success = DatabaseManager.RegisterUser(newUser);

            if (success)
            {
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsiniz.", "Kayıt Tamamlandı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Kayıt başarısız. Kullanıcı adı zaten kullanılıyor olabilir.", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();
    }

    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new Label(); this.txtUsername = new TextBox();
            this.label2 = new Label(); this.txtPassword = new TextBox();
            this.label3 = new Label(); this.txtConfirmPassword = new TextBox();
            this.label4 = new Label(); this.txtFullName = new TextBox();
            this.label5 = new Label(); this.txtEmail = new TextBox();
            this.label6 = new Label(); this.txtPhone = new TextBox();
            this.lblSecQ = new Label(); this.txtSecurityQuestion = new TextBox();
            this.lblSecA = new Label(); this.txtSecurityAnswer = new TextBox();
            this.btnRegister = new Button(); this.btnCancel = new Button();
            this.label7 = new Label(); this.panel1 = new Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();

            // panel1 (header)
            this.panel1.BackColor = Color.FromArgb(79, 129, 189);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Dock = DockStyle.Top;
            this.panel1.Height = 60;
            this.panel1.Name = "panel1";

            this.label7.AutoSize = true;
            this.label7.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            this.label7.ForeColor = Color.White;
            this.label7.Location = new Point(14, 15);
            this.label7.Text = "Yeni Hesap Oluştur";

            // Sol kolon
            SetupField(label1, "Kullanıcı Adı *", txtUsername, 31, 80, false);
            SetupField(label2, "Şifre *", txtPassword, 31, 145, true);
            SetupField(label3, "Şifre Tekrar *", txtConfirmPassword, 31, 210, true);
            SetupField(label4, "Ad Soyad *", txtFullName, 31, 275, false);

            // Sağ kolon
            SetupField(label5, "E-posta *", txtEmail, 310, 80, false);
            SetupField(label6, "Telefon", txtPhone, 310, 145, false);
            SetupField(lblSecQ, "Güvenlik Sorusu", txtSecurityQuestion, 310, 210, false);
            SetupField(lblSecA, "Güvenlik Cevabı", txtSecurityAnswer, 310, 275, false);

            // Butonlar
            this.btnRegister.BackColor = Color.FromArgb(79, 129, 189);
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = FlatStyle.Flat;
            this.btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRegister.ForeColor = Color.White;
            this.btnRegister.Location = new Point(200, 340);
            this.btnRegister.Size = new Size(120, 35);
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += btnRegister_Click;

            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Location = new Point(330, 340);
            this.btnCancel.Size = new Size(120, 35);
            this.btnCancel.Text = "İptal";
            this.btnCancel.Click += btnCancel_Click;

            // Form
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(620, 400);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.txtSecurityAnswer); this.Controls.Add(this.lblSecA);
            this.Controls.Add(this.txtSecurityQuestion); this.Controls.Add(this.lblSecQ);
            this.Controls.Add(this.txtPhone); this.Controls.Add(this.label6);
            this.Controls.Add(this.txtEmail); this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFullName); this.Controls.Add(this.label4);
            this.Controls.Add(this.txtConfirmPassword); this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPassword); this.Controls.Add(this.label2);
            this.Controls.Add(this.txtUsername); this.Controls.Add(this.label1);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Kayıt Ol";
            this.panel1.ResumeLayout(false); this.panel1.PerformLayout();
            this.ResumeLayout(false); this.PerformLayout();
        }

        private void SetupField(Label lbl, string text, TextBox txt, int x, int y, bool isPassword)
        {
            lbl.AutoSize = true; lbl.Location = new Point(x, y); lbl.Text = text;
            txt.Font = new Font("Segoe UI", 10F); txt.Location = new Point(x, y + 22);
            txt.Size = new Size(250, 27);
            if (isPassword) txt.PasswordChar = '•';
        }

        private Label label1, label2, label3, label4, label5, label6, lblSecQ, lblSecA, label7;
        private TextBox txtUsername, txtPassword, txtConfirmPassword, txtFullName, txtEmail, txtPhone, txtSecurityQuestion, txtSecurityAnswer;
        private Button btnRegister, btnCancel;
        private Panel panel1;
    }
}
