namespace ClinicManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public string? AppointmentNo { get; set; }   // APT-000-001
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string? Notes { get; set; }

        // only read when soft deleted/archived
        public string? PatientNo { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorNo { get; set; }
        public string? DoctorName { get; set; }
    }
}
