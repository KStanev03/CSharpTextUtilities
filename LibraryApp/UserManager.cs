using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Security.Cryptography;


namespace LibraryApp
{
    public class UserManager
    {
        
            private List<User> _users;

            private readonly string _filePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "LibraryApp",
                "users.json"
            );

            public UserManager()
            {
                _users = new List<User>();
                LoadData();
            }


            public string Register(string username, string password)
            {
                if (string.IsNullOrWhiteSpace(username))
                    return "Потребителското име не може да е празно.";

                if (string.IsNullOrWhiteSpace(password))
                    return "Паролата не може да е празна.";

                if (password.Length < 4)
                    return "Паролата трябва да е поне 4 символа.";

                bool alreadyExists = _users.Any(u =>
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

                if (alreadyExists)
                    return "Това потребителско име вече е заето.";

                string hash = HashPassword(password);
                _users.Add(new User(username.Trim(), hash));
                SaveData();

                return null;
            }


            public User Login(string username, string password)
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    return null;

                string hash = HashPassword(password);

                return _users.FirstOrDefault(u =>
                    u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    u.PasswordHash == hash);
            }


            private string HashPassword(string password)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    StringBuilder sb = new StringBuilder();
                    foreach (byte b in bytes)
                        sb.Append(b.ToString("x2"));
                    return sb.ToString();
                }
            }

            private void SaveData()
            {
                string directory = Path.GetDirectoryName(_filePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(_filePath, JsonSerializer.Serialize(_users, options));
            }

            private void LoadData()
            {
                try
                {
                    if (File.Exists(_filePath))
                    {
                        string json = File.ReadAllText(_filePath);
                        if (!string.IsNullOrWhiteSpace(json))
                        _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                    }
                }
                catch { _users = new List<User>(); }

                if (!_users.Any(u => u.Role == "admin"))
                {
                    _users.Add(new User("admin", HashPassword("admin123"), "admin"));
                   SaveData();
                }
        }
    }
}
