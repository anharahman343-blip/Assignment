using System.Security.Cryptography;
using System.Text;

namespace BazaarHub.Utils
{
    /// <summary>
    /// Converts plain-text passwords into lowercase 64-char SHA-256 hex hashes.
    /// Passwords are never stored or compared in plain text.
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder(bytes.Length * 2);
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
