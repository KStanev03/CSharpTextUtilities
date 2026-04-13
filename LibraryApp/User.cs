using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp
{
    public class User
    {
        public string Username { get; set; }


        public string PasswordHash { get; set; }

        public string Role { get; set; } = "user";

        public User() { }

        public User(string username, string passwordHash,  string role = "user")
        {
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
        }
    }
}
