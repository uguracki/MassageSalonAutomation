using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            if (User.CurrentUser != null)
            {
                lblUserName.Text = User.CurrentUser.FullName;
                
                OpenChildForm(new AppointmentHistoryForm());
                btnAppointmentHistory.BackColor = Color.FromArgb(77, 96, 130);
                
                lblCurrentTab.Text = "Randevularım";
            }
            else
            {
                MessageBox.Show("Kullanıcı oturumu bulunamadı. Lütfen tekrar giriş yapın.", "Oturum Hatası", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();

                var loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        private Form? activeForm = null;

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            
            panelContent.Controls.Add(childForm);
            panelContent.Tag = childForm;
            
            childForm.BringToFront();
            childForm.Show();
        }

        private void btnNewAppointment_Click(object sender, EventArgs e)
        {
            ResetButtonColors();
            btnNewAppointment.BackColor = Color.FromArgb(77, 96, 130);
            
            OpenChildForm(new BookAppointmentForm());
            lblCurrentTab.Text = "Yeni Randevu Al";
        }

        private void btnAppointmentHistory_Click(object sender, EventArgs e)
        {
            ResetButtonColors();
            btnAppointmentHistory.BackColor = Color.FromArgb(77, 96, 130);
            
            OpenChildForm(new AppointmentHistoryForm());
            lblCurrentTab.Text = "Randevularım";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            User.CurrentUser = null;
            
            this.Close();
            
            var loginForm = new LoginForm();
            loginForm.Show();
        }

        private void ResetButtonColors()
        {
            btnNewAppointment.BackColor = Color.FromArgb(79, 129, 189);
            btnAppointmentHistory.BackColor = Color.FromArgb(79, 129, 189);
        }

        private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms.Count == 0)
            {
                Application.Exit();
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Huzur Masaj Salonu Yönetim Sistemine Hoş Geldiniz!\n\n" +
                "Yeni randevu almak için:\n" +
                "1. 'Randevu Al' butonuna tıklayın\n" +
                "2. Masaj paketini seçin\n" +
                "3. Tarih ve saat seçin\n" +
                "4. Terapist seçin\n" +
                "5. 'Randevu Al' butonuna tıklayın\n\n" +
                "Randevularınızı görüntülemek için:\n" +
                "1. 'Randevularım' butonuna tıklayın\n" +
                "2. Geçmiş ve gelecek randevularınızı görüntüleyin\n\n" +
                "Daha fazla yardım için sistem yöneticinizle iletişime geçin.",
                "Yardım", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            var ayarlar = new AyarlarForm();
            ayarlar.ShowDialog(this);
        }
    }

    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAppointmentHistory = new System.Windows.Forms.Button();
            this.btnNewAppointment = new System.Windows.Forms.Button();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblCurrentTab = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            
            // panelSidebar
            this.panelSidebar.BackColor = Color.FromArgb(79, 129, 189);
            this.panelSidebar.Controls.Add(this.btnSettings);
            this.panelSidebar.Controls.Add(this.btnHelp);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnAppointmentHistory);
            this.panelSidebar.Controls.Add(this.btnNewAppointment);
            this.panelSidebar.Controls.Add(this.lblUserName);
            this.panelSidebar.Controls.Add(this.pictureBox1);
            this.panelSidebar.Controls.Add(this.label1);
            this.panelSidebar.Dock = DockStyle.Left;
            this.panelSidebar.Location = new Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new Size(250, 753);
            this.panelSidebar.TabIndex = 0;
            
            // btnSettings
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatStyle = FlatStyle.Flat;
            this.btnSettings.Font = new Font("Segoe UI", 10.2F);
            this.btnSettings.ForeColor = Color.White;
            this.btnSettings.Location = new Point(0, 384);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new Size(250, 45);
            this.btnSettings.TabIndex = 7;
            this.btnSettings.Text = "Ayarlar";
            this.btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new EventHandler(this.btnSettings_Click);
            
            // btnHelp
            this.btnHelp.FlatAppearance.BorderSize = 0;
            this.btnHelp.FlatStyle = FlatStyle.Flat;
            this.btnHelp.Font = new Font("Segoe UI", 10.2F);
            this.btnHelp.ForeColor = Color.White;
            this.btnHelp.Location = new Point(0, 333);
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new Size(250, 45);
            this.btnHelp.TabIndex = 6;
            this.btnHelp.Text = "Yardım";
            this.btnHelp.TextAlign = ContentAlignment.MiddleLeft;
            this.btnHelp.UseVisualStyleBackColor = true;
            this.btnHelp.Click += new EventHandler(this.btnHelp_Click);
            
            // btnLogout
            this.btnLogout.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10.2F);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(0, 698);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(250, 45);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new EventHandler(this.btnLogout_Click);
            
            // btnAppointmentHistory
            this.btnAppointmentHistory.FlatAppearance.BorderSize = 0;
            this.btnAppointmentHistory.FlatStyle = FlatStyle.Flat;
            this.btnAppointmentHistory.Font = new Font("Segoe UI", 10.2F);
            this.btnAppointmentHistory.ForeColor = Color.White;
            this.btnAppointmentHistory.Location = new Point(0, 282);
            this.btnAppointmentHistory.Name = "btnAppointmentHistory";
            this.btnAppointmentHistory.Size = new Size(250, 45);
            this.btnAppointmentHistory.TabIndex = 4;
            this.btnAppointmentHistory.Text = "Randevularım";
            this.btnAppointmentHistory.TextAlign = ContentAlignment.MiddleLeft;
            this.btnAppointmentHistory.UseVisualStyleBackColor = true;
            this.btnAppointmentHistory.Click += new EventHandler(this.btnAppointmentHistory_Click);
            
            // btnNewAppointment
            this.btnNewAppointment.FlatAppearance.BorderSize = 0;
            this.btnNewAppointment.FlatStyle = FlatStyle.Flat;
            this.btnNewAppointment.Font = new Font("Segoe UI", 10.2F);
            this.btnNewAppointment.ForeColor = Color.White;
            this.btnNewAppointment.Location = new Point(0, 231);
            this.btnNewAppointment.Name = "btnNewAppointment";
            this.btnNewAppointment.Size = new Size(250, 45);
            this.btnNewAppointment.TabIndex = 3;
            this.btnNewAppointment.Text = "Randevu Al";
            this.btnNewAppointment.TextAlign = ContentAlignment.MiddleLeft;
            this.btnNewAppointment.UseVisualStyleBackColor = true;
            this.btnNewAppointment.Click += new EventHandler(this.btnNewAppointment_Click);
            
            // lblUserName
            this.lblUserName.Font = new Font("Segoe UI", 10.2F);
            this.lblUserName.ForeColor = Color.White;
            this.lblUserName.Location = new Point(0, 173);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new Size(250, 25);
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "Kullanıcı Adı";
            this.lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            
            // pictureBox1
            this.pictureBox1.Location = new Point(85, 87);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(80, 80);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            
            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            this.label1.ForeColor = Color.White;
            this.label1.Location = new Point(30, 33);
            this.label1.Name = "label1";
            this.label1.Size = new Size(184, 38);
            this.label1.TabIndex = 0;
            this.label1.Text = "Huzur Masaj";
            
            // panelHeader
            this.panelHeader.BackColor = Color.FromArgb(243, 243, 243);
            this.panelHeader.Controls.Add(this.lblCurrentTab);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(250, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(932, 60);
            this.panelHeader.TabIndex = 1;
            
            // lblCurrentTab
            this.lblCurrentTab.AutoSize = true;
            this.lblCurrentTab.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            this.lblCurrentTab.ForeColor = Color.FromArgb(79, 129, 189);
            this.lblCurrentTab.Location = new Point(19, 15);
            this.lblCurrentTab.Name = "lblCurrentTab";
            this.lblCurrentTab.Size = new Size(192, 31);
            this.lblCurrentTab.TabIndex = 0;
            this.lblCurrentTab.Text = "Panel";
            
            // panelContent
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.Location = new Point(250, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new Size(932, 693);
            this.panelContent.TabIndex = 2;
            
            // DashboardForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.White;
            this.ClientSize = new Size(1182, 753);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new Size(1000, 700);
            this.Name = "DashboardForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Huzur Masaj - Panel";
            this.FormClosed += new FormClosedEventHandler(this.DashboardForm_FormClosed);
            this.Load += new EventHandler(this.DashboardForm_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnNewAppointment;
        private System.Windows.Forms.Button btnAppointmentHistory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblCurrentTab;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnSettings;
    }
}