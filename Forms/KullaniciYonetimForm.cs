using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public class KullaniciYonetimForm : Form
    {
        private DataGridView dgvKullanicilar;
        private Label lblBaslik, lblBilgi;
        private Button btnYenile, btnSil;
        private Panel pnlGrid;
        private int selectedUserId = -1;

        public KullaniciYonetimForm()
        {
            InitializeComponents();
            Listele();
        }

        private void InitializeComponents()
        {
            this.BackColor = Color.White;

            lblBaslik = new Label
            {
                Text = "👥  Kullanıcı Yönetimi",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 15),
                AutoSize = true
            };
            this.Controls.Add(lblBaslik);

            btnYenile = new Button
            {
                Text = "🔄  Yenile",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(820, 12),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Click += (s, e) => Listele();
            this.Controls.Add(btnYenile);

            btnSil = new Button
            {
                Text = "🗑  Kullanıcı Sil",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(700, 12),
                Size = new Size(115, 32),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;
            this.Controls.Add(btnSil);

            pnlGrid = new Panel
            {
                Location = new Point(20, 55),
                Size = new Size(1020, 450),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlGrid);

            dgvKullanicilar = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvKullanicilar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvKullanicilar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKullanicilar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvKullanicilar.EnableHeadersVisualStyles = false;
            dgvKullanicilar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvKullanicilar.SelectionChanged += (s, e) =>
            {
                if (dgvKullanicilar.SelectedRows.Count > 0)
                    selectedUserId = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["UserId"].Value);
            };
            pnlGrid.Controls.Add(dgvKullanicilar);

            lblBilgi = new Label
            {
                Text = "⚠ Admin hesabı silinemez.",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Gray,
                Location = new Point(20, 515),
                AutoSize = true
            };
            this.Controls.Add(lblBilgi);
        }

        private void Listele()
        {
            try
            {
                List<User> users = DatabaseManager.GetAllUsers();
                dgvKullanicilar.DataSource = users;

                // Sütunları düzenle
                if (dgvKullanicilar.Columns.Count > 0)
                {
                    dgvKullanicilar.Columns["UserId"].HeaderText = "ID";
                    dgvKullanicilar.Columns["UserId"].Width = 50;
                    dgvKullanicilar.Columns["Username"].HeaderText = "Kullanıcı Adı";
                    dgvKullanicilar.Columns["FullName"].HeaderText = "Ad Soyad";
                    dgvKullanicilar.Columns["Email"].HeaderText = "E-posta";
                    dgvKullanicilar.Columns["Phone"].HeaderText = "Telefon";
                    dgvKullanicilar.Columns["Role"].HeaderText = "Rol";
                    // Gizlenecek kolonlar
                    dgvKullanicilar.Columns["Password"].Visible = false;
                    dgvKullanicilar.Columns["SecurityQuestion"].Visible = false;
                    dgvKullanicilar.Columns["SecurityAnswer"].Visible = false;
                    dgvKullanicilar.Columns["RegistrationDate"].Visible = false;
                    dgvKullanicilar.Columns["IsAdmin"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcılar yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (selectedUserId == -1)
            {
                MessageBox.Show("Lütfen silinecek kullanıcıyı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mevcut admin silinemez
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                string role = dgvKullanicilar.SelectedRows[0].Cells["Role"].Value?.ToString() ?? "";
                if (role == "Admin")
                {
                    MessageBox.Show("Admin hesabı silinemez!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var onay = MessageBox.Show("Bu kullanıcıyı silmek istediğinizden emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                if (DatabaseManager.DeleteUser(selectedUserId))
                {
                    MessageBox.Show("✅ Kullanıcı silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    selectedUserId = -1;
                    Listele();
                }
                else
                {
                    MessageBox.Show("Kullanıcı silinemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
