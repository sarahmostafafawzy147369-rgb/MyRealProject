using System.ComponentModel.DataAnnotations.Schema;

namespace MyRealProject.Models
{
    public class Treatment
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public string Description { get; set; } 
       public ICollection<Appointment> Appointments { get; set; }
    }
}
