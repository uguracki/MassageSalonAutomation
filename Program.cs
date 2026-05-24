using MassageSalonAutomation.Data;
using MassageSalonAutomation.Forms;
using MassageSalonAutomation.Tests;

namespace MassageSalonAutomation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanını başlat
            DatabaseManager.InitializeDatabase();

#if DEBUG
            // DEBUG modunda tüm testleri çalıştır (konsol penceresinde sonuçları göster)
            // Release'de testler atlanır
            AllocConsole();
            ForgotPasswordTests.RunAll();
#endif

            // Uygulamayı başlat
            Application.Run(new LoginForm());
        }

#if DEBUG
        // Debug modunda konsol penceresi açmak için
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool AllocConsole();
#endif
    }
}
