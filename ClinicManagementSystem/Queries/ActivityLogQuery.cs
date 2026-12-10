using ClinicManagementSystem.Data;
using ClinicManagementSystem.Helpers;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    // Writes and reads the Activity_Logs table.
    public static class ActivityLogQuery
    {
        // Module names
        public const string ModulePatients = "Patients";
        public const string ModuleDoctors = "Doctors";
        public const string ModuleAppointments = "Appointments";
        public const string ModuleMedicalRecords = "Medical Records";
        public const string ModuleUserManagement = "User Management";
        public const string ModuleAuthentication = "Authentication";

        // Action names
        public const string ActionAdd = "Add";
        public const string ActionUpdate = "Update";
        public const string ActionDelete = "Delete";
        public const string ActionCancel = "Cancel";
        public const string ActionReschedule = "Reschedule";
        public const string ActionLogin = "Login";
        public const string ActionLogout = "Logout";
        public const string ActionActivate = "Activate";
        public const string ActionDeactivate = "Deactivate";

        // The choices shown in the filter combo boxes
        public static readonly string[] Modules =
        {
            ModulePatients, ModuleDoctors, ModuleAppointments, ModuleMedicalRecords,
            ModuleUserManagement, ModuleAuthentication
        };

        public static readonly string[] Actions =
        {
            ActionAdd, ActionUpdate, ActionDelete, ActionCancel, ActionReschedule, ActionLogin, ActionLogout,
            ActionActivate, ActionDeactivate
        };

        // Saves one log line for the current user.
        // A problem with the log never stops the user's real action: it is only reported to the Output window.
        public static void Write(string module, string action, string description)
        {
            try
            {
                if (description.Length > 500)
                    description = description.Substring(0, 500);

                string sql = @"
INSERT INTO Activity_Logs (user_id, username, module, action, description, created_at)
VALUES (@UserId, @Username, @Module, @Action, @Description, GETDATE())";

                DatabaseHelper.ExecuteNonQuery(sql,
                    DatabaseHelper.Param("@UserId", SqlDbType.Int, 0, CurrentUser.UserId),
                    DatabaseHelper.Param("@Username", SqlDbType.VarChar, 100, CurrentUser.Username),
                    DatabaseHelper.Param("@Module", SqlDbType.VarChar, 50, module),
                    DatabaseHelper.Param("@Action", SqlDbType.VarChar, 50, action),
                    DatabaseHelper.Param("@Description", SqlDbType.VarChar, 500, description));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Activity log failed: " + ex.Message);
            }
        }

        // Newest first, at most 1000 rows. A null username/module/action means "all".
        public static DataTable GetLogs(DateTime from, DateTime to, string? username, string? module, string? action, string keyword)
        {
            string sql = @"
SELECT TOP (1000) log_id, created_at, username, module, action, description
FROM Activity_Logs
WHERE CAST(created_at AS DATE) BETWEEN @From AND @To
  AND (@Username IS NULL OR username = @Username)
  AND (@Module   IS NULL OR module   = @Module)
  AND (@Action   IS NULL OR action   = @Action)
  AND (@Keyword  IS NULL OR username    LIKE @Keyword ESCAPE '\'
                         OR module      LIKE @Keyword ESCAPE '\'
                         OR action      LIKE @Keyword ESCAPE '\'
                         OR description LIKE @Keyword ESCAPE '\')
ORDER BY created_at DESC, log_id DESC";

            string? pattern = string.IsNullOrWhiteSpace(keyword) ? null : SqlText.Like(keyword);

            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@From", SqlDbType.Date, 0, from.Date),
                DatabaseHelper.Param("@To", SqlDbType.Date, 0, to.Date),
                DatabaseHelper.Param("@Username", SqlDbType.VarChar, 100, username),
                DatabaseHelper.Param("@Module", SqlDbType.VarChar, 50, module),
                DatabaseHelper.Param("@Action", SqlDbType.VarChar, 50, action),
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, pattern));
        }

        // Every username that appears in the log (for the Username filter).
        public static List<string> GetUsernames()
        {
            List<string> names = new List<string>();
            DataTable table = DatabaseHelper.ExecuteQuery("SELECT DISTINCT username FROM Activity_Logs ORDER BY username");
            foreach (DataRow row in table.Rows)
                names.Add(row["username"].ToString() ?? "");
            return names;
        }
    }
}
