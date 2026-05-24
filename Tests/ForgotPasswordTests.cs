// ═══════════════════════════════════════════════════════════════════════
// TEST SINIFI — Program.cs'de çağrılır (Debug modunda)
// Dotnet test runner gerektirmez; uygulama başlarken çalışır.
// ═══════════════════════════════════════════════════════════════════════
using System;
using MassageSalonAutomation.Data;
using MassageSalonAutomation.Services;

namespace MassageSalonAutomation.Tests
{
    public static class ForgotPasswordTests
    {
        private static int _pass = 0;
        private static int _fail = 0;

        public static void RunAll()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║   ŞIFREMI UNUTTUM — OTOMATİK TEST SÜİTİ         ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

            TestPasswordHashing();
            TestPasswordValidation();
            TestTokenGeneration();
            TestTokenExpiry();
            TestDatabaseTokenFlow();
            TestInvalidToken();
            TestExpiredToken();
            TestPasswordUpdate();

            Console.WriteLine($"\n{'─',50}");
            Console.WriteLine($"SONUÇ: {_pass} geçti ✅   {_fail} başarısız ❌");
            Console.WriteLine($"{'─',50}\n");
        }

        // ── Test 1: BCrypt Hashleme ───────────────────────────────────
        private static void TestPasswordHashing()
        {
            Console.WriteLine("▶ Test 1: BCrypt Şifre Hashleme");
            string plain = "test1234";
            string hashed = PasswordService.Hash(plain);

            Assert("Hash boş olmamalı", !string.IsNullOrEmpty(hashed));
            Assert("Hash BCrypt formatında olmalı", PasswordService.IsBCryptHash(hashed));
            Assert("Doğru şifre doğrulanmalı", PasswordService.Verify(plain, hashed));
            Assert("Yanlış şifre reddedilmeli", !PasswordService.Verify("yanlis123", hashed));
            Assert("Aynı şifreden farklı hash üretilmeli",
                PasswordService.Hash(plain) != PasswordService.Hash(plain)); // salt farkı
            Console.WriteLine();
        }

        // ── Test 2: Şifre Kural Kontrolü ─────────────────────────────
        private static void TestPasswordValidation()
        {
            Console.WriteLine("▶ Test 2: Şifre Kural Kontrolü");
            Assert("Boş şifre reddedilmeli", !PasswordService.ValidatePassword("").Valid);
            Assert("Kısa şifre reddedilmeli", !PasswordService.ValidatePassword("abc").Valid);
            Assert($"{AppConfig.PasswordMinLength} karakterli şifre kabul edilmeli",
                PasswordService.ValidatePassword(new string('a', AppConfig.PasswordMinLength)).Valid);
            Assert("Uzun şifre kabul edilmeli", PasswordService.ValidatePassword("SuperGüçlüŞifre123!").Valid);
            Console.WriteLine();
        }

        // ── Test 3: Token Üretimi ─────────────────────────────────────
        private static void TestTokenGeneration()
        {
            Console.WriteLine("▶ Test 3: Token Üretimi");
            string t1 = TokenService.GenerateNumericToken(6);
            string t2 = TokenService.GenerateNumericToken(6);

            Assert("Token 6 haneli olmalı", t1.Length == 6);
            Assert("Token yalnızca rakam içermeli", long.TryParse(t1, out _));
            Assert("İki token farklı olmalı (olasılık)", t1 != t2);
            Console.WriteLine();
        }

        // ── Test 4: Token Süre Kontrolü ──────────────────────────────
        private static void TestTokenExpiry()
        {
            Console.WriteLine("▶ Test 4: Token Süre Kontrolü");
            var justNow   = DateTime.UtcNow;
            var longAgo   = DateTime.UtcNow.AddMinutes(-(AppConfig.ResetTokenExpiryMinutes + 1));
            var almostExp = DateTime.UtcNow.AddMinutes(-(AppConfig.ResetTokenExpiryMinutes - 1));

            Assert("Yeni token süresi dolmamış olmalı",   !TokenService.IsTokenExpired(justNow));
            Assert("Eski token süresi dolmuş olmalı",      TokenService.IsTokenExpired(longAgo));
            Assert("Neredeyse süresi dolmamış geçerli olmalı", !TokenService.IsTokenExpired(almostExp));
            Console.WriteLine();
        }

        // ── Test 5: DB Token Akışı ────────────────────────────────────
        private static void TestDatabaseTokenFlow()
        {
            Console.WriteLine("▶ Test 5: Veritabanı Token Akışı");
            try
            {
                // Admin kullanıcısının userId'sini bul
                var admin = DatabaseManager.FindUserByEmail("admin@salon.com");
                Assert("Admin kullanıcısı bulunmalı", admin != null);
                if (admin == null) { Console.WriteLine(); return; }

                // Token oluştur
                string token = DatabaseManager.CreatePasswordResetToken(admin.UserId);
                Assert("Token oluşturulmalı", !string.IsNullOrEmpty(token));
                Assert("Token 6 hane olmalı", token.Length == 6);

                // Doğrula
                var prt = DatabaseManager.ValidateResetToken(token);
                Assert("Token geçerli olmalı", prt != null);
                Assert("Token doğru userId'ye ait olmalı", prt?.UserId == admin.UserId);

                // Kullanılmış işaretle
                if (prt != null)
                {
                    DatabaseManager.MarkTokenAsUsed(prt.Id);
                    var prt2 = DatabaseManager.ValidateResetToken(token);
                    Assert("Kullanılmış token reddedilmeli", prt2 == null);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [HATA] {ex.Message}");
                _fail++;
            }
            Console.WriteLine();
        }

        // ── Test 6: Geçersiz Token ────────────────────────────────────
        private static void TestInvalidToken()
        {
            Console.WriteLine("▶ Test 6: Geçersiz Token Testi");
            var prt = DatabaseManager.ValidateResetToken("000000");
            Assert("Geçersiz token null döndürmeli", prt == null);

            var prt2 = DatabaseManager.ValidateResetToken("");
            Assert("Boş token null döndürmeli", prt2 == null);
            Console.WriteLine();
        }

        // ── Test 7: Süresi Dolmuş Token Simülasyonu ──────────────────
        private static void TestExpiredToken()
        {
            Console.WriteLine("▶ Test 7: Süresi Dolmuş Token Simülasyonu");
            // Geçmiş tarihli createdAt ile IsTokenExpired kontrolü
            var expired = DateTime.UtcNow.AddMinutes(-(AppConfig.ResetTokenExpiryMinutes + 5));
            Assert("Süresi dolmuş token reddedilmeli", TokenService.IsTokenExpired(expired));

            var valid = DateTime.UtcNow.AddMinutes(-1);
            Assert("1 dakika önce üretilen token geçerli olmalı", !TokenService.IsTokenExpired(valid));
            Console.WriteLine();
        }

        // ── Test 8: Şifre Güncelleme ─────────────────────────────────
        private static void TestPasswordUpdate()
        {
            Console.WriteLine("▶ Test 8: Şifre Güncelleme (DB)");
            try
            {
                var admin = DatabaseManager.FindUserByEmail("admin@salon.com");
                Assert("Admin bulunmalı", admin != null);
                if (admin == null) { Console.WriteLine(); return; }

                // Şifreyi güncelle
                bool ok = DatabaseManager.UpdatePassword(admin.UserId, "admin123");
                Assert("Şifre güncellenmeli", ok);

                // Yeni şifreyle giriş yapılabilmeli
                var authenticated = DatabaseManager.AuthenticateUser("admin", "admin123");
                Assert("Güncel şifre ile giriş yapılabilmeli", authenticated != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [HATA] {ex.Message}");
                _fail++;
            }
            Console.WriteLine();
        }

        // ── Assert Yardımcısı ─────────────────────────────────────────
        private static void Assert(string description, bool condition)
        {
            if (condition)
            {
                Console.WriteLine($"  ✅ {description}");
                _pass++;
            }
            else
            {
                Console.WriteLine($"  ❌ {description}");
                _fail++;
            }
        }
    }
}
