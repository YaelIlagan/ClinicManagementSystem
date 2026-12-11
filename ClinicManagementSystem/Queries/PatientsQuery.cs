using ClinicManagementSystem.Data;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    public static class PatientsQuery
    {
        private const string ListSelect = @"
SELECT p.patient_id,
       p.patient_no,
       p.first_name,
       p.middle_name,
       p.last_name,
       CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) AS full_name,
       p.gender,
       p.date_of_birth,
       p.mobile_number,
       p.landline_number,
       p.email,
       CONCAT_WS(', ', p.house_no_street, p.municipality, p.city_province, p.zip_code) AS address,
       g.full_name AS guardian_name
FROM Patients p
LEFT JOIN Guardians g ON g.guardian_id = p.guardian_id
";

        //Read

        public static DataTable GetAllPatients()
        {
            string sql = ListSelect + " WHERE p.deleted_at IS NULL ORDER BY p.last_name, p.first_name";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static Patient? GetPatientById(int patientId)
        {
            string sql = @"
SELECT p.*,
        g.full_name        AS guardian_name,
        g.mobile_number    AS guardian_mobile,
        g.landline_number  AS guardian_landline,
        g.complete_address AS guardian_address
        FROM Patients p
        LEFT JOIN Guardians g ON g.guardian_id = p.guardian_id
        WHERE p.patient_id = @PatientId AND p.deleted_at IS NULL";

            DataTable table = DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, patientId));

            if (table.Rows.Count == 0)
                return null;

            DataRow r = table.Rows[0];
            Patient p = new Patient
            {
                PatientId = Convert.ToInt32(r["patient_id"]),
                PatientNo = SqlText.ToText(r["patient_no"]),
                FirstName = SqlText.ToText(r["first_name"]) ?? "",
                MiddleName = SqlText.ToText(r["middle_name"]),
                LastName = SqlText.ToText(r["last_name"]) ?? "",
                Gender = SqlText.ToText(r["gender"]),
                DateOfBirth = r["date_of_birth"] == DBNull.Value ? null : Convert.ToDateTime(r["date_of_birth"]),
                Email = SqlText.ToText(r["email"]),
                MobileNumber = SqlText.ToText(r["mobile_number"]),
                LandlineNumber = SqlText.ToText(r["landline_number"]),
                HouseNoStreet = SqlText.ToText(r["house_no_street"]),
                Municipality = SqlText.ToText(r["municipality"]),
                CityProvince = SqlText.ToText(r["city_province"]),
                ZipCode = SqlText.ToText(r["zip_code"]),
                GuardianId = r["guardian_id"] == DBNull.Value ? null : Convert.ToInt32(r["guardian_id"])
            };

            p.Guardian.GuardianId = p.GuardianId;
            p.Guardian.FullName = SqlText.ToText(r["guardian_name"]);
            p.Guardian.MobileNumber = SqlText.ToText(r["guardian_mobile"]);
            p.Guardian.LandlineNumber = SqlText.ToText(r["guardian_landline"]);
            p.Guardian.CompleteAddress = SqlText.ToText(r["guardian_address"]);
            return p;
        }

        // category
        public static DataTable SearchPatients(string category, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllPatients();

            string condition;
            switch (category)
            {
                case "Patient ID No.":
                    condition = "p.patient_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "First Name":
                    condition = "p.first_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Middle Name":
                    condition = "p.middle_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Last Name":
                    condition = "p.last_name LIKE @Keyword ESCAPE '\\'";
                    break;
                default:
                    condition = @"(CONCAT_WS(' ', p.first_name, p.middle_name, p.last_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT_WS(' ', p.first_name, p.last_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT_WS(' ', p.last_name, p.first_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT(p.last_name, ', ', p.first_name) LIKE @Keyword ESCAPE '\')";
                    break;
            }

            string sql = ListSelect + " WHERE p.deleted_at IS NULL AND " + condition + " ORDER BY p.last_name, p.first_name";
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, SqlText.Like(keyword)));
        }

        //Insert
        private static int InsertPatientCore(Patient p)
        {
            return DatabaseHelper.RunInTransaction<int>((conn, tran) =>
            {
                int? guardianId = null;
                if (p.Guardian.HasData())
                    guardianId = InsertGuardian(p.Guardian, conn, tran);

                string patientNo = GenerateNextPatientNo(conn, tran);

                List<SqlParameter> parameters = GetPatientParameters(p, guardianId);
                parameters.Add(DatabaseHelper.Param("@PatientNo", SqlDbType.VarChar, 50, patientNo));

                string sql = @"
INSERT INTO Patients
    (patient_no, first_name, middle_name, last_name, gender, date_of_birth, email,
     mobile_number, landline_number, house_no_street, municipality, city_province,
     zip_code, guardian_id, created_at, updated_at)
VALUES
    (@PatientNo, @FirstName, @MiddleName, @LastName, @Gender, @DateOfBirth, @Email,
     @MobileNumber, @LandlineNumber, @HouseNoStreet, @Municipality, @CityProvince,
     @ZipCode, @GuardianId, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object? newId = DatabaseHelper.ExecuteScalar(sql, conn, tran, parameters.ToArray());

                p.PatientNo = patientNo;
                p.PatientId = Convert.ToInt32(newId);
                return p.PatientId;
            }, IsolationLevel.Serializable);
        }

        //update
        private static bool UpdatePatientCore(Patient p)
        {
            return DatabaseHelper.RunInTransaction<bool>((conn, tran) =>
            {
                DataTable current = DatabaseHelper.ExecuteQuery(
                    "SELECT guardian_id FROM Patients WITH (UPDLOCK) WHERE patient_id = @PatientId AND deleted_at IS NULL",
                    conn, tran,
                    DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, p.PatientId));

                if (current.Rows.Count == 0)
                    return false;

                int? currentGuardianId = current.Rows[0]["guardian_id"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(current.Rows[0]["guardian_id"]);

                int? guardianId = currentGuardianId;
                bool hasGuardian = p.Guardian.HasData();

                if (hasGuardian && currentGuardianId != null)
                {
                    p.Guardian.GuardianId = currentGuardianId;
                    UpdateGuardian(p.Guardian, conn, tran);
                }
                else if (hasGuardian)
                {
                    guardianId = InsertGuardian(p.Guardian, conn, tran);
                }
                else
                {
                    guardianId = null;
                }

                List<SqlParameter> parameters = GetPatientParameters(p, guardianId);
                parameters.Add(DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, p.PatientId));

                string sql = @"
UPDATE Patients
SET first_name = @FirstName, middle_name = @MiddleName, last_name = @LastName,
    gender = @Gender, date_of_birth = @DateOfBirth, email = @Email,
    mobile_number = @MobileNumber, landline_number = @LandlineNumber,
    house_no_street = @HouseNoStreet, municipality = @Municipality,
    city_province = @CityProvince, zip_code = @ZipCode,
    guardian_id = @GuardianId, updated_at = GETDATE()
WHERE patient_id = @PatientId AND deleted_at IS NULL";

                int rows = DatabaseHelper.ExecuteNonQuery(sql, conn, tran, parameters.ToArray());

                if (!hasGuardian && currentGuardianId != null)
                    SoftDeleteGuardianIfUnused(currentGuardianId.Value, conn, tran);

                return rows > 0;
            });
        }

        private static bool DeletePatientCore(int patientId)
        {
            string sql = @"
UPDATE Patients
SET deleted_at = GETDATE(), updated_at = GETDATE()
WHERE patient_id = @PatientId AND deleted_at IS NULL";

            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@PatientId", SqlDbType.Int, 0, patientId));
            return rows > 0;
        }

        //helpers

        private static List<SqlParameter> GetPatientParameters(Patient p, int? guardianId)
        {
            return new List<SqlParameter>
            {
                DatabaseHelper.Param("@FirstName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(p.FirstName)),
                DatabaseHelper.Param("@MiddleName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(p.MiddleName)),
                DatabaseHelper.Param("@LastName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(p.LastName)),
                DatabaseHelper.Param("@Gender", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(p.Gender)),
                DatabaseHelper.Param("@DateOfBirth", SqlDbType.Date, 0, p.DateOfBirth),
                DatabaseHelper.Param("@Email", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(p.Email)),
                DatabaseHelper.Param("@MobileNumber", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(p.MobileNumber)),
                DatabaseHelper.Param("@LandlineNumber", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(p.LandlineNumber)),
                DatabaseHelper.Param("@HouseNoStreet", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(p.HouseNoStreet)),
                DatabaseHelper.Param("@Municipality", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(p.Municipality)),
                DatabaseHelper.Param("@CityProvince", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(p.CityProvince)),
                DatabaseHelper.Param("@ZipCode", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(p.ZipCode)),
                DatabaseHelper.Param("@GuardianId", SqlDbType.Int, 0, guardianId)
            };
        }

        private static SqlParameter[] GetGuardianParameters(Guardian g)
        {
            return new SqlParameter[]
            {
                DatabaseHelper.Param("@FullName", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(g.FullName)),
                DatabaseHelper.Param("@Mobile", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(g.MobileNumber)),
                DatabaseHelper.Param("@Landline", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(g.LandlineNumber)),
                DatabaseHelper.Param("@Address", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(g.CompleteAddress))
            };
        }

        private static int InsertGuardian(Guardian g, SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
INSERT INTO Guardians (full_name, mobile_number, landline_number, complete_address, created_at, updated_at)
VALUES (@FullName, @Mobile, @Landline, @Address, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object? id = DatabaseHelper.ExecuteScalar(sql, conn, tran, GetGuardianParameters(g));
            return Convert.ToInt32(id);
        }

        private static void UpdateGuardian(Guardian g, SqlConnection conn, SqlTransaction tran)
        {
            List<SqlParameter> parameters = GetGuardianParameters(g).ToList();
            parameters.Add(DatabaseHelper.Param("@GuardianId", SqlDbType.Int, 0, g.GuardianId));

            string sql = @"
UPDATE Guardians
SET full_name = @FullName, mobile_number = @Mobile, landline_number = @Landline,
    complete_address = @Address, updated_at = GETDATE()
WHERE guardian_id = @GuardianId AND deleted_at IS NULL";

            DatabaseHelper.ExecuteNonQuery(sql, conn, tran, parameters.ToArray());
        }

        private static void SoftDeleteGuardianIfUnused(int guardianId, SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
UPDATE Guardians
SET deleted_at = GETDATE(), updated_at = GETDATE()
WHERE guardian_id = @GuardianId AND deleted_at IS NULL
  AND NOT EXISTS (SELECT 1 FROM Patients WHERE guardian_id = @GuardianId AND deleted_at IS NULL)";

            DatabaseHelper.ExecuteNonQuery(sql, conn, tran,
                DatabaseHelper.Param("@GuardianId", SqlDbType.Int, 0, guardianId));
        }

        private static string GenerateNextPatientNo(SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
SELECT ISNULL(MAX(TRY_CAST(REPLACE(SUBSTRING(patient_no, 4, 7), '-', '') AS INT)), 0)
FROM Patients WITH (UPDLOCK, HOLDLOCK)
WHERE patient_no LIKE 'PT-[0-9][0-9][0-9]-[0-9][0-9][0-9]'";

            object? max = DatabaseHelper.ExecuteScalar(sql, conn, tran);
            int next = Convert.ToInt32(max) + 1;
            return "PT-" + (next / 1000).ToString("D3") + "-" + (next % 1000).ToString("D3");
        }

        // ---------- Public methods (these also write the activity log) ----------

        public static int InsertPatient(Patient p)
        {
            int id = InsertPatientCore(p);
            ActivityLogQuery.Write(ActivityLogQuery.ModulePatients, ActivityLogQuery.ActionAdd,
                "Added patient " + p.PatientNo + " - " + p.FirstName + " " + p.LastName);
            return id;
        }

        public static bool UpdatePatient(Patient p)
        {
            bool updated = UpdatePatientCore(p);
            if (updated)
                ActivityLogQuery.Write(ActivityLogQuery.ModulePatients, ActivityLogQuery.ActionUpdate,
                    "Updated patient " + p.FirstName + " " + p.LastName);
            return updated;
        }

        public static bool DeletePatient(int patientId)
        {
            string label = GetPatientLabel(patientId);
            bool deleted = DeletePatientCore(patientId);
            if (deleted)
                ActivityLogQuery.Write(ActivityLogQuery.ModulePatients, ActivityLogQuery.ActionDelete,
                    "Deleted patient " + label);
            return deleted;
        }

        // "PAT-000001 - Maria Santos" (for the log text)
        private static string GetPatientLabel(int patientId)
        {
            object? label = DatabaseHelper.ExecuteScalar(
                "SELECT patient_no + ' - ' + first_name + ' ' + last_name FROM Patients WHERE patient_id = @Id",
                DatabaseHelper.Param("@Id", SqlDbType.Int, 0, patientId));
            return label?.ToString() ?? ("ID " + patientId);
        }
    }
}
