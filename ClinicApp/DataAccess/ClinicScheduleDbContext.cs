using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using Clinic.Entities;
using ClinicApp.Entities;
using Microsoft.AspNetCore.Identity;

namespace ClinicApp.DataAccess
{
    public class ClinicScheduleDbContext : IdentityDbContext<User>
    {
        public static async Task CreateAdminUser(IServiceProvider serviceProvider)
        {
            UserManager<User> userManager =
                serviceProvider.GetRequiredService<UserManager<User>>();
            RoleManager<IdentityRole> roleManager = serviceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string email = "admin@clinic.com";
            string username = "admin";
            string password = "Admin123!";
            string roleName = "Admin";

            // if role doesn't exist, create it
            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
            // if username doesn't exist, create it and add it to role
            if (await userManager.FindByEmailAsync(email) == null)
            {
                User user = new User 
                { 
                    UserName = username,
                    Email = email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, roleName);
                }
            }
        }

        public ClinicScheduleDbContext(DbContextOptions<ClinicScheduleDbContext> options)
            : base(options)
        {
        }

        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Clinician> Clinicians { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ClinicianAvailability> ClinicianAvailabilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map enum values --> strings in DB based on enum name:
            modelBuilder.Entity<Appointment>()
                .Property(a => a.AppointmentType)
                .HasConversion<string>()
                .HasMaxLength(64);

            // Seed some Schedules:
            modelBuilder.Entity<Schedule>().HasData(
                new Schedule() { ScheduleId = 1, Name = "Main Street clinic schedule" },
                new Schedule() { ScheduleId = 2, Name = "Surrey street clinic schedule" }
            );

            // Seed some Clinicians:
            modelBuilder.Entity<Clinician>().HasData(
                new Clinician() { ClinicianId = 1, ProfessionalRegistrationNumber = "ADF-173456", FirstName = "Bart", LastName = "Simpson", ScheduleId = 1, Specialty = "Cardiology", Availability = "Full Time", WorkingHours = "Mon-Fri 9AM-5PM", ContactNumber = "555-0101", Email = "bart.simpson@clinic.com" },
                new Clinician() { ClinicianId = 2, ProfessionalRegistrationNumber = "DAB-997768", FirstName = "Lisa", LastName = "Simpson", ScheduleId = 1, Specialty = "Neurology", Availability = "Part Time", WorkingHours = "Mon-Wed 10AM-3PM", ContactNumber = "555-0102", Email = "lisa.simpson@clinic.com" },
                new Clinician() { ClinicianId = 3, ProfessionalRegistrationNumber = "FGK-874559", FirstName = "Maggie", LastName = "Simpson", ScheduleId = 2, Specialty = "Pediatrics", Availability = "Full Time", WorkingHours = "Mon-Fri 8AM-4PM", ContactNumber = "555-0103", Email = "maggie.simpson@clinic.com" },
                new Clinician() { ClinicianId = 4, ProfessionalRegistrationNumber = "LMP-114092", FirstName = "Marge", LastName = "Simpson", ScheduleId = 2, Specialty = "Dermatology", Availability = "Weekends Only", WorkingHours = "Sat-Sun 9AM-2PM", ContactNumber = "555-0104", Email = "marge.simpson@clinic.com" },
                new Clinician() { ClinicianId = 5, ProfessionalRegistrationNumber = "ZCH-575930", FirstName = "Homer", LastName = "Simpson", ScheduleId = 2, Specialty = "Emergency Medicine", Availability = "On Call", WorkingHours = "24/7 Emergency", ContactNumber = "555-0105", Email = "homer.simpson@clinic.com" }
            );

            // Seed some Appointments:
            modelBuilder.Entity<Appointment>().HasData(
                new Appointment() { AppointmentId = 1, AppointmentDate = new DateTime(2023, 2, 7), PatientName = "Groucho Marx", ScheduleId = 1, ClinicianId = 1 },
                new Appointment() { AppointmentId = 2, AppointmentDate = new DateTime(2023, 2, 9), PatientName = "Harpo Marx", ScheduleId = 1, ClinicianId = 2 },
                new Appointment() { AppointmentId = 3, AppointmentDate = new DateTime(2023, 5, 8), PatientName = "Chico Marx", ScheduleId = 2, ClinicianId = 3 },
                new Appointment() { AppointmentId = 4, AppointmentDate = new DateTime(2023, 11, 24), PatientName = "Zeppo Marx", ScheduleId = 2, ClinicianId = 4 },
                new Appointment() { AppointmentId = 5, AppointmentDate = new DateTime(2023, 12, 29), PatientName = "Gummo Marx", ScheduleId = 2, ClinicianId = 5 },
                new Appointment() { AppointmentId = 6, AppointmentDate = new DateTime(2022, 5, 31), PatientName = "John Lennon", ScheduleId = 1, AppointmentType = AppointmentTypeOptions.Video, ClinicianId = 1 },
                new Appointment() { AppointmentId = 7, AppointmentDate = new DateTime(2022, 7, 17), PatientName = "Paul McCartney", ScheduleId = 1, AppointmentType = AppointmentTypeOptions.Phone, ClinicianId = 2 },
                new Appointment() { AppointmentId = 8, AppointmentDate = new DateTime(2022, 8, 5), PatientName = "George Harrison", ScheduleId = 2, AppointmentType = AppointmentTypeOptions.Phone, ClinicianId = 3 },
                new Appointment() { AppointmentId = 9, AppointmentDate = new DateTime(2022, 8, 17), PatientName = "Ringo Starr", ScheduleId = 2, AppointmentType = AppointmentTypeOptions.Video, ClinicianId = 4 }
            );

            // Seed clinician availability (example slots)
            modelBuilder.Entity<ClinicianAvailability>().HasData(
                new ClinicianAvailability { ClinicianAvailabilityId = 1, ClinicianId = 1, StartDateTime = DateTime.Today.AddDays(1).AddHours(9), EndDateTime = DateTime.Today.AddDays(1).AddHours(9).AddMinutes(30) },
                new ClinicianAvailability { ClinicianAvailabilityId = 2, ClinicianId = 1, StartDateTime = DateTime.Today.AddDays(1).AddHours(9).AddMinutes(30), EndDateTime = DateTime.Today.AddDays(1).AddHours(10) },
                new ClinicianAvailability { ClinicianAvailabilityId = 3, ClinicianId = 2, StartDateTime = DateTime.Today.AddDays(2).AddHours(10), EndDateTime = DateTime.Today.AddDays(2).AddHours(10).AddMinutes(30) }
            );
        }
    }
}
