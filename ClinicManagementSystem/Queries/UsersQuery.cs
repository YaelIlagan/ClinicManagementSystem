using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    public enum LoginResult
    {
        Success,
        InvalidCredentials,
        Inactive
    }

    // Log in + user accounts.
    // Rules: one Admin only (seeded by 05-users.sql, enforced by a unique index), everyone else is Staff.
    // Only the Admin can add or change accounts. Accounts are deactivated, never deleted.
    public static class UsersQuery
    {
        public const string StatusActive = "Active";
        public const string StatusInactive = "Inactive";

        // Used so a wrong username takes about as long to reject as a wrong password.
        private static readonly string DummyHash = PasswordHasher.Hash("not-a-real-password");

        private static void RequireAdmin()
        {
            if (!CurrentUser.IsAdmin)
                throw new UnauthorizedAccessException("Only the administrator can do this.");
        }

        // ---------- LOG IN ----------

        public static LoginResult Authenticate(string username, string password, out User? user)
        {
            user = null;

            DataTable table = DatabaseHelper.ExecuteQuery(@"
SELECT user_id, username, password_hash, first_name, middle_name, last_name, role, is_active, profile_picture
FROM Users
WHERE username = @Username",
                DatabaseHelper.Param("@Username", SqlDbType.VarChar, 50, username));

            if (table.Rows.Count == 0)
            {
                PasswordHasher.Verify(password, DummyHash);
                return LoginResult.InvalidCredentials;
            }

            DataRow row = table.Rows[0];
            if (!PasswordHasher.Verify(password, row["password_hash"].ToString() ?? ""))
                return LoginResult.InvalidCredentials;

            if (!Convert.ToBoolean(row["is_active"]))
                return LoginResult.Inactive;

            user = ReadUser(row);
            return LoginResult.Success;
        }

        // ---------- READ ----------

        // For the User Management grid and the Edit User drop-down. Empty keyword = everybody.
        public static DataTable GetUsers(string keyword = "", bool staffOnly = false)
        {
            string sql = @"
SELECT user_id,
       username,
       CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name,
       role,
       CASE WHEN is_active = 1 THEN 'Active' ELSE 'Inactive' END AS status
FROM Users
WHERE (@StaffOnly = 0 OR role <> 'Admin')
  AND (@Keyword IS NULL
       OR username LIKE @Keyword ESCAPE '\'
       OR CONCAT_WS(' ', first_name, middle_name, last_name) LIKE @Keyword ESCAPE '\'
       OR CONCAT_WS(' ', last_name, first_name) LIKE @Keyword ESCAPE '\'
       OR role LIKE @Keyword ESCAPE '\')
ORDER BY CASE WHEN role = 'Admin' THEN 0 ELSE 1 END, username";

            string? pattern = string.IsNullOrWhiteSpace(keyword) ? null : SqlText.Like(keyword);
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@StaffOnly", SqlDbType.Bit, 0, staffOnly),
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, pattern));
        }

        public static User? GetUserById(int userId)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(@"
SELECT user_id, username, first_name, middle_name, last_name, role, is_active, profile_picture
FROM Users
WHERE user_id = @UserId",
                DatabaseHelper.Param("@UserId", SqlDbType.Int, 0, userId));

            return table.Rows.Count == 0 ? null : ReadUser(table.Rows[0]);
        }

        private static User ReadUser(DataRow r)
        {
            return new User
            {
                UserId = Convert.ToInt32(r["user_id"]),
                Username = SqlText.ToText(r["username"]) ?? "",
                FirstName = SqlText.ToText(r["first_name"]) ?? "",
                MiddleName = SqlText.ToText(r["middle_name"]),
                LastName = SqlText.ToText(r["last_name"]) ?? "",
                Role = SqlText.ToText(r["role"]) ?? UserRoles.Staff,
                IsActive = Convert.ToBoolean(r["is_active"]),
                ProfilePicture = r["profile_picture"] == DBNull.Value ? null : (byte[])r["profile_picture"]
            };
        }

        // ---------- ADD (admin only, always creates Staff) ----------

        public static int InsertStaff(User u, string password)
        {
            RequireAdmin();

            int newId = DatabaseHelper.RunInTransaction<int>((conn, tran) =>
            {
                object? taken = DatabaseHelper.ExecuteScalar(
                    "SELECT 1 FROM Users WITH (UPDLOCK, HOLDLOCK) WHERE username = @Username", conn, tran,
                    DatabaseHelper.Param("@Username", SqlDbType.VarChar, 50, u.Username));

                if (taken != null)
                    throw new InvalidOperationException("That username is already taken. Please choose another one.");

                string sql = @"
INSERT INTO Users
    (username, password_hash, first_name, middle_name, last_name, role, is_active, profile_picture, created_at, updated_at)
VALUES
    (@Username, @PasswordHash, @FirstName, @MiddleName, @LastName, 'Staff', 1, @Picture, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object? id = DatabaseHelper.ExecuteScalar(sql, conn, tran,
                    DatabaseHelper.Param("@Username", SqlDbType.VarChar, 50, u.Username),
                    DatabaseHelper.Param("@PasswordHash", SqlDbType.VarChar, 255, PasswordHasher.Hash(password)),
                    DatabaseHelper.Param("@FirstName", SqlDbType.VarChar, 100, u.FirstName),
                    DatabaseHelper.Param("@MiddleName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(u.MiddleName)),
                    DatabaseHelper.Param("@LastName", SqlDbType.VarChar, 100, u.LastName),
                    DatabaseHelper.Param("@Picture", SqlDbType.VarBinary, 0, u.ProfilePicture));

                return Convert.ToInt32(id);
            }, IsolationLevel.Serializable);

            ActivityLogQuery.Write(ActivityLogQuery.ModuleUserManagement, ActivityLogQuery.ActionAdd,
                "Added staff account '" + u.Username + "' - " + u.FullName);
            return newId;
        }

        // ---------- UPDATE (admin only) ----------
        // Staff accounts only: the admin account cannot be edited. Username and role are never changed.
        // Blank newPassword keeps the old password, null newPicture keeps the old picture.

        public static bool UpdateUser(User u, string? newPassword, byte[]? newPicture)
        {
            RequireAdmin();

            User? target = GetUserById(u.UserId);
            if (target == null)
                return false;

            if (target.Role == UserRoles.Admin)
                throw new InvalidOperationException("The administrator account cannot be edited.");

            string sql = @"
UPDATE Users
SET first_name      = @FirstName,
    middle_name     = @MiddleName,
    last_name       = @LastName,
    is_active       = @IsActive,
    password_hash   = COALESCE(@PasswordHash, password_hash),
    profile_picture = COALESCE(@Picture, profile_picture),
    updated_at      = GETDATE()
WHERE user_id = @UserId AND role <> 'Admin'";

            string? hash = string.IsNullOrEmpty(newPassword) ? null : PasswordHasher.Hash(newPassword);

            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@FirstName", SqlDbType.VarChar, 100, u.FirstName),
                DatabaseHelper.Param("@MiddleName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(u.MiddleName)),
                DatabaseHelper.Param("@LastName", SqlDbType.VarChar, 100, u.LastName),
                DatabaseHelper.Param("@IsActive", SqlDbType.Bit, 0, u.IsActive),
                DatabaseHelper.Param("@PasswordHash", SqlDbType.VarChar, 255, hash),
                DatabaseHelper.Param("@Picture", SqlDbType.VarBinary, 0, newPicture),
                DatabaseHelper.Param("@UserId", SqlDbType.Int, 0, u.UserId));

            if (rows == 0)
                return false;

            List<string> changes = new List<string>();
            if (hash != null) changes.Add("password changed");
            if (newPicture != null) changes.Add("profile picture changed");

            ActivityLogQuery.Write(ActivityLogQuery.ModuleUserManagement, ActivityLogQuery.ActionUpdate,
                "Updated account '" + GetUsername(u.UserId) + "'" + (changes.Count > 0 ? " (" + string.Join(", ", changes) + ")" : ""));

            return true;
        }

        // ---------- ACTIVATE / DEACTIVATE (admin only, never the admin account) ----------

        public static bool SetActive(int userId, bool active)
        {
            RequireAdmin();

            User? target = GetUserById(userId);
            if (target == null)
                return false;

            if (target.Role == UserRoles.Admin)
                throw new InvalidOperationException("The administrator account cannot be deactivated.");

            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET is_active = @IsActive, updated_at = GETDATE() WHERE user_id = @UserId AND role <> 'Admin'",
                DatabaseHelper.Param("@IsActive", SqlDbType.Bit, 0, active),
                DatabaseHelper.Param("@UserId", SqlDbType.Int, 0, userId));

            ActivityLogQuery.Write(ActivityLogQuery.ModuleUserManagement,
                active ? ActivityLogQuery.ActionActivate : ActivityLogQuery.ActionDeactivate,
                (active ? "Activated" : "Deactivated") + " account '" + target.Username + "' - " + target.FullName);
            return true;
        }

        private static string GetUsername(int userId)
        {
            object? name = DatabaseHelper.ExecuteScalar(
                "SELECT username FROM Users WHERE user_id = @UserId",
                DatabaseHelper.Param("@UserId", SqlDbType.Int, 0, userId));
            return name?.ToString() ?? ("ID " + userId);
        }
    }
}
