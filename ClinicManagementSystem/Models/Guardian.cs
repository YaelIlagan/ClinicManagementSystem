namespace ClinicManagementSystem.Models
{
    public class Guardian
    {
        public int? GuardianId { get; set; }
        public string? FullName { get; set; }
        public string? MobileNumber { get; set; }
        public string? LandlineNumber { get; set; }
        public string? CompleteAddress { get; set; }

        public bool HasData()
        {
            return !string.IsNullOrWhiteSpace(FullName)
                || !string.IsNullOrWhiteSpace(MobileNumber)
                || !string.IsNullOrWhiteSpace(LandlineNumber)
                || !string.IsNullOrWhiteSpace(CompleteAddress);
        }
    }
}
