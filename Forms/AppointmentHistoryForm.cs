using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Models;

namespace MassageSalonAutomation.Forms
{
    public partial class AppointmentHistoryForm : Form
    {
        private List<AppointmentDetail> appointments;

        public AppointmentHistoryForm()
        {
            InitializeComponent();
        }

        private void AppointmentHistoryForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            if (User.CurrentUser == null)
            {
                MessageBox.Show("Kullanýcý oturumu bulunamadý. Lütfen tekrar oturum açýn.", "Oturum Hatasý", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Clear existing panels
            flowLayoutUpcoming.Controls.Clear();
            flowLayoutPast.Controls.Clear();

            // Load appointments
            appointments = DatabaseManager.GetUserAppointments(User.CurrentUser.UserId);

            int upcomingCount = 0;
            int pastCount = 0;

            // Display appointments
            foreach (var appointment in appointments)
            {
                Panel panel = CreateAppointmentPanel(appointment);
                
                if (appointment.IsUpcoming)
                {
                    flowLayoutUpcoming.Controls.Add(panel);
                    upcomingCount++;
                }
                else
                {
                    flowLayoutPast.Controls.Add(panel);
                    pastCount++;
                }
            }

            // Update counts
            lblUpcomingCount.Text = $"({upcomingCount})";
            lblPastCount.Text = $"({pastCount})";

            // Show no appointments message if needed
            if (upcomingCount == 0)
            {
                Label noUpcoming = new Label
                {
                    Text = "Yaklaþan randevu yok",
                    AutoSize = true,
                    Margin = new Padding(10),
                    ForeColor = Color.Gray
                };
                flowLayoutUpcoming.Controls.Add(noUpcoming);
            }

            if (pastCount == 0)
            {
                Label noPast = new Label
                {
                    Text = "Geçmiþ randevu yok",
                    AutoSize = true,
                    Margin = new Padding(10),
                    ForeColor = Color.Gray
                };
                flowLayoutPast.Controls.Add(noPast);
            }
        }

        private Panel CreateAppointmentPanel(AppointmentDetail appointment)
        {
            Panel panel = new Panel
            {
                Width = flowLayoutUpcoming.Width - 25,
                Height = 140,
                Margin = new Padding(0, 0, 0, 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = appointment.IsToday ? Color.FromArgb(240, 249, 255) : Color.White
            };

            // Status label
            Label lblStatus = new Label
            {
                Text = appointment.FormattedStatus,
                AutoSize = true,
                Location = new Point(15, 15),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Set status color
            switch (appointment.Status)
            {
                case "Pending":
                    lblStatus.ForeColor = Color.Orange;
                    break;
                case "Confirmed":
                    lblStatus.ForeColor = Color.Green;
                    break;
                case "Completed":
                    lblStatus.ForeColor = Color.Gray;
                    break;
                case "Cancelled":
                    lblStatus.ForeColor = Color.Red;
                    break;
            }

            // Service name label
            Label lblServiceName = new Label
            {
                Text = appointment.ServiceName,
                AutoSize = false,
                Size = new Size(panel.Width - 30, 25),
                Location = new Point(15, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            // Date and time label
            Label lblDateTime = new Label
            {
                Text = appointment.FormattedDateTime,
                AutoSize = true,
                Location = new Point(15, 70),
                Font = new Font("Segoe UI", 9)
            };

            // Staff name label
            Label lblStaffName = new Label
            {
                Text = $"Therapist: {appointment.StaffName}",
                AutoSize = true,
                Location = new Point(15, 95),
                Font = new Font("Segoe UI", 9)
            };

            // Price label
            Label lblPrice = new Label
            {
                Text = $"${appointment.Price:F2}",
                AutoSize = true,
                Location = new Point(panel.Width - 80, 15),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            // Add controls to panel
            panel.Controls.Add(lblStatus);
            panel.Controls.Add(lblServiceName);
            panel.Controls.Add(lblDateTime);
            panel.Controls.Add(lblStaffName);
            panel.Controls.Add(lblPrice);

            // Add cancel button for pending and upcoming appointments
            if (appointment.Status == "Pending" && appointment.IsUpcoming)
            {
                Button btnCancel = new Button
                {
                    Text = "Ýptal",
                    Size = new Size(80, 30),
                    Location = new Point(panel.Width - 100, 95),
                    BackColor = Color.FromArgb(220, 53, 69),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                btnCancel.Click += (sender, e) =>
                {
                    DialogResult result = MessageBox.Show(
                        "Bu randevuyu iptal etmek istediðinizden emin misiniz?",
                        "Ýptal Onayýný Onayla",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        bool success = DatabaseManager.UpdateAppointmentStatus(appointment.AppointmentId, "Cancelled");
                        if (success)
                        {
                            MessageBox.Show("Randevu baþarýyla iptal edildi.", "Ýptal Onaylandý",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAppointments();
                        }
                        else
                        {
                            MessageBox.Show("Randevu iptal edilemedi. Lütfen tekrar deneyin.", "Ýptal Hatasý",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };

                panel.Controls.Add(btnCancel);
            }

            return panel;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }
    }

    partial class AppointmentHistoryForm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabUpcoming = new System.Windows.Forms.TabPage();
            this.flowLayoutUpcoming = new System.Windows.Forms.FlowLayoutPanel();
            this.tabPast = new System.Windows.Forms.TabPage();
            this.flowLayoutPast = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUpcomingCount = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblPastCount = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabUpcoming.SuspendLayout();
            this.tabPast.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl1.Controls.Add(this.tabUpcoming);
            this.tabControl1.Controls.Add(this.tabPast);
            this.tabControl1.Location = new System.Drawing.Point(12, 57);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(908, 624);
            this.tabControl1.TabIndex = 0;
            // 
            // tabUpcoming
            // 
            this.tabUpcoming.AutoScroll = true;
            this.tabUpcoming.Controls.Add(this.flowLayoutUpcoming);
            this.tabUpcoming.Location = new System.Drawing.Point(4, 29);
            this.tabUpcoming.Name = "tabUpcoming";
            this.tabUpcoming.Padding = new System.Windows.Forms.Padding(3);
            this.tabUpcoming.Size = new System.Drawing.Size(900, 591);
            this.tabUpcoming.TabIndex = 0;
            this.tabUpcoming.Text = "Yaklaþan Randevular";
            this.tabUpcoming.UseVisualStyleBackColor = true;
            // 
            // flowLayoutUpcoming
            // 
            this.flowLayoutUpcoming.AutoScroll = true;
            this.flowLayoutUpcoming.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutUpcoming.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutUpcoming.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutUpcoming.Name = "flowLayoutUpcoming";
            this.flowLayoutUpcoming.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutUpcoming.Size = new System.Drawing.Size(894, 585);
            this.flowLayoutUpcoming.TabIndex = 0;
            this.flowLayoutUpcoming.WrapContents = false;
            // 
            // tabPast
            // 
            this.tabPast.AutoScroll = true;
            this.tabPast.Controls.Add(this.flowLayoutPast);
            this.tabPast.Location = new System.Drawing.Point(4, 29);
            this.tabPast.Name = "tabPast";
            this.tabPast.Padding = new System.Windows.Forms.Padding(3);
            this.tabPast.Size = new System.Drawing.Size(900, 591);
            this.tabPast.TabIndex = 1;
            this.tabPast.Text = "Geçmiþ Randevular";
            this.tabPast.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPast
            // 
            this.flowLayoutPast.AutoScroll = true;
            this.flowLayoutPast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPast.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPast.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPast.Name = "flowLayoutPast";
            this.flowLayoutPast.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPast.Size = new System.Drawing.Size(894, 585);
            this.flowLayoutPast.TabIndex = 1;
            this.flowLayoutPast.WrapContents = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(16, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Yaklaþan Randevular";
            // 
            // lblUpcomingCount
            // 
            this.lblUpcomingCount.AutoSize = true;
            this.lblUpcomingCount.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblUpcomingCount.Location = new System.Drawing.Point(233, 20);
            this.lblUpcomingCount.Name = "lblUpcomingCount";
            this.lblUpcomingCount.Size = new System.Drawing.Size(27, 23);
            this.lblUpcomingCount.TabIndex = 2;
            this.lblUpcomingCount.Text = "(0)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.Location = new System.Drawing.Point(323, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(168, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Geçmiþ Randevular";
            // 
            // lblPastCount
            // 
            this.lblPastCount.AutoSize = true;
            this.lblPastCount.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblPastCount.Location = new System.Drawing.Point(497, 20);
            this.lblPastCount.Name = "lblPastCount";
            this.lblPastCount.Size = new System.Drawing.Size(27, 23);
            this.lblPastCount.TabIndex = 4;
            this.lblPastCount.Text = "(0)";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(129)))), ((int)(((byte)(189)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(800, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 36);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // AppointmentHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 693);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblPastCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblUpcomingCount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RandevuGeçmiþiFormu";
            this.Text = "Randevu Geçmiþi";
            this.Load += new System.EventHandler(this.AppointmentHistoryForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabUpcoming.ResumeLayout(false);
            this.tabPast.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabUpcoming;
        private System.Windows.Forms.TabPage tabPast;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutUpcoming;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPast;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUpcomingCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPastCount;
        private System.Windows.Forms.Button btnRefresh;
    }
}