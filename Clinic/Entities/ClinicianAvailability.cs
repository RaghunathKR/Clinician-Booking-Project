using System;

namespace Clinic.Entities
{
    public class ClinicianAvailability
    {
        public int ClinicianAvailabilityId { get; set; }

        public int ClinicianId { get; set; }
        public Clinician? Clinician { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public bool IsBooked { get; set; } = false;
    }
}



