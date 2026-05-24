using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public partial class sSBookAppointmentForm : Form
    {
        private List<Service> services;
        private List<Staff> staffList;
        private readonly DateTime minDate = DateTime.Today;
        private readonly DateTime maxDate = DateTime.Today.AddMonths(3);

        public BookAppointmentForm()
        {
            InitializeComponent();
            
            // Load services and staff
            services = DatabaseManager.GetAllServices();
            staffList = DatabaseManager.GetAllStaff();
            
            LoadServices();
            LoadStaff();
            SetupDateAndTime();
        }

        private void LoadServices()
        {
            cmbService.DataSource = services;
            cmbService.DisplayMember = "Name";
            cmbService.ValueMember = "ServiceId";
            
            if (services.Count > 0)
            {
                cmbService.SelectedIndex = 0;
                UpdateServiceDetails();
            }
        }

        private void LoadStaff()
        {
            cmbStaff.DataSource = staffList;
            cmbStaff.DisplayMember = "Name";
            cmbStaff.ValueMember = "StaffId";
            
            if (staffList.Count > 0)
            {
                cmbStaff.SelectedIndex = 0;
            }
        }

        private void SetupDateAndTime()
        {
            // Setup date picker
            dtpDate.MinDate = minDate;
            dtpDate.MaxDate = maxDate;
            dtpDate.Value = minDate;
            
            // Setup time slots
            LoadTimeSlots();
        }

        private void LoadTimeSlots()
        {
            cmbTime.Items.Clear();
            
            // Load available time slots from 9 AM to 5 PM
            DateTime startTime = DateTime.Today.AddHours(9); // 9 AM
            DateTime endTime = DateTime.Today.AddHours(17);  // 5 PM
            
            for (DateTime time = startTime; time < endTime; time = time.AddMinutes(30))
            {
                cmbTime.Items.Add(time.TimeOfDay);
            }
            
            if (cmbTime.Items.Count > 0)
            {
                cmbTime.SelectedIndex = 0;
            }
        }

        private void cmbService_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateServiceDetails();
        }

        private void UpdateServiceDetails()
        {
            if (cmbService.SelectedItem is Service selectedService)
            {
                lblServiceDescription.Text = selectedService.Description;
                lblDuration.Text = $"{selectedService.Duration} minutes";
                lblPrice.Text = $"${selectedService.Price:F2}";
            }
        }

        private void btnCheckAvailability_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem == null || cmbStaff.SelectedItem == null || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm gerekli alanlarý seçin.", "Doðrulama Hatasý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int staffId = ((Staff)cmbStaff.SelectedItem).StaffId;
            DateTime selectedDate = dtpDate.Value.Date;
            TimeSpan selectedTime = (TimeSpan)cmbTime.SelectedItem;

            bool isAvailable = DatabaseManager.IsTimeSlotAvailable(staffId, selectedDate, selectedTime);

            if (isAvailable)
            {
                lblAvailability.Text = "Mevcut! Bu randevuyu alabilirsiniz.";
                lblAvailability.ForeColor = Color.Green;
                btnBook.Enabled = true;
            }
            else
            {
                lblAvailability.Text = "Mevcut deðil. Lütfen baþka bir zaman seçin.";
                lblAvailability.ForeColor = Color.Red;
                btnBook.Enabled = false;
            }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem == null || cmbStaff.SelectedItem == null || cmbTime.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm gerekli alanlarý seçin.", "Doðrulama Hatasý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (User.CurrentUser == null)
            {
                MessageBox.Show("Kullanýcý oturumu bulunamadý. Lütfen tekrar oturum açýn.", "Oturum Hatasý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int serviceId = ((Service)cmbService.SelectedItem).ServiceId;
            int staffId = ((Staff)cmbStaff.SelectedItem).StaffId;
            DateTime selectedDate = dtpDate.Value.Date;
            TimeSpan selectedTime = (TimeSpan)cmbTime.SelectedItem;
            string notes = txtNotes.Text;

            Appointment appointment = new Appointment
            {
                UserId = User.CurrentUser.UserId,
                ServiceId = serviceId,
                StaffId = staffId,
                AppointmentDate = selectedDate,
                AppointmentTime = selectedTime,
                Status = "Askýda olmasý",
                Notes = string.IsNullOrEmpty(notes) ? null : notes
            };

            bool success = DatabaseManager.AddAppointment(appointment);

            if (success)
            {
                MessageBox.Show("Randevu baþarýyla alýndý!", "Rezervasyon Onayý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Reset the form
                dtpDate.Value = minDate;
                cmbTime.SelectedIndex = 0;
                cmbService.SelectedIndex = 0;
                cmbStaff.SelectedIndex = 0;
                txtNotes.Text = string.Empty;
                lblAvailability.Text = string.Empty;
                btnBook.Enabled = false;
            }
            else
            {
                MessageBox.Show("Randevu alýnamadý. Lütfen tekrar deneyin.", "Rezervasyon Hatasý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            // Reset availability when date changes
            lblAvailability.Text = string.Empty;
            btnBook.Enabled = false;
        }

        private void cmbTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reset availability when time changes
            lblAvailability.Text = string.Empty;
            btnBook.Enabled = false;
        }

        private void cmbStaff_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reset availability when staff changes
            lblAvailability.Text = string.Empty;
            btnBook.Enabled = false;
        }
    }

    partial class BookAppointmentForm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblServiceDescription = new System.Windows.Forms.Label();
            this.cmbService = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbTime = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cmbStaff = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnCheckAvailability = new System.Windows.Forms.Button();
            this.lblAvailability = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblPrice);
            this.groupBox1.Controls.Add(this.lblDuration);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.lblServiceDescription);
            this.groupBox1.Controls.Add(this.cmbService);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.Location = new System.Drawing.Point(27, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(873, 158);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hizmet Seçimi";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrice.Location = new System.Drawing.Point(561, 105);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(45, 20);
            this.lblPrice.TabIndex = 6;
            this.lblPrice.Text = "$0.00";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDuration.Location = new System.Drawing.Point(561, 70);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(56, 20);
            this.lblDuration.TabIndex = 5;
            this.lblDuration.Text = "0 mins";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(509, 105);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Fiyat:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(487, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 20);
            this.label6.TabIndex = 3;
            this.label6.Text = "Süre:";
            // 
            // lblServiceDescription
            // 
            this.lblServiceDescription.AutoSize = true;
            this.lblServiceDescription.Location = new System.Drawing.Point(24, 85);
            this.lblServiceDescription.MaximumSize = new System.Drawing.Size(400, 0);
            this.lblServiceDescription.Name = "lblServiceDescription";
            this.lblServiceDescription.Size = new System.Drawing.Size(139, 20);
            this.lblServiceDescription.TabIndex = 2;
            this.lblServiceDescription.Text = "Hizmet Açýklamasý";
            // 
            // cmbService
            // 
            this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbService.FormattingEnabled = true;
            this.cmbService.Location = new System.Drawing.Point(126, 40);
            this.cmbService.Name = "cmbService";
            this.cmbService.Size = new System.Drawing.Size(370, 28);
            this.cmbService.TabIndex = 1;
            this.cmbService.SelectedIndexChanged += new System.EventHandler(this.cmbService_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hizmet";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.cmbTime);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dtpDate);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.Location = new System.Drawing.Point(27, 203);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(873, 100);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Randevu Tarihi ve Saati";
            // 
            // cmbTime
            // 
            this.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTime.FormattingEnabled = true;
            this.cmbTime.Location = new System.Drawing.Point(525, 43);
            this.cmbTime.Name = "cmbTime";
            this.cmbTime.Size = new System.Drawing.Size(200, 28);
            this.cmbTime.TabIndex = 3;
            this.cmbTime.SelectedIndexChanged += new System.EventHandler(this.cmbTime_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(475, 46);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Zaman:";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(126, 43);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 27);
            this.dtpDate.TabIndex = 1;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Tarih:";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.cmbStaff);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox3.Location = new System.Drawing.Point(27, 321);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(873, 100);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Personel Seçimi";
            // 
            // cmbStaff
            // 
            this.cmbStaff.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStaff.FormattingEnabled = true;
            this.cmbStaff.Location = new System.Drawing.Point(126, 43);
            this.cmbStaff.Name = "cmbStaff";
            this.cmbStaff.Size = new System.Drawing.Size(370, 28);
            this.cmbStaff.TabIndex = 1;
            this.cmbStaff.SelectedIndexChanged += new System.EventHandler(this.cmbStaff_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Personel Seçimi:";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.txtNotes);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox4.Location = new System.Drawing.Point(27, 439);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(873, 121);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Ek Bilgiler";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(126, 37);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(699, 60);
            this.txtNotes.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(67, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Notlar:";
            // 
            // btnCheckAvailability
            // 
            this.btnCheckAvailability.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(129)))), ((int)(((byte)(189)))));
            this.btnCheckAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckAvailability.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCheckAvailability.ForeColor = System.Drawing.Color.White;
            this.btnCheckAvailability.Location = new System.Drawing.Point(328, 586);
            this.btnCheckAvailability.Name = "btnCheckAvailability";
            this.btnCheckAvailability.Size = new System.Drawing.Size(178, 40);
            this.btnCheckAvailability.TabIndex = 4;
            this.btnCheckAvailability.Text = "Kontrol Etme";
            this.btnCheckAvailability.UseVisualStyleBackColor = false;
            this.btnCheckAvailability.Click += new System.EventHandler(this.btnCheckAvailability_Click);
            // 
            // lblAvailability
            // 
            this.lblAvailability.AutoSize = true;
            this.lblAvailability.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAvailability.Location = new System.Drawing.Point(328, 636);
            this.lblAvailability.Name = "lblAvailability";
            this.lblAvailability.Size = new System.Drawing.Size(0, 20);
            this.lblAvailability.TabIndex = 5;
            // 
            // btnBook
            // 
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnBook.Enabled = false;
            this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Location = new System.Drawing.Point(524, 586);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(178, 40);
            this.btnBook.TabIndex = 6;
            this.btnBook.Text = "Randevu Al";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // BookAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 693);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.lblAvailability);
            this.Controls.Add(this.btnCheckAvailability);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Randevu Formu Rezervasyonu";
            this.Text = "Randevu Al";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblServiceDescription;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbStaff;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnCheckAvailability;
        private System.Windows.Forms.Label lblAvailability;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
    }
}