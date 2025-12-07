namespace MyRealProject.Models
{
    public class Doctor
    {
        public int Id { get; set; } 
        public string Name { get; set; }    
        public string Spacialized { get; set; }
        public string ImageURL { get; set; } 
        public ICollection<Appointment> Appointments { get; set; }  
        public ICollection<DoctorClinic> DoctorClinic { get; set; } 

    }
}
