namespace MassageSalonAutomation.Models
{
    public class Masor
    {
        public int MasorId { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string? Telefon { get; set; }
        public string? Uzmanlik { get; set; }

        public string TamAd => $"{Ad} {Soyad}";
    }
}
