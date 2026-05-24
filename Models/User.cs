using System;

namespace MassageSalonAutomation.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Role { get; set; } = "User"; // "Admin" veya "User"
        public string? SecurityQuestion { get; set; }
        public string? SecurityAnswer { get; set; }
        public DateTime RegistrationDate { get; set; }

        // Oturum açmış kullanıcı
        private static User? _currentUser;
        public static User? CurrentUser
        {
            get { return _currentUser; }
            set { _currentUser = value; }
        }

        public bool IsAdmin => Role == "Admin";
    }
}
