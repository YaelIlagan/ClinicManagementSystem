using ClinicManagementSystem.Data;
using ClinicManagementSystem.Models;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    // Finds an ACTIVE patient or doctor by ID No. (used by Appointments and Medical Records).
    public static class LookupQuery
    {
        public static PersonInfo? GetActivePatientByNo(string patientNo)
        {
            string sql = @"
SELECT patient_id AS id, patient_no AS no,
       CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name
FROM Patients
WHERE patient_no = @No AND deleted_at IS NULL";

            return ReadPerson(DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@No", SqlDbType.VarChar, 50, patientNo.Trim())));
        }

        public static PersonInfo? GetActiveDoctorByNo(string doctorNo)
        {
            string sql = @"
SELECT doctor_id AS id, doctor_no AS no,
       CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name
FROM Doctors
WHERE doctor_no = @No AND deleted_at IS NULL";

            return ReadPerson(DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@No", SqlDbType.VarChar, 50, doctorNo.Trim())));
        }

        private static PersonInfo? ReadPerson(DataTable table)
        {
            if (table.Rows.Count == 0)
                return null;

            DataRow r = table.Rows[0];
            return new PersonInfo
            {
                Id = Convert.ToInt32(r["id"]),
                No = SqlText.ToText(r["no"]) ?? "",
                Name = SqlText.ToText(r["full_name"]) ?? ""
            };
        }

        // All active patients, for the "Select Patient" pop-up.
        public static DataTable GetActivePatientList()
        {
            return DatabaseHelper.ExecuteQuery(@"
SELECT patient_id, patient_no, first_name, middle_name, last_name, gender, date_of_birth, mobile_number,
       CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name
FROM Patients
WHERE deleted_at IS NULL
ORDER BY last_name, first_name");
        }

        // All active doctors, for the "Select Doctor" pop-up.
        public static DataTable GetActiveDoctorList()
        {
            return DatabaseHelper.ExecuteQuery(@"
SELECT doctor_id, doctor_no, first_name, middle_name, last_name, specialization, license_number, mobile_number,
       CONCAT_WS(' ', first_name, middle_name, last_name) AS full_name
FROM Doctors
WHERE deleted_at IS NULL
ORDER BY last_name, first_name");
        }

        public static List<string> GetActivePatientNos()
        {
            return GetNos("SELECT patient_no FROM Patients WHERE deleted_at IS NULL AND patient_no IS NOT NULL ORDER BY patient_no");
        }

        public static List<string> GetActiveDoctorNos()
        {
            return GetNos("SELECT doctor_no FROM Doctors WHERE deleted_at IS NULL AND doctor_no IS NOT NULL ORDER BY doctor_no");
        }

        private static List<string> GetNos(string sql)
        {
            List<string> list = new List<string>();
            DataTable table = DatabaseHelper.ExecuteQuery(sql);
            foreach (DataRow row in table.Rows)
                list.Add(row[0].ToString()!);
            return list;
        }
    }
}
