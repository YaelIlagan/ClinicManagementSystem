using ClinicManagementSystem.Data;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    // All SQL for the Dashboard lives here.
    // Every number and list leaves out archived (soft-deleted) records.
    // The full patient and doctor lists are in PatientsQuery.GetAllPatients() and DoctorsQuery.GetAllDoctors().
    public static class DashboardQuery
    {
        // ---------- Totals (the four boxes) ----------

        public static int GetTotalPatients()
        {
            return Count("SELECT COUNT(*) FROM Patients WHERE deleted_at IS NULL");
        }

        public static int GetTotalDoctors()
        {
            return Count("SELECT COUNT(*) FROM Doctors WHERE deleted_at IS NULL");
        }

        // All active appointments (any date, any status).
        public static int GetTotalAppointments()
        {
            return Count("SELECT COUNT(*) FROM Appointments WHERE deleted_at IS NULL");
        }

        // Appointments today, not counting cancelled ones.
        public static int GetTodayAppointmentCount()
        {
            return Count(@"
SELECT COUNT(*) FROM Appointments
WHERE deleted_at IS NULL AND status <> 'Cancelled'
  AND appointment_date = CAST(GETDATE() AS DATE)");
        }

        public static int GetTotalMedicalRecords()
        {
            return Count("SELECT COUNT(*) FROM Medical_Records WHERE deleted_at IS NULL");
        }

        // ---------- Recent activities ----------

        // The latest actions on patients, doctors, appointments and medical records,
        // newest first. They are worked out from the created_at, updated_at and deleted_at
        // dates the tables already have, so no extra table is needed.
        // Each record shows its latest edit only (not every single edit).
        // minutes_ago = how long ago it happened (by the database clock).
        public static DataTable GetRecentActivities(int count)
        {
            string sql = @"
SELECT TOP (@Count) activity, subject, DATEDIFF(MINUTE, event_time, GETDATE()) AS minutes_ago
FROM (
    -- Patients
    SELECT 'Patient record added' AS activity, CONCAT_WS(' ', first_name, last_name) AS subject, created_at AS event_time
    FROM Patients WHERE created_at IS NOT NULL
    UNION ALL
    SELECT 'Patient information edited', CONCAT_WS(' ', first_name, last_name), updated_at
    FROM Patients WHERE deleted_at IS NULL AND updated_at > DATEADD(SECOND, 2, created_at)
    UNION ALL
    SELECT 'Patient record deleted', CONCAT_WS(' ', first_name, last_name), deleted_at
    FROM Patients WHERE deleted_at IS NOT NULL

    -- Doctors
    UNION ALL
    SELECT 'Doctor record added', CONCAT_WS(' ', first_name, last_name), created_at
    FROM Doctors WHERE created_at IS NOT NULL
    UNION ALL
    SELECT 'Doctor information edited', CONCAT_WS(' ', first_name, last_name), updated_at
    FROM Doctors WHERE deleted_at IS NULL AND updated_at > DATEADD(SECOND, 2, created_at)
    UNION ALL
    SELECT 'Doctor record deleted', CONCAT_WS(' ', first_name, last_name), deleted_at
    FROM Doctors WHERE deleted_at IS NOT NULL

    -- Appointments (named after the patient)
    UNION ALL
    SELECT 'Appointment scheduled', CONCAT_WS(' ', p.first_name, p.last_name), a.created_at
    FROM Appointments a INNER JOIN Patients p ON p.patient_id = a.patient_id
    WHERE a.created_at IS NOT NULL
    UNION ALL
    SELECT CASE WHEN a.status = 'Cancelled' THEN 'Appointment cancelled' ELSE 'Appointment updated' END,
           CONCAT_WS(' ', p.first_name, p.last_name), a.updated_at
    FROM Appointments a INNER JOIN Patients p ON p.patient_id = a.patient_id
    WHERE a.deleted_at IS NULL AND a.updated_at > DATEADD(SECOND, 2, a.created_at)
    UNION ALL
    SELECT 'Appointment deleted', CONCAT_WS(' ', p.first_name, p.last_name), a.deleted_at
    FROM Appointments a INNER JOIN Patients p ON p.patient_id = a.patient_id
    WHERE a.deleted_at IS NOT NULL

    -- Medical records (named after the patient)
    UNION ALL
    SELECT 'Medical record added', CONCAT_WS(' ', p.first_name, p.last_name), m.created_at
    FROM Medical_Records m INNER JOIN Patients p ON p.patient_id = m.patient_id
    WHERE m.created_at IS NOT NULL
    UNION ALL
    SELECT 'Medical record updated', CONCAT_WS(' ', p.first_name, p.last_name), m.updated_at
    FROM Medical_Records m INNER JOIN Patients p ON p.patient_id = m.patient_id
    WHERE m.deleted_at IS NULL AND m.updated_at > DATEADD(SECOND, 2, m.created_at)
    UNION ALL
    SELECT 'Medical record deleted', CONCAT_WS(' ', p.first_name, p.last_name), m.deleted_at
    FROM Medical_Records m INNER JOIN Patients p ON p.patient_id = m.patient_id
    WHERE m.deleted_at IS NOT NULL
) AS events
ORDER BY event_time DESC";

            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Count", SqlDbType.Int, 0, count));
        }

        // ---------- Chart data ----------

        // Bar graph: how many different patients each active doctor has
        // (patients with a non-cancelled appointment with that doctor). Every active doctor is listed, most patients first.
        public static DataTable GetPatientsPerDoctor()
        {
            string sql = @"
SELECT d.doctor_id,
       CONCAT_WS(' ', d.first_name, d.last_name) AS doctor_name,
       COUNT(DISTINCT a.patient_id) AS total
FROM Doctors d
LEFT JOIN Appointments a
       ON a.doctor_id = d.doctor_id
      AND a.deleted_at IS NULL
      AND a.status <> 'Cancelled'
      AND EXISTS (SELECT 1 FROM Patients p WHERE p.patient_id = a.patient_id AND p.deleted_at IS NULL)
WHERE d.deleted_at IS NULL
GROUP BY d.doctor_id, d.first_name, d.last_name
ORDER BY total DESC, d.last_name, d.first_name";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // Pie chart: how many active doctors in each specialization.
        public static DataTable GetDoctorsPerSpecialization()
        {
            string sql = @"
SELECT ISNULL(NULLIF(LTRIM(RTRIM(specialization)), ''), 'Unspecified') AS specialization,
       COUNT(*) AS total
FROM Doctors
WHERE deleted_at IS NULL
GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(specialization)), ''), 'Unspecified')
ORDER BY total DESC, specialization";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // ---------- Private helper ----------

        private static int Count(string sql)
        {
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
        }
    }
}
