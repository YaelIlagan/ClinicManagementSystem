namespace ClinicManagementSystem.Models
{
    public class MedicalRecord
    {
        public int RecordId { get; set; }
        public string? RecordNo { get; set; }   // REC-000-001
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public int AppointmentId { get; set; }
        public DateTime RecordDate { get; set; }
        public string? Diagnosis { get; set; }
        public string? Treatment { get; set; }
        public string? Prescriptions { get; set; }

        // Filled when a record is read from the database (patient/doctor may be archived).
        public string? PatientNo { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorNo { get; set; }
        public string? DoctorName { get; set; }
        public string? AppointmentNo { get; set; }
        public DateTime? AppointmentDate { get; set; }
        public TimeSpan? AppointmentTime { get; set; }
    }
}
