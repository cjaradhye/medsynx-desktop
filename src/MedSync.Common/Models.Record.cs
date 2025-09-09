namespace MedSync.Common
{
    public class Record
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string Details { get; set; }
        public DateTime Created { get; set; }
    }
}
