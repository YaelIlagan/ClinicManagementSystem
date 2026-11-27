namespace ClinicManagementSystem.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public string? DoctorNo { get; set; }
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = "";
        public string? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Specialization { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? LandlineNumber { get; set; }
        public string? HouseNoStreet { get; set; }
        public string? Municipality { get; set; }
        public string? CityProvince { get; set; }
        public string? ZipCode { get; set; }
    }
}
