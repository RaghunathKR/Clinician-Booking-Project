using System.ComponentModel.DataAnnotations;

namespace Clinic.Entities
{
    public class Clinician
    {
        public int ClinicianId { get; set; }

        [Required(ErrorMessage = "Professional Registration Number is required.")]
        public string? ProfessionalRegistrationNumber { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        public string? LastName { get; set; }

        public string? FullName
        {
            get
            {
                return $"{LastName}, {FirstName}";
            }
        }

        // Availability Properties
        public string? Specialty { get; set; }
        
        public string? Availability { get; set; }
        
        public string? WorkingHours { get; set; }
        
        [RegularExpression(@"^\d{3}-\d{3}-\d{4}$", ErrorMessage = "Contact number must be in 123-123-1234 format.")]
        public string? ContactNumber { get; set; }
        
        [EmailAddress(ErrorMessage = "Email must be a valid email address (e.g., name@example.com).")]
        public string? Email { get; set; }

        // Foreign Key:
        public int? ScheduleId { get; set; }

        // Navigation Property:
        public Schedule? Schedule { get; set; }
    }
}
