using PharmacyPOS.Models;

namespace PharmacyPOS.Helpers
{
    public static class SessionHelper
    {
        public static User? CurrentUser { get; private set; }
        public static bool IsLoggedIn   => CurrentUser != null;
        public static bool IsAdmin      => CurrentUser?.IsAdmin == true;

        public static void Login(User user)  => CurrentUser = user;
        public static void Logout()          => CurrentUser = null;
    }
}
