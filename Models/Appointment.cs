using System;

namespace MassageSalonAutomation.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int UserId { get; set; }
        public int ServiceId { get; set; }
        public int StaffId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AppointmentDetail : Appointment
    {
        public string ServiceName { get; set; } = string.Empty;
        public double Price { get; set; }
        public string StaffName { get; set; } = string.Empty;

        public string FormattedDate => AppointmentDate.ToString("dddd, MMMM d, yyyy");
        public string FormattedTime => AppointmentTime.ToString(@"hh\:mm");
        public string FormattedDateTime => $"{FormattedDate} at {FormattedTime}";
        
        public string FormattedStatus
        {
            get
            {
                return Status switch
                {
                    "Pending" => "⏳ Pending",
                    "Confirmed" => "✅ Confirmed",
                    "Completed" => "🏁 Completed",
                    "Cancelled" => "❌ Cancelled",
                    _ => Status
                };
            }
        }

        public bool IsPast => AppointmentDate.Date < DateTime.Today || 
                             (AppointmentDate.Date == DateTime.Today && AppointmentTime < DateTime.Now.TimeOfDay);

        public bool IsToday => AppointmentDate.Date == DateTime.Today;

        public bool IsUpcoming => !IsPast;
    }
}