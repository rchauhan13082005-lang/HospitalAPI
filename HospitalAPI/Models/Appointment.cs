namespace HospitalAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentData { get; set; }

        //Foregin Key//
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

    }
}
