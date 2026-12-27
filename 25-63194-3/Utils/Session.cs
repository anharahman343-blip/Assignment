using BazaarHub.Models;

namespace BazaarHub.Utils
{
    /// <summary>
    /// Tracks the currently authenticated user across all forms during runtime.
    /// </summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
