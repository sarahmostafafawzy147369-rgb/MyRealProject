using System.ComponentModel.DataAnnotations.Schema;

namespace MyRealProject.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public status status { get; set; } 
        public int PatientId { get; set; }
        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
        public int TreatmentId { get; set; }
        [ForeignKey (nameof(TreatmentId))]
        public Treatment Treatment { get; set; }
        public int AppoinetmentId { get; set; }
        [ForeignKey(nameof(AppoinetmentId))]
        public Appointment appointment { get; set; }
        public int DocotorId { get; set; }
        [ForeignKey(nameof(DocotorId))]  
        public int ClinicId { get; set; }
        [ForeignKey(nameof(ClinicId))] 
        
        public Clinic Clinic { get; set; }
        
        public Doctor Doctor { get; set; }
    }
    public enum status
    {
        pending,
        inprogress,
        compeleted
    }
 

      
}
