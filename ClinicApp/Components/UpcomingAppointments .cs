using Microsoft.AspNetCore.Mvc;
using Clinic.Entities; // Ensure this namespace is included for AppointmentTypeOptions
using ClinicApp.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace ClinicApp.Components
{
    public class UpcomingAppointments : ViewComponent
    {
        private readonly ClinicScheduleDbContext _clinicScheduleDbContext;

        public UpcomingAppointments(ClinicScheduleDbContext clinicScheduleDbContext)
        {
            _clinicScheduleDbContext = clinicScheduleDbContext;
        }

        public IViewComponentResult Invoke(int numberOfAppointmentsToDisplay)
        {
            DateTime now = DateTime.Now;

            var appointments = _clinicScheduleDbContext.Appointments
                .Include(a => a.Schedule)
                .Where(a => a.AppointmentDate >= now && a.AppointmentType == AppointmentTypeOptions.InPerson)
                .OrderBy(a => a.AppointmentDate)
                .Take(numberOfAppointmentsToDisplay)
                .ToList();

            return View(appointments);
        }
    }
}
