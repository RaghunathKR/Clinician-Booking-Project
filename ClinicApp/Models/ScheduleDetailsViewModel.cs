using Clinic.Entities;
using System.Collections.Generic;

namespace ClinicApp.Models
{
    public class ScheduleDetailsViewModel
    {
        public Schedule Schedule { get; set; }
        public Clinician NewClinician { get; set; } = new Clinician();
        public Appointment NewAppointment { get; set; } = new Appointment();
        public int InPersonCount { get; set; }
        public int PhoneCount { get; set; }
        public int VideoCount { get; set; }

        // Appointment helpers
        public int? SelectedClinicianIdForAppointment { get; set; }
        public string? NewAppointmentTime { get; set; }

        // Availability helpers
        public int? NewAvailabilityClinicianId { get; set; }
        public System.DateTime? NewAvailabilityDate { get; set; }
        public string? NewAvailabilityStartTime { get; set; }
        public string? NewAvailabilityEndTime { get; set; }

        // Display
        public IEnumerable<ClinicianAvailability> AvailabilitySlots { get; set; } = new List<ClinicianAvailability>();
        public List<string> AvailableTimes { get; set; } = new List<string>();
        public List<string> AllTimes30Min { get; set; } = new List<string>();
        public bool IsAdmin { get; set; }
    }
}
