using System.ComponentModel.DataAnnotations;

namespace MyRealProject.Models
{
    public class Patient
    {
        public int Id { get; set; }
        [MaxLength(100)]    
        [Required(ErrorMessage ="Name Rquired")]
        public string Name { get; set; }
        public DateOnly BitrhDate { get; set; }
        public Gendar Gendar { get; set; }
        public ICollection<Appointment> Appointments { get; set; }  

    } 
    public enum Gendar
    {
      male,
      fmale
    }

}
