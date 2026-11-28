using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PasswordHashLibrary
{
    // local DLL component used to securely hash passwords
    public class PasswordHasher
    {
        // converts a plain text password into  a sha256 hash
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // convert the password into bytes before hashing
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);

                // generate rhe sha256 hash
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                // convert the hash bytes into a readable hexadecimal string
                StringBuilder builder = new StringBuilder();

                foreach (byte b in hashBytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
