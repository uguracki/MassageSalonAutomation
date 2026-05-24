using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public class MasorYonetimForm : Form
    {
        private DataGridView dgvMasorler;
        private TextBox txtAd, txtSoyad, txtTelefon, txtUzmanlik;
        private Label lblAd, lblSoyad, lblTelefon, lblUzmanlik, lblForm;
        private Button btnEkle, btnGuncelle, btnSil, btnTemizle;
        private Panel pnlForm, pnlGrid;

        private int selectedMasorId = -1;

        public MasorYonetimForm()
        {
            InitializeComponents();
            Listele();
        }

        private void InitializeComponents()
        {
            this.BackColor = Color.White;

            // ── Başlık ────────────────────────────────────────────
            lblForm = new Label
            {
                Text = "🧑‍⚕️  Masör Yönetimi",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(20, 15),
                AutoSize = true
            };
            this.Controls.Add(lblForm);

            // ── Sol: Form Alanı ───────────────────────────────────
            pnlForm = new Panel
            {
                Location = new Point(20, 55),
                Size = new Size(320, 420),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlForm);

            int y = 20;
            int gap = 60;

            // Ad
            lblAd = CreateLabel("Ad *", 15, y); pnlForm.Controls.Add(lblAd); y += 22;
            txtAd = CreateTextBox(15, y, 285); pnlForm.Controls.Add(txtAd); y += gap;

            // Soyad
            lblSoyad = CreateLabel("Soyad *", 15, y); pnlForm.Controls.Add(lblSoyad); y += 22;
            txtSoyad = CreateTextBox(15, y, 285); pnlForm.Controls.Add(txtSoyad); y += gap;

            // Telefon
            lblTelefon = CreateLabel("Telefon", 15, y); pnlForm.Controls.Add(lblTelefon); y += 22;
            txtTelefon = CreateTextBox(15, y, 285); pnlForm.Controls.Add(txtTelefon); y += gap;

            // Uzmanlık
            lblUzmanlik = CreateLabel("Uzmanlık", 15, y); pnlForm.Controls.Add(lblUzmanlik); y += 22;
            txtUzmanlik = CreateTextBox(15, y, 285); pnlForm.Controls.Add(txtUzmanlik); y += gap;

            // Butonlar
            btnEkle = CreateButton("➕  Ekle", Color.FromArgb(39, 174, 96), 15, y);
            btnEkle.Click += BtnEkle_Click;
            pnlForm.Controls.Add(btnEkle);

            btnGuncelle = CreateButton("✏  Güncelle", Color.FromArgb(52, 152, 219), 145, y);
            btnGuncelle.Click += BtnGuncelle_Click;
            pnlForm.Controls.Add(btnGuncelle);

            y += 45;
            btnSil = CreateButton("🗑  Sil", Color.FromArgb(231, 76, 60), 15, y);
            btnSil.Click += BtnSil_Click;
            pnlForm.Controls.Add(btnSil);

            btnTemizle = CreateButton("🔄  Temizle", Color.FromArgb(149, 165, 166), 145, y);
            btnTemizle.Click += BtnTemizle_Click;
            pnlForm.Controls.Add(btnTemizle);

            // ── Sağ: DataGridView ─────────────────────────────────
            pnlGrid = new Panel
            {
                Location = new Point(360, 55),
                Size = new Size(680, 420),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(pnlGrid);

            dgvMasorler = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5F),
                GridColor = Color.FromArgb(220, 220, 220)
            };
            dgvMasorler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvMasorler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMasorler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvMasorler.EnableHeadersVisualStyles = false;
            dgvMasorler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvMasorler.SelectionChanged += DgvMasorler_SelectionChanged;
            pnlGrid.Controls.Add(dgvMasorler);
        }

        // ─────────────────────────────────────────────────────────
        // VERİTABANI İŞLEMLERİ
        // ─────────────────────────────────────────────────────────
        private void Listele()
        {
            try
            {
                List<Masor> liste = DatabaseManager.GetAllMasorler();
                dgvMasorler.DataSource = liste;

                // Sütun başlıklarını Türkçe yap
                if (dgvMasorler.Columns.Count > 0)
                {
                    dgvMasorler.Columns["MasorId"].HeaderText = "ID";
                    dgvMasorler.Columns["MasorId"].Width = 50;
                    dgvMasorler.Columns["Ad"].HeaderText = "Ad";
                    dgvMasorler.Columns["Soyad"].HeaderText = "Soyad";
                    dgvMasorler.Columns["Telefon"].HeaderText = "Telefon";
                    dgvMasorler.Columns["Uzmanlik"].HeaderText = "Uzmanlık";
                    dgvMasorler.Columns["TamAd"].Visible = false; // hesaplanan alan gizle
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste yüklenemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!FormValid()) return;

            Masor yeni = new Masor
            {
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Uzmanlik = txtUzmanlik.Text.Trim()
            };

            if (DatabaseManager.AddMasor(yeni))
            {
                MessageBox.Show("✅ Masör başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            else
            {
                MessageBox.Show("Masör eklenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (selectedMasorId == -1)
            {
                MessageBox.Show("Lütfen güncellenecek masörü listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!FormValid()) return;

            Masor guncellenen = new Masor
            {
                MasorId = selectedMasorId,
                Ad = txtAd.Text.Trim(),
                Soyad = txtSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Uzmanlik = txtUzmanlik.Text.Trim()
            };

            if (DatabaseManager.UpdateMasor(guncellenen))
            {
                MessageBox.Show("✅ Masör başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                Listele();
            }
            else
            {
                MessageBox.Show("Masör güncellenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (selectedMasorId == -1)
            {
                MessageBox.Show("Lütfen silinecek masörü listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Bu masörü silmek istediğinizden emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                if (DatabaseManager.DeleteMasor(selectedMasorId))
                {
                    MessageBox.Show("✅ Masör silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Temizle();
                    Listele();
                }
                else
                {
                    MessageBox.Show("Masör silinemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e) => Temizle();

        private void DgvMasorler_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMasorler.SelectedRows.Count == 0) return;

            var row = dgvMasorler.SelectedRows[0];
            selectedMasorId = Convert.ToInt32(row.Cells["MasorId"].Value);
            txtAd.Text = row.Cells["Ad"].Value?.ToString() ?? "";
            txtSoyad.Text = row.Cells["Soyad"].Value?.ToString() ?? "";
            txtTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
            txtUzmanlik.Text = row.Cells["Uzmanlik"].Value?.ToString() ?? "";
        }

        private void Temizle()
        {
            txtAd.Clear(); txtSoyad.Clear(); txtTelefon.Clear(); txtUzmanlik.Clear();
            selectedMasorId = -1;
            dgvMasorler.ClearSelection();
        }

        private bool FormValid()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ─────────────────────────────────────────────────────────
        // YARDIMCI FONKSİYONLAR
        // ─────────────────────────────────────────────────────────
        private Label CreateLabel(string text, int x, int y) => new Label
        {
            Text = text, Location = new Point(x, y), AutoSize = true,
            Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(80, 80, 80)
        };

        private TextBox CreateTextBox(int x, int y, int w) => new TextBox
        {
            Location = new Point(x, y), Size = new Size(w, 28),
            Font = new Font("Segoe UI", 10F)
        };

        private Button CreateButton(string text, Color color, int x, int y)
        {
            var btn = new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(120, 35),
                BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
