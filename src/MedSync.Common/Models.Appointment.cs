namespace MedSync.Common
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public DateTime Date { get; set; }
        public string Doctor { get; set; }
        public string Location { get; set; }
    }
}
