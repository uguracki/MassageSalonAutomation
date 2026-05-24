using System;

namespace MassageSalonAutomation.Models
{
    /// <summary>
    /// Şifre sıfırlama token modeli.
    /// </summary>
    public class PasswordResetToken
    {
        public int    Id        { get; set; }
        public int    UserId    { get; set; }
        public string Token     { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool   IsUsed   { get; set; }

        // Navigation
        public string? UserEmail    { get; set; }
        public string? UserFullName { get; set; }
    }
}
