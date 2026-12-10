namespace ClinicManagementSystem.Models
{
    // The only two roles in the system. There is exactly one Admin (the database enforces this).
    public static class UserRoles
    {
        public const string Admin = "Admin";
        public const string Staff = "Staff";
    }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = "";
        public string Role { get; set; } = UserRoles.Staff;
        public bool IsActive { get; set; } = true;
        public byte[]? ProfilePicture { get; set; }

        // "Ana Maria Reyes" (middle name is skipped when empty)
        public string FullName
        {
            get
            {
                string[] parts = { FirstName, MiddleName ?? "", LastName };
                return string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()));
            }
        }
    }
}
