using System.Text.RegularExpressions;

namespace BazaarHub.Utils
{
    /// <summary>
    /// Reusable input validation helper methods for Login and Registration forms.
    /// </summary>
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidFullName(string name)
        {
            return Regex.IsMatch(name.Trim(), @"^[A-Za-z. ]{3,100}$");
        }

        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username.Trim(), @"^[A-Za-z0-9_.]{3,50}$");
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[A-Za-z]{2,}$");
        }

        public static bool IsValidBdPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true; // Phone is optional
            return Regex.IsMatch(phone.Trim(), @"^01[3-9]\d{8}$");
        }
    }
}
