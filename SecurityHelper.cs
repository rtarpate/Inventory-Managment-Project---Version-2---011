using System;
using System.Security.Cryptography;
using System.Text;

namespace Inventory_Managment_Project___Version_2___001
{
    public static class SecurityHelper
    {
        
        private static readonly string Salt = "InventoryApp_StaticSalt_2025";

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return string.Empty;

            string combined = password + Salt;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(combined);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            string hashedInput = HashPassword(enteredPassword);
            return hashedInput == storedHash;
        }
    }
}
