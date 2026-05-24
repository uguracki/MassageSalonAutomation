using System;

namespace MassageSalonAutomation.Models
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public bool IsActive { get; set; } = true;

        public override string ToString()
        {
            return Name;
        }
    }
}