using BCrypt.Net;

namespace MassageSalonAutomation.Services
{
    /// <summary>
    /// BCrypt ile şifre hashleme ve doğrulama.
    /// </summary>
    public static class PasswordService
    {
        // BCrypt work factor (11 → ~100ms, yeterince güvenli)
        private const int WorkFactor = 11;

        /// <summary>
        /// Şifreyi BCrypt ile hashler.
        /// </summary>
        public static string Hash(string plainPassword)
            => BCrypt.Net.BCrypt.HashPassword(plainPassword, WorkFactor);

        /// <summary>
        /// Düz şifreyi hash ile karşılaştırır.
        /// </summary>
        public static bool Verify(string plainPassword, string hashedPassword)
            => BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);

        /// <summary>
        /// Mevcut hash BCrypt formatında mı? (eski plain text hesaplar için)
        /// </summary>
        public static bool IsBCryptHash(string password)
            => password.StartsWith("$2a$") || password.StartsWith("$2b$") || password.StartsWith("$2y$");

        /// <summary>
        /// Şifre kurallarını kontrol eder.
        /// </summary>
        public static (bool Valid, string Message) ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return (false, "Şifre boş olamaz.");
            if (password.Length < AppConfig.PasswordMinLength)
                return (false, $"Şifre en az {AppConfig.PasswordMinLength} karakter olmalıdır.");
            return (true, "OK");
        }
    }
}
