using System.Collections.Generic;

namespace ConsoleEShop.Models
{
    public class User
    {
        private static List<string> emails = new List<string>();
        public int Id { get; }
        public string email { get; set; } = null!;
        public string password { get; set; } = null!; //Unsafe!
        public bool IsAdmin { get; set; } = false;
        public decimal balance { get; set; } = 10M;

        public User(string email, string password, bool isAdmin)
        {
            if (emails.Contains(email))
            {
                return;
            }
            Id = emails.Count;
            emails.Add(email);
            this.email = email;
            this.password = password;
            IsAdmin = isAdmin;
        }

        
        public override string ToString()
        {
            string Role = IsAdmin ? "Admin" : "User";
            return $"Id: {Id}, Email: {email}, password: {password}, Role: {Role}";
        }
    }
}
