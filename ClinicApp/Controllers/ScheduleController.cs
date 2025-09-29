using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicApp.DataAccess;
using Clinic.Entities;
using ClinicApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
using ClinicApp.Entities;

namespace ClinicApp.Controllers
{
    [Authorize] // Restrict all actions in this controller to authenticated users by default
    public class ScheduleController : Controller
    {
        private readonly ClinicScheduleDbContext _clinicScheduleDbContext;
        private readonly UserManager<User> _userManager;

        public ScheduleController(ClinicScheduleDbContext clinicScheduleDbContext, UserManager<User> userManager)
        {
            _clinicScheduleDbContext = clinicScheduleDbContext;
            _userManager = userManager;
        }

        [HttpGet("/schedules")]
        public IActionResult GetAllSchedules()
        {
            var schedules = _clinicScheduleDbContext.Schedules
                .Include(s => s.Clinicians)
                .Include(s => s.Appointments)
                .OrderByDescending(s => s.DateCreated)
                .ToList();

            return View("Items", schedules);
        }

        [HttpGet("/schedules/{id}")]
        public async Task<IActionResult> GetScheduleById(int id)
        {
            var schedule = _clinicScheduleDbContext.Schedules
                .Include(s => s.Clinicians)
                .Include(s => s.Appointments)
                .FirstOrDefault(s => s.ScheduleId == id);

            if (schedule == null)
                return NotFound();

            // Populate a view model with necessary data
            var clinicianIds = schedule?.Clinicians?.Select(c => c.ClinicianId).ToList() ?? new List<int>();
            var availabilitySlots = _clinicScheduleDbContext.ClinicianAvailabilities
                .Include(a => a.Clinician)
                .Where(a => clinicianIds.Contains(a.ClinicianId))
                .OrderBy(a => a.StartDateTime)
                .ToList();

            // Generate 30-minute time slots
            var allTimes = new List<string>();
            for (int hour = 0; hour < 24; hour++)
            {
                for (int minute = 0; minute < 60; minute += 30)
                {
                    allTimes.Add($"{hour:D2}:{minute:D2}");
                }
            }

            // Check if current user is admin
            var currentUser = await _userManager.GetUserAsync(User);
            var isAdmin = currentUser != null && await _userManager.IsInRoleAsync(currentUser, "Admin");

            var viewModel = new ScheduleDetailsViewModel
            {
                Schedule = schedule,
                NewClinician = new Clinician { ScheduleId = id },
                NewAppointment = new Appointment { ScheduleId = id, AppointmentId = 0 },
                InPersonCount = schedule.Appointments?.Count(a => a.AppointmentType == AppointmentTypeOptions.InPerson) ?? 0,
                PhoneCount = schedule.Appointments?.Count(a => a.AppointmentType == AppointmentTypeOptions.Phone) ?? 0,
                VideoCount = schedule.Appointments?.Count(a => a.AppointmentType == AppointmentTypeOptions.Video) ?? 0,
                AvailabilitySlots = availabilitySlots,
                SelectedClinicianIdForAppointment = schedule?.Clinicians?.FirstOrDefault()?.ClinicianId,
                NewAppointmentTime = DateTime.Now.AddMinutes((30 - (DateTime.Now.Minute % 30)) % 30).ToString("HH:mm"),
                NewAvailabilityDate = DateTime.Today,
                NewAvailabilityStartTime = "09:00",
                NewAvailabilityEndTime = "09:30",
                AllTimes30Min = allTimes,
                AvailableTimes = new List<string>(), // Will be populated by AJAX
                IsAdmin = isAdmin
            };

            return View("Details", viewModel);
        }

        [HttpGet("/schedules/add-request")]
        public IActionResult GetAddScheduleRequest()
        {
            return View("AddSchedule", new Schedule());
        }

        [HttpPost("/schedules")]
        public IActionResult AddNewSchedule(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                _clinicScheduleDbContext.Schedules.Add(schedule);
                _clinicScheduleDbContext.SaveChanges();

                TempData["LastActionMessage"] = $"The schedule \"{schedule.Name}\" was added.";

                return RedirectToAction("GetAllSchedules", "Schedule");
            }

            return View("AddSchedule", schedule);
        }

        [HttpGet("/schedules/{id}/edit-request")]
        public IActionResult GetEditRequestById(int id)
        {
            var schedule = _clinicScheduleDbContext.Schedules.Find(id);
            if (schedule == null)
                return NotFound();

            return View("EditSchedule", schedule);
        }

        [HttpPost("/schedules/edit-requests")]
        public IActionResult ProcessEditRequest(Schedule schedule)
        {
            if (ModelState.IsValid)
            {
                _clinicScheduleDbContext.Schedules.Update(schedule);
                _clinicScheduleDbContext.SaveChanges();

                TempData["LastActionMessage"] = $"The schedule \"{schedule.Name}\" was updated.";

                return RedirectToAction("GetAllSchedules", "Schedule");
            }

            return View("EditSchedule", schedule);
        }

        [HttpGet("/schedules/{id}/delete-request")]
        [Authorize(Roles = "Admin")] // Restrict delete requests to users with the Admin role
        public IActionResult GetDeleteRequestById(int id)
        {
            var schedule = _clinicScheduleDbContext.Schedules.Find(id);
            if (schedule == null)
                return NotFound();

            return View("DeleteConfirmation", schedule);
        }

        [HttpPost("/schedules/{id}/delete")]
        [Authorize(Roles = "Admin")] // Restrict delete requests to users with the Admin role
        public IActionResult ProcessDeleteRequestById(int id)
        {
            var schedule = _clinicScheduleDbContext.Schedules.Find(id);
            if (schedule == null)
                return NotFound();

            _clinicScheduleDbContext.Schedules.Remove(schedule);
            _clinicScheduleDbContext.SaveChanges();

            TempData["LastActionMessage"] = $"The schedule \"{schedule.Name}\" was deleted.";

            return RedirectToAction("GetAllSchedules", "Schedule");
        }

        [HttpPost("/schedules/{id}/add-clinician")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddClinician(int id, ScheduleDetailsViewModel model)
        {
            if (model.NewClinician == null)
            {
                TempData["LastActionMessage"] = "Invalid clinician data provided.";
                return await GetScheduleById(id);
            }

            // Check for duplicate professional registration number
            var existingClinician = _clinicScheduleDbContext.Clinicians
                .FirstOrDefault(c => c.ProfessionalRegistrationNumber == model.NewClinician.ProfessionalRegistrationNumber);
            if (existingClinician != null)
            {
                TempData["LastActionMessage"] = "A clinician with this professional registration number already exists.";
                return await GetScheduleById(id);
            }

            if (ModelState.IsValid)
            {
                model.NewClinician.ScheduleId = id;
                _clinicScheduleDbContext.Clinicians.Add(model.NewClinician);
                _clinicScheduleDbContext.SaveChanges();
                TempData["LastActionMessage"] = $"Clinician {model.NewClinician.FullName} was added successfully.";
                return RedirectToAction("GetScheduleById", new { id });
            }
            
            // If invalid, show specific validation errors
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            TempData["LastActionMessage"] = $"Please correct the following errors: {string.Join(", ", errors)}";
            return await GetScheduleById(id);
        }

        [HttpPost("/schedules/{id}/add-appointment")]
        public async Task<IActionResult> AddAppointment(int id, ScheduleDetailsViewModel form)
        {
            // Validate required fields
            if (form.NewAppointment == null || string.IsNullOrWhiteSpace(form.NewAppointment.PatientName))
            {
                TempData["LastActionMessage"] = "Please provide patient name.";
                return await GetScheduleById(id);
            }

            if (!form.NewAppointment.AppointmentDate.HasValue || string.IsNullOrWhiteSpace(form.NewAppointmentTime) || form.SelectedClinicianIdForAppointment == null)
            {
                TempData["LastActionMessage"] = "Please provide date, time and clinician.";
                return await GetScheduleById(id);
            }

            if (!TimeSpan.TryParseExact(form.NewAppointmentTime, "hh\\:mm", null, out var tod))
            {
                TempData["LastActionMessage"] = "Time must be in HH:mm format.";
                return await GetScheduleById(id);
            }

            var apptDateTime = form.NewAppointment.AppointmentDate.Value.Date + tod;
            if (apptDateTime < DateTime.Now)
            {
                TempData["LastActionMessage"] = "Appointment cannot be in the past.";
                return await GetScheduleById(id);
            }

            var clinicianId = form.SelectedClinicianIdForAppointment.Value;

            // Check if clinician exists
            var clinician = _clinicScheduleDbContext.Clinicians.FirstOrDefault(c => c.ClinicianId == clinicianId);
            if (clinician == null)
            {
                TempData["LastActionMessage"] = "Selected clinician not found.";
                return await GetScheduleById(id);
            }

            // Must be within availability
            var slot = _clinicScheduleDbContext.ClinicianAvailabilities
                .FirstOrDefault(a => a.ClinicianId == clinicianId && !a.IsBooked && apptDateTime >= a.StartDateTime && apptDateTime < a.EndDateTime);
            if (slot == null)
            {
                TempData["LastActionMessage"] = "Selected time is not within any available slot for this clinician.";
                return await GetScheduleById(id);
            }

            // Overlap prevention using DateDiffMinute
            var overlapExists = _clinicScheduleDbContext.Appointments.Any(a => a.ClinicianId == clinicianId
                && a.AppointmentDate != null
                && Math.Abs(EF.Functions.DateDiffMinute(a.AppointmentDate.Value, apptDateTime)) < 30);
            if (overlapExists)
            {
                TempData["LastActionMessage"] = "Selected clinician already has an overlapping appointment.";
                return await GetScheduleById(id);
            }

            var newAppointment = new Appointment
            {
                AppointmentId = 0,
                ScheduleId = id,
                AppointmentDate = apptDateTime,
                PatientName = form.NewAppointment.PatientName,
                AppointmentType = form.NewAppointment.AppointmentType,
                ClinicianId = clinicianId
            };
            _clinicScheduleDbContext.Appointments.Add(newAppointment);

            // Mark slot booked
            slot.IsBooked = true;
            _clinicScheduleDbContext.Update(slot);

            _clinicScheduleDbContext.SaveChanges();
            TempData["LastActionMessage"] = $"Appointment for {form.NewAppointment.PatientName} was booked successfully.";
            return RedirectToAction("GetScheduleById", new { id });
        }

        [HttpPost("/schedules/{id}/add-availability")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddAvailability(int id, ScheduleDetailsViewModel form)
        {
            if (form.NewAvailabilityClinicianId == null || form.NewAvailabilityDate == null
                || string.IsNullOrWhiteSpace(form.NewAvailabilityStartTime) || string.IsNullOrWhiteSpace(form.NewAvailabilityEndTime))
            {
                TempData["LastActionMessage"] = "Please fill clinician, date, start and end time.";
                return await GetScheduleById(id);
            }

            if (!TimeSpan.TryParseExact(form.NewAvailabilityStartTime, "hh\\:mm", null, out var start) ||
                !TimeSpan.TryParseExact(form.NewAvailabilityEndTime, "hh\\:mm", null, out var end))
            {
                TempData["LastActionMessage"] = "Times must be in HH:mm format.";
                return await GetScheduleById(id);
            }

            var startDt = form.NewAvailabilityDate.Value.Date + start;
            var endDt = form.NewAvailabilityDate.Value.Date + end;
            if (endDt <= startDt)
            {
                TempData["LastActionMessage"] = "End time must be after start time.";
                return await GetScheduleById(id);
            }

            var overlaps = _clinicScheduleDbContext.ClinicianAvailabilities.Any(a => a.ClinicianId == form.NewAvailabilityClinicianId &&
                ((startDt >= a.StartDateTime && startDt < a.EndDateTime) ||
                 (endDt > a.StartDateTime && endDt <= a.EndDateTime) ||
                 (startDt <= a.StartDateTime && endDt >= a.EndDateTime)));
            if (overlaps)
            {
                TempData["LastActionMessage"] = "Availability overlaps existing slot.";
                return await GetScheduleById(id);
            }

            var availability = new ClinicianAvailability
            {
                ClinicianId = form.NewAvailabilityClinicianId.Value,
                StartDateTime = startDt,
                EndDateTime = endDt,
                IsBooked = false
            };
            _clinicScheduleDbContext.ClinicianAvailabilities.Add(availability);
            _clinicScheduleDbContext.SaveChanges();
            TempData["LastActionMessage"] = "Availability slot added successfully.";
            return RedirectToAction("GetScheduleById", new { id });
        }

        [HttpPost("/schedules/{id}/appointments/{appointmentId}/cancel")]
        [Authorize(Roles = "Admin")]
        public IActionResult CancelAppointment(int id, int appointmentId)
        {
            var appt = _clinicScheduleDbContext.Appointments.FirstOrDefault(a => a.AppointmentId == appointmentId && a.ScheduleId == id);
            if (appt == null) 
            {
                TempData["LastActionMessage"] = "Appointment not found.";
                return RedirectToAction("GetScheduleById", new { id });
            }

            // Mark availability slot as unbooked
            var slot = _clinicScheduleDbContext.ClinicianAvailabilities
                .FirstOrDefault(a => a.ClinicianId == appt.ClinicianId && 
                           a.StartDateTime <= appt.AppointmentDate && 
                           a.EndDateTime > appt.AppointmentDate);
            if (slot != null)
            {
                slot.IsBooked = false;
                _clinicScheduleDbContext.Update(slot);
            }

            _clinicScheduleDbContext.Appointments.Remove(appt);
            _clinicScheduleDbContext.SaveChanges();
            TempData["LastActionMessage"] = $"Appointment for {appt.PatientName} was cancelled successfully.";
            return RedirectToAction("GetScheduleById", new { id });
        }

        [HttpGet("/schedules/{id}/available-times")]
        public IActionResult GetAvailableTimes(int id, int clinicianId, DateTime date)
        {
            var availableSlots = _clinicScheduleDbContext.ClinicianAvailabilities
                .Where(a => a.ClinicianId == clinicianId && 
                           a.StartDateTime.Date == date.Date && 
                           !a.IsBooked)
                .OrderBy(a => a.StartDateTime)
                .ToList();

            var availableTimes = new List<string>();
            foreach (var slot in availableSlots)
            {
                var current = slot.StartDateTime;
                while (current < slot.EndDateTime)
                {
                    // Check for overlapping appointments
                    var hasOverlap = _clinicScheduleDbContext.Appointments.Any(appt => 
                        appt.ClinicianId == clinicianId &&
                        appt.AppointmentDate != null &&
                        Math.Abs(EF.Functions.DateDiffMinute(appt.AppointmentDate.Value, current)) < 30);
                    
                    if (!hasOverlap)
                    {
                        availableTimes.Add(current.ToString("HH:mm"));
                    }
                    current = current.AddMinutes(30);
                }
            }

            return Json(availableTimes);
        }
    }
}
