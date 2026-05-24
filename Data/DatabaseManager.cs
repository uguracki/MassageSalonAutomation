using System;
using System.Collections.Generic;
using System.Data.SQLite;
using MassageSalonAutomation.Models;
using MassageSalonAutomation.Services;

namespace MassageSalonAutomation.Data
{
    public static class DatabaseManager
    {
        private static readonly string connectionString = "Data Source=MassageSalon.db;Version=3;";

        // ═══════════════════════════════════════════════════════════════
        // INIT
        // ═══════════════════════════════════════════════════════════════
        public static void InitializeDatabase()
        {
            if (!System.IO.File.Exists("MassageSalon.db"))
                SQLiteConnection.CreateFile("MassageSalon.db");

            CreateTables();
            AddSampleData();
        }

        private static void CreateTables()
        {
            // Users
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Users (
                    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    Email TEXT NOT NULL UNIQUE,
                    Phone TEXT,
                    Role TEXT NOT NULL DEFAULT 'User',
                    SecurityQuestion TEXT,
                    SecurityAnswer TEXT,
                    RegistrationDate TEXT DEFAULT CURRENT_TIMESTAMP
                );");

            // Services
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Services (
                    ServiceId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Duration INTEGER NOT NULL,
                    Price REAL NOT NULL
                );");

            // Staff
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Staff (
                    StaffId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Specialization TEXT,
                    IsActive INTEGER DEFAULT 1
                );");

            // Masorler
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Masorler (
                    MasorId INTEGER PRIMARY KEY AUTOINCREMENT,
                    Ad TEXT NOT NULL,
                    Soyad TEXT NOT NULL,
                    Telefon TEXT,
                    Uzmanlik TEXT
                );");

            // Appointments
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Appointments (
                    AppointmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    ServiceId INTEGER NOT NULL,
                    StaffId INTEGER NOT NULL,
                    AppointmentDate TEXT NOT NULL,
                    AppointmentTime TEXT NOT NULL,
                    Status TEXT DEFAULT 'Pending',
                    Notes TEXT,
                    CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (UserId) REFERENCES Users(UserId),
                    FOREIGN KEY (ServiceId) REFERENCES Services(ServiceId),
                    FOREIGN KEY (StaffId) REFERENCES Staff(StaffId)
                );");

            // PasswordResetTokens — yeni tablo
            ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS PasswordResetTokens (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Token TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    IsUsed INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (UserId) REFERENCES Users(UserId)
                );");

            // Migration: mevcut DB'ye yeni kolonları ekle
            TryAlter("Users", "Role TEXT NOT NULL DEFAULT 'User'");
            TryAlter("Users", "SecurityQuestion TEXT");
            TryAlter("Users", "SecurityAnswer TEXT");
        }

        private static void TryAlter(string table, string colDef)
        {
            try { ExecuteNonQuery($"ALTER TABLE {table} ADD COLUMN {colDef}"); } catch { }
        }

        private static void AddSampleData()
        {
            if (Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Services")) == 0)
            {
                foreach (var s in new[] {
                    ("İsveç Masajı","Rahatlatıcı tam vücut masajı",60,800.0),
                    ("Derin Doku Masajı","Derin kas katmanlarına odaklanır",60,900.0),
                    ("Sıcak Taş Masajı","Isıtılmış taşlarla masaj",90,1100.0),
                    ("Aromaterapi Masajı","Uçucu yağlarla masaj",75,950.0),
                    ("Refleksoloji","Basınç noktalarına odaklanan ayak masajı",45,650.0)
                })
                    ExecuteNonQuery("INSERT INTO Services (Name,Description,Duration,Price) VALUES (@n,@d,@du,@p)",
                        new() { ["@n"]=s.Item1,["@d"]=s.Item2,["@du"]=s.Item3,["@p"]=s.Item4 });
            }

            if (Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Staff")) == 0)
            {
                foreach (var st in new[] {
                    ("Ayşe Kaya","İsveç Masajı, Derin Doku"),
                    ("Mehmet Yılmaz","Sıcak Taş, Aromaterapi"),
                    ("Fatma Demir","Refleksoloji, İsveç Masajı")
                })
                    ExecuteNonQuery("INSERT INTO Staff (Name,Specialization,IsActive) VALUES (@n,@s,1)",
                        new() { ["@n"]=st.Item1, ["@s"]=st.Item2 });
            }

            // Admin kullanıcı — şifre BCrypt ile hashlenmiş
            if (Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Role='Admin'")) == 0)
            {
                string hashedPw = PasswordService.Hash("123456");
                ExecuteNonQuery(@"
                    INSERT INTO Users (Username,Password,FullName,Email,Phone,Role,SecurityQuestion,SecurityAnswer)
                    VALUES (@u,@p,@fn,@e,@ph,'Admin',@sq,@sa)",
                    new() {
                        ["@u"]="admin", ["@p"]=hashedPw,
                        ["@fn"]="Sistem Yöneticisi", ["@e"]="admin@salon.com",
                        ["@ph"]="0500 000 00 00",
                        ["@sq"]="İlk evcil hayvanınızın adı?", ["@sa"]="karabas"
                    });
            }

            // Demo kullanıcı
            if (Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Users WHERE Role='User'")) == 0)
            {
                string hashedPwUser = PasswordService.Hash("123456");
                ExecuteNonQuery(@"
                    INSERT INTO Users (Username,Password,FullName,Email,Phone,Role,SecurityQuestion,SecurityAnswer)
                    VALUES (@u,@p,@fn,@e,@ph,'User',@sq,@sa)",
                    new() {
                        ["@u"]="kullanici", ["@p"]=hashedPwUser,
                        ["@fn"]="Ahmet Yılmaz", ["@e"]="kullanici@salon.com",
                        ["@ph"]="0532 111 22 33",
                        ["@sq"]="İlk evcil hayvanınızın adı?", ["@sa"]="pamuk"
                    });
            }

            if (Convert.ToInt32(ExecuteScalar("SELECT COUNT(*) FROM Masorler")) == 0)
            {
                ExecuteNonQuery("INSERT INTO Masorler (Ad,Soyad,Telefon,Uzmanlik) VALUES ('Ayşe','Kaya','0533 111 22 33','Sırt Masajı')", null);
                ExecuteNonQuery("INSERT INTO Masorler (Ad,Soyad,Telefon,Uzmanlik) VALUES ('Mehmet','Yılmaz','0532 222 33 44','Refleksoloji')", null);
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // CORE HELPERS
        // ═══════════════════════════════════════════════════════════════
        public static void ExecuteNonQuery(string query, Dictionary<string, object>? parameters = null)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            using var cmd = new SQLiteCommand(query, conn);
            if (parameters != null)
                foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Key, p.Value);
            cmd.ExecuteNonQuery();
        }

        public static SQLiteDataReader ExecuteReader(string query, Dictionary<string, object>? parameters = null)
        {
            var conn = new SQLiteConnection(connectionString);
            conn.Open();
            var cmd = new SQLiteCommand(query, conn);
            if (parameters != null)
                foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Key, p.Value);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }

        public static object? ExecuteScalar(string query, Dictionary<string, object>? parameters = null)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();
            using var cmd = new SQLiteCommand(query, conn);
            if (parameters != null)
                foreach (var p in parameters) cmd.Parameters.AddWithValue(p.Key, p.Value);
            return cmd.ExecuteScalar();
        }

        // ═══════════════════════════════════════════════════════════════
        // USER METHODS
        // ═══════════════════════════════════════════════════════════════
        public static bool RegisterUser(User user)
        {
            try
            {
                // Şifreyi hashle
                string hashed = PasswordService.IsBCryptHash(user.Password)
                    ? user.Password
                    : PasswordService.Hash(user.Password);

                ExecuteNonQuery(@"
                    INSERT INTO Users (Username,Password,FullName,Email,Phone,Role,SecurityQuestion,SecurityAnswer)
                    VALUES (@u,@p,@fn,@e,@ph,@r,@sq,@sa)",
                    new() {
                        ["@u"]=user.Username, ["@p"]=hashed,
                        ["@fn"]=user.FullName, ["@e"]=user.Email,
                        ["@ph"]=(object?)user.Phone ?? DBNull.Value,
                        ["@r"]=user.Role,
                        ["@sq"]=(object?)user.SecurityQuestion ?? DBNull.Value,
                        ["@sa"]=(object?)user.SecurityAnswer ?? DBNull.Value
                    });
                return true;
            }
            catch { return false; }
        }

        /// <summary>
        /// Kullanıcı girişi — BCrypt ve eski plain text şifre desteği.
        /// </summary>
        public static User? AuthenticateUser(string username, string password)
        {
            using var reader = ExecuteReader(@"
                SELECT UserId,Username,FullName,Email,Phone,RegistrationDate,Role,SecurityQuestion,SecurityAnswer,Password
                FROM Users WHERE Username=@u",
                new() { ["@u"] = username });

            if (!reader.Read()) return null;

            string storedPassword = reader.GetString(9);
            bool isValid;

            // BCrypt hash mi, yoksa düz metin mi?
            if (PasswordService.IsBCryptHash(storedPassword))
                isValid = PasswordService.Verify(password, storedPassword);
            else
                isValid = storedPassword == password; // eski hesaplar için geçiş desteği

            if (!isValid) return null;

            return new User
            {
                UserId   = reader.GetInt32(0),
                Username = reader.GetString(1),
                FullName = reader.GetString(2),
                Email    = reader.GetString(3),
                Phone    = reader.IsDBNull(4) ? null : reader.GetString(4),
                RegistrationDate = DateTime.Parse(reader.GetString(5)),
                Role     = reader.IsDBNull(6) ? "User" : reader.GetString(6),
                SecurityQuestion = reader.IsDBNull(7) ? null : reader.GetString(7),
                SecurityAnswer   = reader.IsDBNull(8) ? null : reader.GetString(8)
            };
        }

        public static User? FindUserByEmail(string email)
        {
            using var reader = ExecuteReader(
                "SELECT UserId,Username,FullName,Email,SecurityQuestion,SecurityAnswer FROM Users WHERE Email=@e",
                new() { ["@e"] = email });

            if (!reader.Read()) return null;
            return new User
            {
                UserId   = reader.GetInt32(0),
                Username = reader.GetString(1),
                FullName = reader.GetString(2),
                Email    = reader.GetString(3),
                SecurityQuestion = reader.IsDBNull(4) ? null : reader.GetString(4),
                SecurityAnswer   = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
        }

        public static User? FindUserByUsernameOrEmail(string value)
        {
            using var reader = ExecuteReader(
                "SELECT UserId,Username,FullName,Email,SecurityQuestion,SecurityAnswer FROM Users WHERE Username=@v OR Email=@v",
                new() { ["@v"] = value });

            if (!reader.Read()) return null;
            return new User
            {
                UserId   = reader.GetInt32(0),
                Username = reader.GetString(1),
                FullName = reader.GetString(2),
                Email    = reader.GetString(3),
                SecurityQuestion = reader.IsDBNull(4) ? null : reader.GetString(4),
                SecurityAnswer   = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
        }

        /// <summary>
        /// Şifreyi BCrypt ile hashlenmiş halde günceller.
        /// </summary>
        public static bool UpdatePassword(int userId, string newPlainPassword)
        {
            try
            {
                string hashed = PasswordService.Hash(newPlainPassword);
                ExecuteNonQuery("UPDATE Users SET Password=@p WHERE UserId=@id",
                    new() { ["@p"] = hashed, ["@id"] = userId });
                return true;
            }
            catch { return false; }
        }

        public static List<User> GetAllUsers()
        {
            var list = new List<User>();
            using var reader = ExecuteReader("SELECT UserId,Username,FullName,Email,Phone,Role FROM Users ORDER BY UserId");
            while (reader.Read())
                list.Add(new User {
                    UserId=reader.GetInt32(0), Username=reader.GetString(1),
                    FullName=reader.GetString(2), Email=reader.GetString(3),
                    Phone=reader.IsDBNull(4)?null:reader.GetString(4),
                    Role=reader.IsDBNull(5)?"User":reader.GetString(5)
                });
            return list;
        }

        public static bool DeleteUser(int userId)
        {
            try { ExecuteNonQuery("DELETE FROM Users WHERE UserId=@id", new() { ["@id"]=userId }); return true; }
            catch { return false; }
        }

        // ═══════════════════════════════════════════════════════════════
        // PASSWORD RESET TOKEN METHODS
        // ═══════════════════════════════════════════════════════════════

        /// <summary>
        /// Kullanıcı için yeni token oluşturur (önceki tokenları geçersiz kılar).
        /// </summary>
        public static string CreatePasswordResetToken(int userId)
        {
            // Eski tokenları devre dışı bırak
            ExecuteNonQuery("UPDATE PasswordResetTokens SET IsUsed=1 WHERE UserId=@uid AND IsUsed=0",
                new() { ["@uid"] = userId });

            // Yeni token oluştur
            string token = TokenService.GenerateNumericToken(AppConfig.ResetTokenLength);
            string createdAt = DateTime.UtcNow.ToString("o"); // ISO 8601

            ExecuteNonQuery(
                "INSERT INTO PasswordResetTokens (UserId,Token,CreatedAt,IsUsed) VALUES (@uid,@t,@ca,0)",
                new() { ["@uid"]=userId, ["@t"]=token, ["@ca"]=createdAt });

            return token;
        }

        /// <summary>
        /// Token'ı doğrular. Null dönerse geçersiz/kullanılmış/süresi dolmuş.
        /// </summary>
        public static PasswordResetToken? ValidateResetToken(string token)
        {
            using var reader = ExecuteReader(@"
                SELECT prt.Id, prt.UserId, prt.Token, prt.CreatedAt, prt.IsUsed,
                       u.Email, u.FullName
                FROM PasswordResetTokens prt
                JOIN Users u ON u.UserId = prt.UserId
                WHERE prt.Token = @t AND prt.IsUsed = 0
                ORDER BY prt.Id DESC LIMIT 1",
                new() { ["@t"] = token });

            if (!reader.Read()) return null;

            var prt = new PasswordResetToken
            {
                Id          = reader.GetInt32(0),
                UserId      = reader.GetInt32(1),
                Token       = reader.GetString(2),
                CreatedAt   = DateTime.Parse(reader.GetString(3)).ToUniversalTime(),
                IsUsed      = reader.GetInt32(4) == 1,
                UserEmail   = reader.IsDBNull(5) ? null : reader.GetString(5),
                UserFullName= reader.IsDBNull(6) ? null : reader.GetString(6)
            };

            // Süre kontrolü
            if (TokenService.IsTokenExpired(prt.CreatedAt))
            {
                // Süresi dolmuşsa işaretle
                ExecuteNonQuery("UPDATE PasswordResetTokens SET IsUsed=1 WHERE Id=@id",
                    new() { ["@id"] = prt.Id });
                return null;
            }

            return prt;
        }

        /// <summary>
        /// Token'ı kullanılmış olarak işaretle (tek kullanımlık).
        /// </summary>
        public static void MarkTokenAsUsed(int tokenId)
        {
            ExecuteNonQuery("UPDATE PasswordResetTokens SET IsUsed=1 WHERE Id=@id",
                new() { ["@id"] = tokenId });
        }

        // ═══════════════════════════════════════════════════════════════
        // MASOR METHODS
        // ═══════════════════════════════════════════════════════════════
        public static List<Masor> GetAllMasorler()
        {
            var list = new List<Masor>();
            using var reader = ExecuteReader("SELECT MasorId,Ad,Soyad,Telefon,Uzmanlik FROM Masorler ORDER BY MasorId");
            while (reader.Read())
                list.Add(new Masor {
                    MasorId=reader.GetInt32(0), Ad=reader.GetString(1), Soyad=reader.GetString(2),
                    Telefon=reader.IsDBNull(3)?null:reader.GetString(3),
                    Uzmanlik=reader.IsDBNull(4)?null:reader.GetString(4)
                });
            return list;
        }

        public static bool AddMasor(Masor m)
        {
            try {
                ExecuteNonQuery("INSERT INTO Masorler (Ad,Soyad,Telefon,Uzmanlik) VALUES (@a,@s,@t,@u)",
                    new() { ["@a"]=m.Ad,["@s"]=m.Soyad,
                            ["@t"]=(object?)m.Telefon??DBNull.Value,
                            ["@u"]=(object?)m.Uzmanlik??DBNull.Value });
                return true;
            } catch { return false; }
        }

        public static bool UpdateMasor(Masor m)
        {
            try {
                ExecuteNonQuery("UPDATE Masorler SET Ad=@a,Soyad=@s,Telefon=@t,Uzmanlik=@u WHERE MasorId=@id",
                    new() { ["@a"]=m.Ad,["@s"]=m.Soyad,
                            ["@t"]=(object?)m.Telefon??DBNull.Value,
                            ["@u"]=(object?)m.Uzmanlik??DBNull.Value,["@id"]=m.MasorId });
                return true;
            } catch { return false; }
        }

        public static bool DeleteMasor(int id)
        {
            try { ExecuteNonQuery("DELETE FROM Masorler WHERE MasorId=@id", new() { ["@id"]=id }); return true; }
            catch { return false; }
        }

        // ═══════════════════════════════════════════════════════════════
        // SERVICE / STAFF / APPOINTMENT METHODS (mevcut)
        // ═══════════════════════════════════════════════════════════════
        public static List<Service> GetAllServices()
        {
            var list = new List<Service>();
            using var reader = ExecuteReader("SELECT ServiceId,Name,Description,Duration,Price FROM Services");
            while (reader.Read())
                list.Add(new Service { ServiceId=reader.GetInt32(0),Name=reader.GetString(1),
                    Description=reader.IsDBNull(2)?null:reader.GetString(2),
                    Duration=reader.GetInt32(3),Price=reader.GetDouble(4) });
            return list;
        }

        public static Service? GetServiceById(int id)
        {
            using var reader = ExecuteReader("SELECT ServiceId,Name,Description,Duration,Price FROM Services WHERE ServiceId=@id",
                new() { ["@id"]=id });
            if (!reader.Read()) return null;
            return new Service { ServiceId=reader.GetInt32(0),Name=reader.GetString(1),
                Description=reader.IsDBNull(2)?null:reader.GetString(2),
                Duration=reader.GetInt32(3),Price=reader.GetDouble(4) };
        }

        public static bool AddService(Service s)
        {
            try {
                ExecuteNonQuery("INSERT INTO Services (Name,Description,Duration,Price) VALUES (@n,@d,@du,@p)",
                    new() { ["@n"]=s.Name,["@d"]=(object?)s.Description??DBNull.Value,["@du"]=s.Duration,["@p"]=s.Price });
                return true;
            } catch { return false; }
        }

        public static List<Staff> GetAllStaff()
        {
            var list = new List<Staff>();
            using var reader = ExecuteReader("SELECT StaffId,Name,Specialization,IsActive FROM Staff WHERE IsActive=1");
            while (reader.Read())
                list.Add(new Staff { StaffId=reader.GetInt32(0),Name=reader.GetString(1),
                    Specialization=reader.IsDBNull(2)?null:reader.GetString(2),
                    IsActive=reader.GetInt32(3)!=0 });
            return list;
        }

        public static Staff? GetStaffById(int id)
        {
            using var reader = ExecuteReader("SELECT StaffId,Name,Specialization,IsActive FROM Staff WHERE StaffId=@id",
                new() { ["@id"]=id });
            if (!reader.Read()) return null;
            return new Staff { StaffId=reader.GetInt32(0),Name=reader.GetString(1),
                Specialization=reader.IsDBNull(2)?null:reader.GetString(2),
                IsActive=reader.GetInt32(3)!=0 };
        }

        public static bool AddStaff(Staff s)
        {
            try {
                ExecuteNonQuery("INSERT INTO Staff (Name,Specialization,IsActive) VALUES (@n,@sp,@a)",
                    new() { ["@n"]=s.Name,["@sp"]=(object?)s.Specialization??DBNull.Value,["@a"]=s.IsActive?1:0 });
                return true;
            } catch { return false; }
        }

        public static bool AddAppointment(Appointment a)
        {
            try {
                ExecuteNonQuery(@"
                    INSERT INTO Appointments (UserId,ServiceId,StaffId,AppointmentDate,AppointmentTime,Status,Notes)
                    VALUES (@uid,@sid,@stid,@date,@time,@status,@notes)",
                    new() {
                        ["@uid"]=a.UserId,["@sid"]=a.ServiceId,["@stid"]=a.StaffId,
                        ["@date"]=a.AppointmentDate.ToString("yyyy-MM-dd"),
                        ["@time"]=a.AppointmentTime.ToString(),
                        ["@status"]=a.Status,["@notes"]=(object?)a.Notes??DBNull.Value
                    });
                return true;
            } catch { return false; }
        }

        public static List<AppointmentDetail> GetUserAppointments(int userId)
        {
            var list = new List<AppointmentDetail>();
            using var reader = ExecuteReader(@"
                SELECT a.AppointmentId,a.UserId,s.ServiceId,s.Name,s.Price,
                       st.StaffId,st.Name,a.AppointmentDate,a.AppointmentTime,
                       a.Status,a.Notes,a.CreatedAt
                FROM Appointments a
                JOIN Services s ON a.ServiceId=s.ServiceId
                JOIN Staff st ON a.StaffId=st.StaffId
                WHERE a.UserId=@uid
                ORDER BY CASE WHEN a.Status='Pending' THEN 1 WHEN a.Status='Confirmed' THEN 2 ELSE 3 END,
                         a.AppointmentDate DESC",
                new() { ["@uid"]=userId });
            while (reader.Read())
                list.Add(new AppointmentDetail {
                    AppointmentId=reader.GetInt32(0),UserId=reader.GetInt32(1),
                    ServiceId=reader.GetInt32(2),ServiceName=reader.GetString(3),
                    Price=reader.GetDouble(4),StaffId=reader.GetInt32(5),
                    StaffName=reader.GetString(6),
                    AppointmentDate=DateTime.Parse(reader.GetString(7)),
                    AppointmentTime=TimeSpan.Parse(reader.GetString(8)),
                    Status=reader.GetString(9),
                    Notes=reader.IsDBNull(10)?null:reader.GetString(10),
                    CreatedAt=DateTime.Parse(reader.GetString(11))
                });
            return list;
        }

        public static bool IsTimeSlotAvailable(int staffId, DateTime date, TimeSpan time)
        {
            int count = Convert.ToInt32(ExecuteScalar(@"
                SELECT COUNT(*) FROM Appointments
                WHERE StaffId=@sid AND AppointmentDate=@d AND AppointmentTime=@t
                AND Status IN ('Pending','Confirmed')",
                new() { ["@sid"]=staffId,["@d"]=date.ToString("yyyy-MM-dd"),["@t"]=time.ToString() }));
            return count == 0;
        }

        public static bool UpdateAppointmentStatus(int appointmentId, string status)
        {
            try {
                ExecuteNonQuery("UPDATE Appointments SET Status=@s WHERE AppointmentId=@id",
                    new() { ["@s"]=status,["@id"]=appointmentId });
                return true;
            } catch { return false; }
        }
    }
}
