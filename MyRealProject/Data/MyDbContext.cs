using Microsoft.EntityFrameworkCore;
using MyRealProject.Models;
using System.Data;
using System.Runtime;

namespace MyRealProject.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }
        public DbSet<Appointment> Appointments { get; set; }    
        public DbSet<Clinic> Clinic { get; set; }
        public DbSet<Doctor> Doctors { get; set; }  
        public DbSet<DoctorClinic> DoctorsClinic { get; set; }
        public DbSet<Patient> Patients { get; set; }    
        public DbSet<Treatment> Treatments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DoctorClinic>().
              HasKey(k => new { k.clinicId, k.DoctorId });
            modelBuilder.Entity<DoctorClinic>()
            .HasOne(d=>d.Doctor)
            .WithMany(dc=>dc.DoctorClinic)
            .HasForeignKey(dc=>dc.DoctorId);
            modelBuilder.Entity<DoctorClinic>()
                .HasOne(c => c.Clinic)
                .WithMany(dc => dc.doctorClinics)
                .HasForeignKey(i => i.clinicId);
            
           


        }

       
    }
}


