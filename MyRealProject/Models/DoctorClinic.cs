using System.ComponentModel.DataAnnotations.Schema;

namespace MyRealProject.Models
{
    public class DoctorClinic
    {
        public int DoctorId { get; set; }
        [ForeignKey(nameof(DoctorId))]
        public Doctor Doctor    { get; set; }
        public int clinicId { get; set; }
        [ForeignKey("clinicId")]
        public Clinic Clinic { get; set; }
    }
}
