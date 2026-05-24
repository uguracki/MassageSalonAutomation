using System;
using System.Security.Cryptography;

namespace MassageSalonAutomation.Services
{
    /// <summary>
    /// Güvenli, tek kullanımlık şifre sıfırlama token'ı oluşturur.
    /// </summary>
    public static class TokenService
    {
        /// <summary>
        /// Cryptographically secure rastgele rakamsal token üretir.
        /// Örnek: "847291"
        /// </summary>
        public static string GenerateNumericToken(int length = 6)
        {
            var bytes = new byte[4];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            uint number = BitConverter.ToUInt32(bytes, 0);
            // length basamaklı sayıya mod al
            uint mod = (uint)Math.Pow(10, length);
            string token = (number % mod).ToString().PadLeft(length, '0');
            return token;
        }

        /// <summary>
        /// Token'ın süresi dolmuş mu kontrol eder.
        /// </summary>
        public static bool IsTokenExpired(DateTime createdAt)
        {
            return DateTime.UtcNow > createdAt.AddMinutes(AppConfig.ResetTokenExpiryMinutes);
        }
    }
}
