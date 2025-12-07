namespace MyRealProject.Models
{
    public class Clinic
    {
        public int Id { get; set; } 
        public string Name { get; set; }    
        public string Address { get; set; } 
        public string phonenumber { get; set; }
        public ICollection<Appointment> Appointments { get; set; }  
        public ICollection<DoctorClinic> doctorClinics { get; set; }    
    }
}
