using System;

namespace MassageSalonAutomation.Models
{
    public class Service
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Duration { get; set; } // in minutes
        public double Price { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Duration} min, ${Price})";
        }
    }
}