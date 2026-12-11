using ClinicManagementSystem.Data;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Globalization;

namespace ClinicManagementSystem.Queries
{
    // conflict checker--
    public class ScheduleConflictException : Exception
    {
        public ScheduleConflictException(string message) : base(message) { }
    }

    // sql command
    public static class AppointmentsQuery
    {
        // 9:30 AM style text from the TIME column (sorting is still done on the real time).
        internal const string TimeText = "LTRIM(RIGHT(CONVERT(VARCHAR(20), CAST(a.appointment_time AS DATETIME), 100), 7))";

        private const string ListSelect = @"
SELECT a.appointment_id,
       a.appointment_no,
       p.patient_no,
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS patient_name,
       d.doctor_no,
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS doctor_name,
       d.specialization,
       a.appointment_date,
       " + TimeText + @" AS appointment_time,
       a.status,
       a.notes
FROM Appointments a
INNER JOIN Patients p ON p.patient_id = a.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = a.doctor_id
";

        private const string OrderBy = " ORDER BY a.appointment_date, a.appointment_time";

        private static readonly string[] AllowedStatuses = { "Scheduled", "Completed", "Cancelled" };

        // READ
        public static DataTable GetAllAppointments()
        {
            return DatabaseHelper.ExecuteQuery(ListSelect + " WHERE a.deleted_at IS NULL" + OrderBy);
        }

        public static Appointment? GetAppointmentById(int appointmentId)
        {
            string sql = @"
SELECT a.*,
       p.patient_no, CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS patient_name,
       d.doctor_no,  CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS doctor_name
FROM Appointments a
INNER JOIN Patients p ON p.patient_id = a.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = a.doctor_id
WHERE a.appointment_id = @AppointmentId AND a.deleted_at IS NULL";

            DataTable table = DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@AppointmentId", SqlDbType.Int, 0, appointmentId));

            if (table.Rows.Count == 0)
                return null;

            DataRow r = table.Rows[0];
            return new Appointment
            {
                AppointmentId = Convert.ToInt32(r["appointment_id"]),
                PatientId = Convert.ToInt32(r["patient_id"]),
                DoctorId = Convert.ToInt32(r["doctor_id"]),
                AppointmentDate = Convert.ToDateTime(r["appointment_date"]),
                AppointmentTime = (TimeSpan)r["appointment_time"],
                Status = SqlText.ToText(r["status"]) ?? "Scheduled",
                Notes = SqlText.ToText(r["notes"]),
                PatientNo = SqlText.ToText(r["patient_no"]),
                PatientName = SqlText.ToText(r["patient_name"]),
                DoctorNo = SqlText.ToText(r["doctor_no"]),
                DoctorName = SqlText.ToText(r["doctor_name"])
            };
        }

        public static DataTable SearchAppointments(string category, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllAppointments();

            string condition;
            switch (category)
            {
                case "Patient ID No.":
                    condition = "p.patient_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor ID No.":
                    condition = "d.doctor_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor Name":
                    condition = NameCondition("d");
                    break;
                case "Date":
                    condition = "CONVERT(VARCHAR(10), a.appointment_date, 120) LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Time":
                    condition = TimeText + " LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Status":
                    condition = "a.status LIKE @Keyword ESCAPE '\\'";
                    break;
                default: // "Patient Name"
                    condition = NameCondition("p");
                    break;
            }

            string sql = ListSelect + " WHERE a.deleted_at IS NULL AND " + condition + OrderBy;
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, SqlText.Like(keyword)));
        }

        // conflict check--
        public static string? CheckScheduleConflict(int patientId, int doctorId, DateTime date, TimeSpan time, int excludeAppointmentId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                return FindConflict(patientId, doctorId, date, time, excludeAppointmentId, conn, null);
            }
        }

        // Insert--
        private static int InsertAppointmentCore(Appointment a)
        {
            string status = CleanStatus(a.Status);

            return DatabaseHelper.RunInTransaction<int>((conn, tran) =>
            {
                EnsurePatientActive(a.PatientId, conn, tran);
                EnsureDoctorActive(a.DoctorId, conn, tran);

                if (status != "Cancelled")
                    ThrowIfConflict(a.PatientId, a.DoctorId, a.AppointmentDate, a.AppointmentTime, 0, conn, tran);

                string appointmentNo = GenerateNextAppointmentNo(conn, tran);

                string sql = @"
INSERT INTO Appointments
    (appointment_no, patient_id, doctor_id, appointment_date, appointment_time, status, notes, created_at, updated_at)
VALUES
    (@AppointmentNo, @PatientId, @DoctorId, @Date, @Time, @Status, @Notes, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object? newId = DatabaseHelper.ExecuteScalar(sql, conn, tran,
                    DatabaseHelper.Param("@AppointmentNo", SqlDbType.VarChar, 50, appointmentNo),
                    DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, a.PatientId),
                    DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, a.DoctorId),
                    DatabaseHelper.Param("@Date", SqlDbType.Date, 0, a.AppointmentDate.Date),
                    DatabaseHelper.Param("@Time", SqlDbType.Time, 0, a.AppointmentTime),
                    DatabaseHelper.Param("@Status", SqlDbType.VarChar, 50, status),
                    DatabaseHelper.Param("@Notes", SqlDbType.VarChar, 0, SqlText.NullIfEmpty(a.Notes)));

                a.AppointmentId = Convert.ToInt32(newId);
                return a.AppointmentId;
            }, IsolationLevel.Serializable);
        }

        // Next number in the form APT-000-001 (same style as PT-/DR- numbers).
        private static string GenerateNextAppointmentNo(SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
SELECT ISNULL(MAX(TRY_CAST(REPLACE(SUBSTRING(appointment_no, 5, 7), '-', '') AS INT)), 0)
FROM Appointments WITH (UPDLOCK, HOLDLOCK)
WHERE appointment_no LIKE 'APT-[0-9][0-9][0-9]-[0-9][0-9][0-9]'";

            object? max = DatabaseHelper.ExecuteScalar(sql, conn, tran);
            int next = Convert.ToInt32(max) + 1;
            return "APT-" + (next / 1000).ToString("D3") + "-" + (next % 1000).ToString("D3");
        }

        // Update--
        private static bool UpdateAppointmentCore(Appointment a)
        {
            string status = CleanStatus(a.Status);

            return DatabaseHelper.RunInTransaction<bool>((conn, tran) =>
            {
                DataTable current = DatabaseHelper.ExecuteQuery(
                    "SELECT patient_id, doctor_id FROM Appointments WITH (UPDLOCK, HOLDLOCK) WHERE appointment_id = @Id AND deleted_at IS NULL",
                    conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, a.AppointmentId));

                if (current.Rows.Count == 0)
                    return false;

                bool patientChanged = Convert.ToInt32(current.Rows[0]["patient_id"]) != a.PatientId;
                bool doctorChanged = Convert.ToInt32(current.Rows[0]["doctor_id"]) != a.DoctorId;

                if (patientChanged) EnsurePatientActive(a.PatientId, conn, tran);
                if (doctorChanged) EnsureDoctorActive(a.DoctorId, conn, tran);

                if (patientChanged || doctorChanged)
                {
                    object? records = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Medical_Records WHERE appointment_id = @Id AND deleted_at IS NULL",
                        conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, a.AppointmentId));

                    if (Convert.ToInt32(records) > 0)
                        throw new InvalidOperationException("This appointment already has a medical record, so its patient and doctor cannot be changed.");
                }

                if (status != "Cancelled")
                    ThrowIfConflict(a.PatientId, a.DoctorId, a.AppointmentDate, a.AppointmentTime, a.AppointmentId, conn, tran);

                string sql = @"
UPDATE Appointments
SET patient_id = @PatientId, doctor_id = @DoctorId,
    appointment_date = @Date, appointment_time = @Time,
    status = @Status, notes = @Notes, updated_at = GETDATE()
WHERE appointment_id = @Id AND deleted_at IS NULL";

                int rows = DatabaseHelper.ExecuteNonQuery(sql, conn, tran,
                    DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, a.PatientId),
                    DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, a.DoctorId),
                    DatabaseHelper.Param("@Date", SqlDbType.Date, 0, a.AppointmentDate.Date),
                    DatabaseHelper.Param("@Time", SqlDbType.Time, 0, a.AppointmentTime),
                    DatabaseHelper.Param("@Status", SqlDbType.VarChar, 50, status),
                    DatabaseHelper.Param("@Notes", SqlDbType.VarChar, 0, SqlText.NullIfEmpty(a.Notes)),
                    DatabaseHelper.Param("@Id", SqlDbType.Int, 0, a.AppointmentId));

                return rows > 0;
            }, IsolationLevel.Serializable);
        }

        private static bool RescheduleAppointmentCore(int appointmentId, DateTime newDate, TimeSpan newTime)
        {
            return DatabaseHelper.RunInTransaction<bool>((conn, tran) =>
            {
                DataTable current = DatabaseHelper.ExecuteQuery(
                    "SELECT patient_id, doctor_id, status FROM Appointments WITH (UPDLOCK, HOLDLOCK) WHERE appointment_id = @Id AND deleted_at IS NULL",
                    conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, appointmentId));

                if (current.Rows.Count == 0)
                    return false;

                if (SqlText.ToText(current.Rows[0]["status"]) == "Completed")
                    throw new InvalidOperationException("Completed appointments cannot be rescheduled.");

                int patientId = Convert.ToInt32(current.Rows[0]["patient_id"]);
                int doctorId = Convert.ToInt32(current.Rows[0]["doctor_id"]);

                ThrowIfConflict(patientId, doctorId, newDate, newTime, appointmentId, conn, tran);

                string sql = @"
UPDATE Appointments
SET appointment_date = @Date, appointment_time = @Time,
    status = 'Scheduled', updated_at = GETDATE()
WHERE appointment_id = @Id AND deleted_at IS NULL";

                int rows = DatabaseHelper.ExecuteNonQuery(sql, conn, tran,
                    DatabaseHelper.Param("@Date", SqlDbType.Date, 0, newDate.Date),
                    DatabaseHelper.Param("@Time", SqlDbType.Time, 0, newTime),
                    DatabaseHelper.Param("@Id", SqlDbType.Int, 0, appointmentId));

                return rows > 0;
            }, IsolationLevel.Serializable);
        }

        private static bool CancelAppointmentCore(int appointmentId)
        {
            string sql = @"
UPDATE Appointments
SET status = 'Cancelled', updated_at = GETDATE()
WHERE appointment_id = @AppointmentId AND deleted_at IS NULL AND status = 'Scheduled'";

            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@AppointmentId", SqlDbType.Int, 0, appointmentId)) > 0;
        }

        // Soft-delete--
        private static bool DeleteAppointmentCore(int appointmentId)
        {
            string sql = @"
UPDATE Appointments
SET deleted_at = GETDATE(), updated_at = GETDATE()
WHERE appointment_id = @AppointmentId AND deleted_at IS NULL";

            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@AppointmentId", SqlDbType.Int, 0, appointmentId)) > 0;
        }

        // helpers--
        internal static string NameCondition(string alias)
        {
            return $@"(CONCAT_WS(' ', {alias}.first_name, {alias}.middle_name, {alias}.last_name) LIKE @Keyword ESCAPE '\'
                    OR CONCAT_WS(' ', {alias}.first_name, {alias}.last_name) LIKE @Keyword ESCAPE '\'
                    OR CONCAT_WS(' ', {alias}.last_name, {alias}.first_name) LIKE @Keyword ESCAPE '\'
                    OR CONCAT({alias}.last_name, ', ', {alias}.first_name) LIKE @Keyword ESCAPE '\')";
        }

        private static string CleanStatus(string? status)
        {
            string cleaned = string.IsNullOrWhiteSpace(status) ? "Scheduled" : status.Trim();
            if (!AllowedStatuses.Contains(cleaned))
                throw new InvalidOperationException("Status must be Scheduled, Completed or Cancelled.");
            return cleaned;
        }

        private static void EnsurePatientActive(int patientId, SqlConnection conn, SqlTransaction tran)
        {
            object? count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Patients WHERE patient_id = @Id AND deleted_at IS NULL",
                conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, patientId));

            if (Convert.ToInt32(count) == 0)
                throw new InvalidOperationException("The selected patient no longer exists.");
        }

        private static void EnsureDoctorActive(int doctorId, SqlConnection conn, SqlTransaction tran)
        {
            object? count = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Doctors WHERE doctor_id = @Id AND deleted_at IS NULL",
                conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, doctorId));

            if (Convert.ToInt32(count) == 0)
                throw new InvalidOperationException("The selected doctor no longer exists.");
        }

        private static void ThrowIfConflict(int patientId, int doctorId, DateTime date, TimeSpan time,
                                            int excludeAppointmentId, SqlConnection conn, SqlTransaction tran)
        {
            string? message = FindConflict(patientId, doctorId, date, time, excludeAppointmentId, conn, tran);
            if (message != null)
                throw new ScheduleConflictException(message);
        }

        //holdlock --
        private static string? FindConflict(int patientId, int doctorId, DateTime date, TimeSpan time,
                                            int excludeAppointmentId, SqlConnection conn, SqlTransaction? tran)
        {
            string whenText = date.ToString("MMM d, yyyy", CultureInfo.InvariantCulture)
                            + " at " + DateTime.Today.Add(time).ToString("h:mm tt", CultureInfo.InvariantCulture);

            List<string> problems = new List<string>();

            if (CountAtSlot("doctor_id", doctorId, date, time, excludeAppointmentId, conn, tran) > 0)
                problems.Add("The doctor already has an appointment on " + whenText + ".");

            if (CountAtSlot("patient_id", patientId, date, time, excludeAppointmentId, conn, tran) > 0)
                problems.Add("The patient already has an appointment on " + whenText + ".");

            return problems.Count == 0 ? null : string.Join(" ", problems);
        }

        private static int CountAtSlot(string idColumn, int id, DateTime date, TimeSpan time,
                                       int excludeAppointmentId, SqlConnection conn, SqlTransaction? tran)
        {
            string sql = @"
SELECT COUNT(*) FROM Appointments WITH (UPDLOCK, HOLDLOCK)
WHERE " + idColumn + @" = @Id
  AND appointment_date = @Date AND appointment_time = @Time
  AND status <> 'Cancelled' AND deleted_at IS NULL
  AND appointment_id <> @ExcludeId";

            object? count = DatabaseHelper.ExecuteScalar(sql, conn, tran,
                DatabaseHelper.Param("@Id", SqlDbType.Int, 0, id),
                DatabaseHelper.Param("@Date", SqlDbType.Date, 0, date.Date),
                DatabaseHelper.Param("@Time", SqlDbType.Time, 0, time),
                DatabaseHelper.Param("@ExcludeId", SqlDbType.Int, 0, excludeAppointmentId));

            return Convert.ToInt32(count);
        }

        // ---------- Public methods (these also write the activity log) ----------

        public static int InsertAppointment(Appointment a)
        {
            int id = InsertAppointmentCore(a);
            ActivityLogQuery.Write(ActivityLogQuery.ModuleAppointments, ActivityLogQuery.ActionAdd,
                "Scheduled appointment #" + id + " on " + DescribeSlot(a.AppointmentDate, a.AppointmentTime));
            return id;
        }

        public static bool UpdateAppointment(Appointment a)
        {
            bool updated = UpdateAppointmentCore(a);
            if (updated)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleAppointments, ActivityLogQuery.ActionUpdate,
                    "Updated appointment #" + a.AppointmentId + " (" + a.Status + ", " + DescribeSlot(a.AppointmentDate, a.AppointmentTime) + ")");
            return updated;
        }

        public static bool RescheduleAppointment(int appointmentId, DateTime newDate, TimeSpan newTime)
        {
            bool done = RescheduleAppointmentCore(appointmentId, newDate, newTime);
            if (done)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleAppointments, ActivityLogQuery.ActionReschedule,
                    "Rescheduled appointment #" + appointmentId + " to " + DescribeSlot(newDate, newTime));
            return done;
        }

        public static bool CancelAppointment(int appointmentId)
        {
            bool done = CancelAppointmentCore(appointmentId);
            if (done)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleAppointments, ActivityLogQuery.ActionCancel,
                    "Cancelled appointment #" + appointmentId);
            return done;
        }

        public static bool DeleteAppointment(int appointmentId)
        {
            bool done = DeleteAppointmentCore(appointmentId);
            if (done)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleAppointments, ActivityLogQuery.ActionDelete,
                    "Deleted appointment #" + appointmentId);
            return done;
        }

        // "2026-12-04 at 9:30 AM"
        private static string DescribeSlot(DateTime date, TimeSpan time)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                 + " at " + DateTime.Today.Add(time).ToString("h:mm tt", CultureInfo.InvariantCulture);
        }
    }
}
