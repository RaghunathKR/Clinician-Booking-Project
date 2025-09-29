using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Entities
{
    public enum AppointmentTypeOptions { InPerson, Phone, Video };

    public class Appointment
    {
        public int AppointmentId { get; set; }

        public DateTime? AppointmentDate { get; set; }

        public string? PatientName { get; set; }

        public AppointmentTypeOptions AppointmentType { get; set; } = AppointmentTypeOptions.InPerson;

        // Link to clinician who will handle the appointment
        public int? ClinicianId { get; set; }

        public Clinician? Clinician { get; set; }

        // FK:
        public int? ScheduleId { get; set; }

        // And nav prop:
        public Schedule? Schedule { get; set; }
    }
}
