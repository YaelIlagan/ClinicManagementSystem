using ClinicManagementSystem.Data;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Queries
{
    public static class DoctorsQuery
    {
        private const string ListSelect = @"
SELECT d.doctor_id,
       d.doctor_no,
       d.first_name,
       d.middle_name,
       d.last_name,
       CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) AS full_name,
       d.gender,
       d.date_of_birth,
       d.license_number,
       d.specialization,
       d.mobile_number,
       d.landline_number,
       d.email,
       CONCAT_WS(', ', d.house_no_street, d.municipality, d.city_province, d.zip_code) AS address
FROM Doctors d
";

        // ---------- READ ----------

        public static DataTable GetAllDoctors()
        {
            string sql = ListSelect + " WHERE d.deleted_at IS NULL ORDER BY d.last_name, d.first_name";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public static DataTable GetDoctorsBySpecialization(string specialization)
        {
            string sql = ListSelect + " WHERE d.deleted_at IS NULL AND d.specialization = @Specialization ORDER BY d.last_name, d.first_name";
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Specialization", SqlDbType.VarChar, 100, specialization));
        }

        public static Doctor? GetDoctorById(int doctorId)
        {
            DataTable table = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM Doctors WHERE doctor_id = @DoctorId AND deleted_at IS NULL",
                DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, doctorId));

            if (table.Rows.Count == 0)
                return null;

            DataRow r = table.Rows[0];
            return new Doctor
            {
                DoctorId = Convert.ToInt32(r["doctor_id"]),
                DoctorNo = SqlText.ToText(r["doctor_no"]),
                FirstName = SqlText.ToText(r["first_name"]) ?? "",
                MiddleName = SqlText.ToText(r["middle_name"]),
                LastName = SqlText.ToText(r["last_name"]) ?? "",
                Gender = SqlText.ToText(r["gender"]),
                DateOfBirth = r["date_of_birth"] == DBNull.Value ? null : Convert.ToDateTime(r["date_of_birth"]),
                LicenseNumber = SqlText.ToText(r["license_number"]),
                Specialization = SqlText.ToText(r["specialization"]),
                Email = SqlText.ToText(r["email"]),
                MobileNumber = SqlText.ToText(r["mobile_number"]),
                LandlineNumber = SqlText.ToText(r["landline_number"]),
                HouseNoStreet = SqlText.ToText(r["house_no_street"]),
                Municipality = SqlText.ToText(r["municipality"]),
                CityProvince = SqlText.ToText(r["city_province"]),
                ZipCode = SqlText.ToText(r["zip_code"])
            };
        }

        public static DataTable SearchDoctors(string category, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAllDoctors();

            string condition;
            switch (category)
            {
                case "Doctor ID No.":
                    condition = "d.doctor_no LIKE @Keyword ESCAPE '\\'";
                    break;
                case "First Name":
                    condition = "d.first_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Middle Name":
                    condition = "d.middle_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Last Name":
                    condition = "d.last_name LIKE @Keyword ESCAPE '\\'";
                    break;
                case "Specialization":
                    condition = "d.specialization LIKE @Keyword ESCAPE '\\'";
                    break;
                case "License No.":
                    condition = "d.license_number LIKE @Keyword ESCAPE '\\'";
                    break;
                default: // "Complete Name"
                    condition = @"(CONCAT_WS(' ', d.first_name, d.middle_name, d.last_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT_WS(' ', d.first_name, d.last_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT_WS(' ', d.last_name, d.first_name) LIKE @Keyword ESCAPE '\'
                                OR CONCAT(d.last_name, ', ', d.first_name) LIKE @Keyword ESCAPE '\')";
                    break;
            }

            string sql = ListSelect + " WHERE d.deleted_at IS NULL AND " + condition + " ORDER BY d.last_name, d.first_name";
            return DatabaseHelper.ExecuteQuery(sql,
                DatabaseHelper.Param("@Keyword", SqlDbType.VarChar, 300, SqlText.Like(keyword)));
        }

        // Insert
        private static int InsertDoctorCore(Doctor d)
        {
            return DatabaseHelper.RunInTransaction<int>((conn, tran) =>
            {
                CheckLicenseNotUsed(d.LicenseNumber, 0, conn, tran);

                string doctorNo = GenerateNextDoctorNo(conn, tran);

                List<SqlParameter> parameters = GetDoctorParameters(d);
                parameters.Add(DatabaseHelper.Param("@DoctorNo", SqlDbType.VarChar, 50, doctorNo));

                string sql = @"
INSERT INTO Doctors
    (doctor_no, first_name, middle_name, last_name, gender, date_of_birth, license_number,
     specialization, email, mobile_number, landline_number, house_no_street, municipality,
     city_province, zip_code, created_at, updated_at)
VALUES
    (@DoctorNo, @FirstName, @MiddleName, @LastName, @Gender, @DateOfBirth, @LicenseNumber,
     @Specialization, @Email, @MobileNumber, @LandlineNumber, @HouseNoStreet, @Municipality,
     @CityProvince, @ZipCode, GETDATE(), GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                object? newId = DatabaseHelper.ExecuteScalar(sql, conn, tran, parameters.ToArray());

                d.DoctorNo = doctorNo;
                d.DoctorId = Convert.ToInt32(newId);
                return d.DoctorId;
            }, IsolationLevel.Serializable);
        }

        // UPDATE
        private static bool UpdateDoctorCore(Doctor d)
        {
            return DatabaseHelper.RunInTransaction<bool>((conn, tran) =>
            {
                CheckLicenseNotUsed(d.LicenseNumber, d.DoctorId, conn, tran);

                List<SqlParameter> parameters = GetDoctorParameters(d);
                parameters.Add(DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, d.DoctorId));

                string sql = @"
UPDATE Doctors
SET first_name = @FirstName, middle_name = @MiddleName, last_name = @LastName,
    gender = @Gender, date_of_birth = @DateOfBirth, license_number = @LicenseNumber,
    specialization = @Specialization, email = @Email, mobile_number = @MobileNumber,
    landline_number = @LandlineNumber, house_no_street = @HouseNoStreet,
    municipality = @Municipality, city_province = @CityProvince, zip_code = @ZipCode,
    updated_at = GETDATE()
WHERE doctor_id = @DoctorId AND deleted_at IS NULL";

                return DatabaseHelper.ExecuteNonQuery(sql, conn, tran, parameters.ToArray()) > 0;
            });
        }

        // soft delete

        private static bool DeleteDoctorCore(int doctorId)
        {
            string sql = @"
UPDATE Doctors
SET deleted_at = GETDATE(), updated_at = GETDATE()
WHERE doctor_id = @DoctorId AND deleted_at IS NULL";

            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                DatabaseHelper.Param("@DoctorId", SqlDbType.Int, 0, doctorId));
            return rows > 0;
        }

        // helpers

        private static List<SqlParameter> GetDoctorParameters(Doctor d)
        {
            return new List<SqlParameter>
            {
                DatabaseHelper.Param("@FirstName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.FirstName)),
                DatabaseHelper.Param("@MiddleName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.MiddleName)),
                DatabaseHelper.Param("@LastName", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.LastName)),
                DatabaseHelper.Param("@Gender", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(d.Gender)),
                DatabaseHelper.Param("@DateOfBirth", SqlDbType.Date, 0, d.DateOfBirth),
                DatabaseHelper.Param("@LicenseNumber", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.LicenseNumber)),
                DatabaseHelper.Param("@Specialization", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.Specialization)),
                DatabaseHelper.Param("@Email", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(d.Email)),
                DatabaseHelper.Param("@MobileNumber", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(d.MobileNumber)),
                DatabaseHelper.Param("@LandlineNumber", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(d.LandlineNumber)),
                DatabaseHelper.Param("@HouseNoStreet", SqlDbType.VarChar, 255, SqlText.NullIfEmpty(d.HouseNoStreet)),
                DatabaseHelper.Param("@Municipality", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.Municipality)),
                DatabaseHelper.Param("@CityProvince", SqlDbType.VarChar, 100, SqlText.NullIfEmpty(d.CityProvince)),
                DatabaseHelper.Param("@ZipCode", SqlDbType.VarChar, 20, SqlText.NullIfEmpty(d.ZipCode))
            };
        }

        private static void CheckLicenseNotUsed(string? license, int excludeDoctorId, SqlConnection conn, SqlTransaction tran)
        {
            string? cleaned = SqlText.NullIfEmpty(license);
            if (cleaned == null)
                return;

            object? count = DatabaseHelper.ExecuteScalar(@"
SELECT COUNT(*) FROM Doctors WITH (UPDLOCK, HOLDLOCK)
WHERE license_number = @License AND deleted_at IS NULL AND doctor_id <> @ExcludeId",
                conn, tran,
                DatabaseHelper.Param("@License", SqlDbType.VarChar, 100, cleaned),
                DatabaseHelper.Param("@ExcludeId", SqlDbType.Int, 0, excludeDoctorId));

            if (Convert.ToInt32(count) > 0)
                throw new InvalidOperationException("This license number is already used by another doctor.");
        }

        private static string GenerateNextDoctorNo(SqlConnection conn, SqlTransaction tran)
        {
            string sql = @"
SELECT ISNULL(MAX(TRY_CAST(REPLACE(SUBSTRING(doctor_no, 4, 7), '-', '') AS INT)), 0)
FROM Doctors WITH (UPDLOCK, HOLDLOCK)
WHERE doctor_no LIKE 'DR-[0-9][0-9][0-9]-[0-9][0-9][0-9]'";

            object? max = DatabaseHelper.ExecuteScalar(sql, conn, tran);
            int next = Convert.ToInt32(max) + 1;
            return "DR-" + (next / 1000).ToString("D3") + "-" + (next % 1000).ToString("D3");
        }

        // ---------- Public methods (these also write the activity log) ----------

        public static int InsertDoctor(Doctor d)
        {
            int id = InsertDoctorCore(d);
            ActivityLogQuery.Write(ActivityLogQuery.ModuleDoctors, ActivityLogQuery.ActionAdd,
                "Added doctor " + d.DoctorNo + " - " + d.FirstName + " " + d.LastName);
            return id;
        }

        public static bool UpdateDoctor(Doctor d)
        {
            bool updated = UpdateDoctorCore(d);
            if (updated)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleDoctors, ActivityLogQuery.ActionUpdate,
                    "Updated doctor " + d.FirstName + " " + d.LastName);
            return updated;
        }

        public static bool DeleteDoctor(int doctorId)
        {
            string label = GetDoctorLabel(doctorId);
            bool deleted = DeleteDoctorCore(doctorId);
            if (deleted)
                ActivityLogQuery.Write(ActivityLogQuery.ModuleDoctors, ActivityLogQuery.ActionDelete,
                    "Deleted doctor " + label);
            return deleted;
        }

        // "DOC-000001 - Ana Reyes" (for the log text)
        private static string GetDoctorLabel(int doctorId)
        {
            object? label = DatabaseHelper.ExecuteScalar(
                "SELECT doctor_no + ' - ' + first_name + ' ' + last_name FROM Doctors WHERE doctor_id = @Id",
                DatabaseHelper.Param("@Id", SqlDbType.Int, 0, doctorId));
            return label?.ToString() ?? ("ID " + doctorId);
        }
    }
}
