using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.Helpers
{
    // Who is using the program right now. The Log In screen fills this in (SignIn) and
    // Log Out / closing the program clears it (SignOut).
    // While nobody is signed in, actions are logged as "System".
    public static class CurrentUser
    {
        public static int? UserId { get; private set; } = null;
        public static string Username { get; private set; } = "System";
        public static string FullName { get; private set; } = "System";
        public static string Role { get; private set; } = "";
        public static byte[]? ProfilePicture { get; private set; } = null;

        public static bool IsLoggedIn => UserId != null;
        public static bool IsAdmin => IsLoggedIn && Role == UserRoles.Admin;

        // Raised when the signed-in user's own name or picture is changed (so the sidebar card can refresh).
        public static event Action? ProfileChanged;

        public static void SignIn(User user)
        {
            Apply(user);
        }

        // Called after the admin edits their own account.
        public static void Refresh(User user)
        {
            Apply(user);
            ProfileChanged?.Invoke();
        }

        public static void SignOut()
        {
            UserId = null;
            Username = "System";
            FullName = "System";
            Role = "";
            ProfilePicture = null;
        }

        private static void Apply(User user)
        {
            UserId = user.UserId;
            Username = user.Username;
            FullName = user.FullName;
            Role = user.Role;
            ProfilePicture = user.ProfilePicture;
        }
    }
}
