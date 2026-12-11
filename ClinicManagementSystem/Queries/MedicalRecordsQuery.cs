using ClinicManagementSystem.Data;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    // All SQL for the Medical Records module lives here.
    public static class MedicalRecordsQuery
    {
        // Patient, doctor and appointment are joined WITHOUT filtering deleted_at,
        // so old records still show names even if the patient/doctor was archived.
        private const string ListSelect = @"
SELECT mr.record_id,
       mr.record_no,
       p.patient_no,
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS patient_name,
       d.doctor_no,
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS doctor_name,
       mr.record_date,
       CONVERT(VARCHAR(10), a.appointment_date, 120) + ' ' + " + AppointmentsQuery.TimeText + @" AS appointment_text,
       mr.diagnosis,
       mr.treatment,
       mr.prescriptions
FROM Medical_Records mr
INNER JOIN Patients p ON p.patient_id = mr.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = mr.doctor_id
LEFT  JOIN Appointments a ON a.appointment_id = mr.appointment_id
";

        private const string OrderBy = " ORDER BY mr.record_date DESC, mr.record_id DESC";

        // ---------- READ ----------

        public static DataTable GetAllMedicalRecords()
        {
            return DatabaseHelper.ExecuteQuery(ListSelect + " WHERE mr.deleted_at IS NULL" + OrderBy);
        }

        public static MedicalRecord? GetMedicalRecordById(int recordId)
        {
            string sql = @"
SELECT mr.*,
       p.patient_no, CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS patient_name,
       d.doctor_no,  CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS doctor_name,
       a.appointment_date AS appt_date, a.appointment_time AS appt_time
FROM Medical_Records mr
INNER JOIN Patients p ON p.patient_id = mr.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = mr.doctor_id
LEFT  JOIN Appointments a ON a.appointment_id = mr.appointment_id
WHERE mr.record_id = @RecordId AND mr.deleted_at IS NULL";

            DataTable table = DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@RecordId", SqlDbType.Int, 0, recordId));

            if (table.Rows.Count == 0)
                return null;

            DataRow r = table.Rows[0];
            return new MedicalRecord
            {
                RecordId = Convert.ToInt32(r["record_id"]),
                PatientId = Convert.ToInt32(r["patient_id"]),
                DoctorId = Convert.ToInt32(r["doctor_id"]),
                AppointmentId = r["appointment_id"] == DBNull.Value ? 0 : Convert.ToInt32(r["appointment_id"]),
                RecordDate = Convert.ToDateTime(r["record_date"]),
                Diagnosis = SqlText.ToText(r["diagnosis"]),
                Treatment = SqlText.ToText(r["treatment"]),
                Prescriptions = SqlText.ToText(r["prescriptions"]),
                PatientNo = SqlText.ToText(r["patient_no"]),
                PatientName = SqlText.ToText(r["patient_name"]),
                DoctorNo = SqlText.ToText(r["doctor_no"]),
                DoctorName = SqlText.ToText(r["doctor_name"]),
                AppointmentDate = r["appt_date"] == DBNull.Value ? null : Convert.ToDateTime(r["appt_date"]),
                AppointmentTime = r["appt_time"] == DBNull.Value ? null : (TimeSpan)r["appt_time"]
            };
        }

        // category = text shown in the Search-by combo box.
        public static DataTable SearchMedicalRecords(string category, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllMedicalRecords();

            // The column is chosen from a fixed list (never from user text),
            // and the keyword is always sent as a parameter.
            string condition;
            switch (category)
            {
                case "Patient ID No.":
                    condition = "p.patient_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Patient First Name":
                    condition = "p.first_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Patient Last Name":
                    condition = "p.last_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor ID No.":
                    condition = "d.doctor_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor First Name":
                    condition = "d.first_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor Last Name":
                    condition = "d.last_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Doctor Name":
                    condition = AppointmentsQuery.NameCondition("d");
                    break;
                default: // "Patient Name"
                    condition = AppointmentsQuery.NameCondition("p");
                    break;
            }

            string sql = ListSelect + " WHERE mr.deleted_at IS NULL AND " + condition + OrderBy;
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, SqlText.Like(keyword)));
        }

        // Appointments a NEW record can be attached to (for the "Select Appointment" pop-up):
        // not cancelled, not archived, and the patient and doctor are still active.
        public static DataTable GetAppointmentChoices()
        {
            string sql = @"
SELECT a.appointment_id,
       a.patient_id,
       p.patient_no,
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS patient_name,
       a.doctor_id,
       d.doctor_no,
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS doctor_name,
       a.appointment_date,
       a.appointment_time,
       " + AppointmentsQuery.TimeText + @" AS appointment_time_text,
       a.status
FROM Appointments a
INNER JOIN Patients p ON p.patient_id = a.patient_id AND p.deleted_at IS NULL
INNER JOIN Doctors  d ON d.doctor_id  = a.doctor_id  AND d.deleted_at IS NULL
WHERE a.deleted_at IS NULL AND a.status <> 'Cancelled'
ORDER BY a.appointment_date DESC, a.appointment_time DESC";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // ---------- CREATE ----------

        // The patient and doctor are taken from the chosen appointment, so they always match it.
        // Throws InvalidOperationException with a clear message if the appointment cannot be used.
        // Returns the new record_id.
        private static int InsertMedicalRecordCore(MedicalRecord m)
        {
            return DatabaseHelper.RunInTransaction<int>((conn, tran) =>
            {
                ApplyAppointment(m, conn, tran);

                string recordNo = GenerateNextRecordNo(conn, tran);

                string sql = @"
INSERT INTO Medical_Records
    (record_no, patient_id, doctor_id, appointment_id, record_date, diagnosis, treatment, prescriptions, created_at, updated_at)
VALUES
    (@RecordNo, @PatientId, @DoctorId, @AppointmentId, @RecordDate, @Diagnosis, @Treatment, @Prescriptions, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var parameters = GetRecordParameters(m).ToList();
                parameters.Add(DatabaseHelper.Param("@RecordNo", SqlDbType.VarChar, 50, recordNo));

                object? newId = DatabaseHelper.ExecuteScalar(sql, conn, tran, parameters.ToArray());

                m.RecordId = Convert.ToInt32(newId);
                return m.RecordId;
            }, IsolationLevel.Serializable);
        }

        // Next number in the form REC-000-001 (same style as PT-/DR- numbers).
        private static string GenerateNextRecordNo(SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
SELECT ISNULL(MAX(TRY_CAST(REPLACE(SUBSTRING(record_no, 5, 7), '-', '') AS INT)), 0)
FROM Medical_Records WITH (UPDLOCK, HOLDLOCK)
WHERE record_no LIKE 'REC-[0-9][0-9][0-9]-[0-9][0-9][0-9]'";

            object? max = DatabaseHelper.ExecuteScalar(sql, conn, tran);
            int next = Convert.ToInt32(max) + 1;
            return "REC-" + (next / 1000).ToString("D3") + "-" + (next % 1000).ToString("D3");
        }

        // ---------- UPDATE ----------

        // Returns false if the record no longer exists.
        // If the appointment was changed, patient and doctor follow the new appointment.
        private static bool UpdateMedicalRecordCore(MedicalRecord m)
        {
            return DatabaseHelper.RunInTransaction<bool>((conn, tran) =>
            {
                DataTable current = DatabaseHelper.ExecuteQuery(
                    "SELECT patient_id, doctor_id, appointment_id FROM Medical_Records WITH (UPDLOCK) WHERE record_id = @Id AND deleted_at IS NULL",
                    conn, tran, DatabaseHelper.Param("@Id", SqlDbType.Int, 0, m.RecordId));

                if (current.Rows.Count == 0)
                    return false;

                DataRow cur = current.Rows[0];
                bool appointmentChanged = cur["appointment_id"] == DBNull.Value
                                          || Convert.ToInt32(cur["appointment_id"]) != m.AppointmentId;

                if (appointmentChanged)
                {
                    ApplyAppointment(m, conn, tran);
                }
                else
                {
                    // Same appointment: keep the patient and doctor as they are (even if archived since).
                    m.PatientId = Convert.ToInt32(cur["patient_id"]);
                    m.DoctorId = Convert.ToInt32(cur["doctor_id"]);
                }

                List<SqlParameter> parameters = GetRecordParameters(m);
                parameters.Add(DatabaseHelper.Param("@RecordId", SqlDbType.Int, 0, m.RecordId));

                string sql = @"
UPDATE Medical_Records
SET patient_id = @PatientId, doctor_id = @DoctorId, appointment_id = @AppointmentId,
    record_date = @RecordDate, diagnosis = @Diagnosis, treatment = @Treatment,
    prescriptions = @Prescriptions, updated_at = GETDATE()
WHERE record_id = @RecordId AND deleted_at IS NULL";

                return DatabaseHelper.ExecuteNonQuery(sql, conn, tran, parameters.ToArray()) > 0;
            });
        }

        // ---------- DELETE (soft delete: the row stays in SQL Server) ----------

        private static bool DeleteMedicalRecordCore(int recordId)
        {
            string sql = @"
UPDATE Medical_Records
SET deleted_at = GETDATE(), updated_at = GETDATE()
WHERE record_id = @RecordId AND deleted_at IS NULL";

            return DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@RecordId", SqlDbType.Int, 0, recordId)) > 0;
        }

        // ---------- Private helpers ----------

        private static List<SqlParameter> GetRecordParameters(MedicalRecord m)
        {
            return new List<SqlParameter>
            {
                DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, m.PatientId),
                DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, m.DoctorId),
                DatabaseHelper.Param("@AppointmentId", SqlDbType.Int, 0, m.AppointmentId),
                DatabaseHelper.Param("@RecordDate", SqlDbType.DateTime, 0, m.RecordDate.Date),
                DatabaseHelper.Param("@Diagnosis", SqlDbType.VarChar, 0, SqlText.NullIfEmpty(m.Diagnosis)),
                DatabaseHelper.Param("@Treatment", SqlDbType.VarChar, 0, SqlText.NullIfEmpty(m.Treatment)),
                DatabaseHelper.Param("@Prescriptions", SqlDbType.VarChar, 0, SqlText.NullIfEmpty(m.Prescriptions))
            };
        }

        // Checks the chosen appointment and copies its patient and doctor into the record.
        // The appointment must exist, must not be cancelled, and its patient and doctor must be active.
        private static void ApplyAppointment(MedicalRecord m, SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
SELECT a.patient_id, a.doctor_id, a.status,
       (SELECT COUNT(*) FROM Patients p WHERE p.patient_id = a.patient_id AND p.deleted_at IS NULL) AS patient_active,
       (SELECT COUNT(*) FROM Doctors  d WHERE d.doctor_id  = a.doctor_id  AND d.deleted_at IS NULL) AS doctor_active
FROM Appointments a
WHERE a.appointment_id = @Id AND a.deleted_at IS NULL";

            DataTable table = DatabaseHelper.ExecuteQuery(sql, conn, tran,
                DatabaseHelper.Param("@Id", SqlDbType.Int, 0, m.AppointmentId));

            if (table.Rows.Count == 0)
                throw new InvalidOperationException("The selected appointment no longer exists.");

            DataRow a = table.Rows[0];

            if (SqlText.ToText(a["status"]) == "Cancelled")
                throw new InvalidOperationException("A cancelled appointment cannot have a medical record.");

            if (Convert.ToInt32(a["patient_active"]) == 0)
                throw new InvalidOperationException("The patient of this appointment no longer exists.");

            if (Convert.ToInt32(a["doctor_active"]) == 0)
                throw new InvalidOperationException("The doctor of this appointment no longer exists.");

            m.PatientId = Convert.ToInt32(a["patient_id"]);
            m.DoctorId = Convert.ToInt32(a["doctor_id"]);
        }

        // ---------- Public methods (these also write the activity log) ----------

        public static int InsertMedicalRecord(MedicalRecord m)
        {
            int id = InsertMedicalRecordCore(m);
            ActivityLogQuery.Write(ActivityLogQuery.ModuleMedicalRecords, ActivityLogQuery.ActionAdd,
                "Added medical record #" + id);
            return id;
        }

        public static bool UpdateMedicalRecord(MedicalRecord m)
        {
            bool updated = UpdateMedicalRecordCore(m);
            if (updated)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleMedicalRecords, ActivityLogQuery.ActionUpdate,
                    "Updated medical record #" + m.RecordId);
            return updated;
        }

        public static bool DeleteMedicalRecord(int recordId)
        {
            bool deleted = DeleteMedicalRecordCore(recordId);
            if (deleted)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleMedicalRecords, ActivityLogQuery.ActionDelete,
                    "Deleted medical record #" + recordId);
            return deleted;
        }
    }
}
