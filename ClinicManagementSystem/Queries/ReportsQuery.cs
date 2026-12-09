using ClinicManagementSystem.Data;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    // All SQL for the Reports module lives here.
    // The column names are the headers shown in the report grid.
    // Reports leave out archived (soft-deleted) records, except that appointments and
    // medical records still show the names of patients/doctors who were archived later.
    public static class ReportsQuery
    {
        // List of Patients
        public static DataTable GetPatientList()
        {
            string sql = @"
SELECT p.patient_no AS [Patient ID No.],
       p.last_name  AS [Last Name],
       p.first_name AS [First Name],
       p.middle_name AS [Middle Name],
       p.gender AS [Gender],
       p.date_of_birth AS [Date of Birth],
       p.mobile_number AS [Mobile No.],
       p.landline_number AS [Landline No.],
       p.email AS [Email],
       CONCAT_WS(', ', p.house_no_street, p.municipality, p.city_province, p.zip_code) AS [Address],
       g.full_name AS [Guardian]
FROM Patients p
LEFT JOIN Guardians g ON g.guardian_id = p.guardian_id
WHERE p.deleted_at IS NULL
ORDER BY p.last_name, p.first_name";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // List of Doctors
        public static DataTable GetDoctorList()
        {
            string sql = @"
SELECT d.doctor_no AS [Doctor ID No.],
       d.last_name  AS [Last Name],
       d.first_name AS [First Name],
       d.middle_name AS [Middle Name],
       d.gender AS [Gender],
       d.date_of_birth AS [Date of Birth],
       d.license_number AS [License No.],
       d.specialization AS [Specialization],
       d.mobile_number AS [Mobile No.],
       d.landline_number AS [Landline No.],
       d.email AS [Email],
       CONCAT_WS(', ', d.house_no_street, d.municipality, d.city_province, d.zip_code) AS [Address]
FROM Doctors d
WHERE d.deleted_at IS NULL
ORDER BY d.last_name, d.first_name";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // List of Patients per Doctor's Name:
        // each patient who has a non-cancelled appointment with the doctor in the date range.
        public static DataTable GetPatientsPerDoctor(DateTime from, DateTime to)
        {
            string sql = @"
SELECT CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS [Doctor Name],
       d.specialization AS [Specialization],
       p.patient_no AS [Patient ID No.],
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS [Patient Name],
       COUNT(*) AS [Appointments],
       MAX(a.appointment_date) AS [Last Appointment]
FROM Appointments a
INNER JOIN Doctors  d ON d.doctor_id  = a.doctor_id  AND d.deleted_at IS NULL
INNER JOIN Patients p ON p.patient_id = a.patient_id AND p.deleted_at IS NULL
WHERE a.deleted_at IS NULL AND a.status <> 'Cancelled'
  AND a.appointment_date BETWEEN @From AND @To
GROUP BY d.doctor_id, d.first_name, d.middle_name, d.last_name, d.specialization,
         p.patient_id, p.patient_no, p.first_name, p.middle_name, p.last_name
ORDER BY d.last_name, d.first_name, p.last_name, p.first_name";

            return DatabaseHelper.ExecuteQuery(sql, DateParams(from, to));
        }

        // List of Doctors per Specialization
        public static DataTable GetDoctorsPerSpecialization()
        {
            string sql = @"
SELECT ISNULL(NULLIF(LTRIM(RTRIM(d.specialization)), ''), 'Unspecified') AS [Specialization],
       COUNT(*) OVER (PARTITION BY ISNULL(NULLIF(LTRIM(RTRIM(d.specialization)), ''), 'Unspecified')) AS [Doctors in Specialization],
       d.doctor_no AS [Doctor ID No.],
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS [Doctor Name],
       d.license_number AS [License No.],
       d.mobile_number AS [Mobile No.],
       d.email AS [Email]
FROM Doctors d
WHERE d.deleted_at IS NULL
ORDER BY [Specialization], d.last_name, d.first_name";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        // Appointments in the date range (all statuses, so cancelled ones are visible).
        public static DataTable GetAppointmentsReport(DateTime from, DateTime to)
        {
            string sql = @"
SELECT a.appointment_date AS [Date],
       " + AppointmentsQuery.TimeText + @" AS [Time],
       p.patient_no AS [Patient ID No.],
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS [Patient Name],
       d.doctor_no AS [Doctor ID No.],
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS [Doctor Name],
       d.specialization AS [Specialization],
       a.status AS [Status],
       a.notes AS [Notes]
FROM Appointments a
INNER JOIN Patients p ON p.patient_id = a.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = a.doctor_id
WHERE a.deleted_at IS NULL
  AND a.appointment_date BETWEEN @From AND @To
ORDER BY a.appointment_date, a.appointment_time";

            return DatabaseHelper.ExecuteQuery(sql, DateParams(from, to));
        }

        // Medical records with a date of treatment in the date range.
        public static DataTable GetMedicalRecordsReport(DateTime from, DateTime to)
        {
            string sql = @"
SELECT mr.record_date AS [Date of Treatment],
       p.patient_no AS [Patient ID No.],
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS [Patient Name],
       d.doctor_no AS [Doctor ID No.],
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS [Doctor Name],
       mr.diagnosis AS [Diagnosis],
       mr.treatment AS [Treatment],
       mr.prescriptions AS [Prescriptions]
FROM Medical_Records mr
INNER JOIN Patients p ON p.patient_id = mr.patient_id
INNER JOIN Doctors  d ON d.doctor_id  = mr.doctor_id
WHERE mr.deleted_at IS NULL
  AND CAST(mr.record_date AS DATE) BETWEEN @From AND @To
ORDER BY mr.record_date, mr.record_id";

            return DatabaseHelper.ExecuteQuery(sql, DateParams(from, to));
        }

        private static Microsoft.Data.SqlClient.SqlParameter[] DateParams(DateTime from, DateTime to)
        {
            return new[]
            {
                DatabaseHelper.Param("@From", SqlDbType.Date, 0, from.Date),
                DatabaseHelper.Param("@To", SqlDbType.Date, 0, to.Date)
            };
        }
    }
}
