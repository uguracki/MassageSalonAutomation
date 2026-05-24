namespace MassageSalonAutomation
{
    /// <summary>
    /// Uygulama genelinde kullanılan yapılandırma ayarları.
    /// SMTP bilgilerini buraya girin.
    /// </summary>
    public static class AppConfig
    {
        // ─── SMTP Ayarları ─────────────────────────────────────────────
        // Gmail kullanıyorsanız: SmtpHost = "smtp.gmail.com", Port = 587
        // Outlook:               SmtpHost = "smtp.office365.com", Port = 587
        // !! App Password kullanın (Gmail → Google Hesabı → Güvenlik → Uygulama şifreleri)

        public static string SmtpHost        = "smtp.gmail.com";
        public static int    SmtpPort        = 587;
        public static string SmtpUsername = "muhammeduguracki@gmail.com";
        public static string SmtpPassword = "lddtapjaouopqajz";
        public static string SmtpSenderEmail = "muhammeduguracki@gmail.com";
        public static string SmtpSenderName  = "Huzur Masaj Salonu";

        // ─── Token Ayarları ────────────────────────────────────────────
        /// <summary>Token geçerlilik süresi (dakika)</summary>
        public static int ResetTokenExpiryMinutes = 30;

        /// <summary>Token uzunluğu (rakam sayısı)</summary>
        public static int ResetTokenLength = 6;

        // ─── Şifre Kuralları ───────────────────────────────────────────
        public static int PasswordMinLength = 6;
    }
}
