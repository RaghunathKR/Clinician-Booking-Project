using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ClinicApp.DataAccess;
using Clinic.Entities;
using ClinicApp.Models;
using System.Windows;
using System.Text.RegularExpressions;
using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ClinicApp.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ClinicApp.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ClinicApp.Entities;

namespace ClinicWPF.ViewModels
{
    public class ScheduleDetailsViewModel : BaseViewModel
    {
        private readonly ClinicScheduleDbContext _context;
        private static readonly TimeSpan AppointmentDuration = TimeSpan.FromMinutes(30);
        private Schedule? _schedule;
        private Clinician _newClinician = new() { ClinicianId = 0 };
        private Appointment _newAppointment = new() { AppointmentId = 0 };
        private ObservableCollection<Clinician> _clinicians = new();
        private ObservableCollection<Appointment> _appointments = new();
        private ObservableCollection<ClinicianAvailability> _availabilitySlots = new();
        private int _inPersonCount;
        private int _phoneCount;
        private int _videoCount;
        private string _newAppointmentTime = ""; // HH:mm
        private int? _newAvailabilityClinicianId;
        private DateTime? _newAvailabilityDate = DateTime.Today;
        private string _newAvailabilityStartTime = "09:00";
        private string _newAvailabilityEndTime = "09:30";
        private bool _isAdmin;

        public ScheduleDetailsViewModel(ClinicScheduleDbContext context)
        {
            _context = context;

            AddClinicianCommand = new RelayCommand(async () => await AddClinician());
            AddAppointmentCommand = new RelayCommand(async () => await AddAppointment());
            BackToListCommand = new RelayCommand(() => BackToList());
            DeleteScheduleCommand = new RelayCommand(async () => await DeleteSchedule());
            AddAvailabilityCommand = new RelayCommand(async () => await AddAvailability());
            CancelAppointmentCommand = new RelayCommandParam<Appointment>(async appt => await CancelAppointment(appt), appt => appt != null);
        }

        private async Task RefreshAvailableTimesAsync()
        {
            try
            {
                AvailableTimes.Clear();
                if (SelectedClinicianIdForAppointment == null || SelectedAppointmentDate == null)
                {
                    return;
                }

                var startOfDay = SelectedAppointmentDate.Value.Date;
                var endOfDay = startOfDay.AddDays(1);

                var existingAppointments = await _context.Appointments
                    .Where(a => a.ClinicianId == SelectedClinicianIdForAppointment
                                && a.AppointmentDate != null
                                && a.AppointmentDate >= startOfDay
                                && a.AppointmentDate < endOfDay)
                    .Select(a => a.AppointmentDate!.Value)
                    .ToListAsync();

                var slots = await _context.Set<ClinicianAvailability>()
                    .Where(a => a.ClinicianId == SelectedClinicianIdForAppointment
                                && !a.IsBooked
                                && a.StartDateTime < endOfDay
                                && a.EndDateTime > startOfDay)
                    .OrderBy(a => a.StartDateTime)
                    .ToListAsync();

                foreach (var s in slots)
                {
                    var t = s.StartDateTime;
                    while (t < s.EndDateTime)
                    {
                        if (t.Date == startOfDay)
                        {
                            var ts = t.ToString("HH:mm");
                            bool overlapsExisting = existingAppointments.Any(apStart =>
                                apStart < t + AppointmentDuration &&
                                apStart.Add(AppointmentDuration) > t);

                            if (!overlapsExisting && !AvailableTimes.Contains(ts))
                            {
                                AvailableTimes.Add(ts);
                            }
                        }
                        t = t.AddMinutes(AppointmentDuration.TotalMinutes);
                    }
                }

                if (AvailableTimes.Count > 0 && (string.IsNullOrWhiteSpace(NewAppointmentTime) || !AvailableTimes.Contains(NewAppointmentTime)))
                {
                    NewAppointmentTime = AvailableTimes[0];
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error refreshing times: {ex.Message}");
            }
        }

        public Schedule? Schedule
        {
            get => _schedule;
            set => SetProperty(ref _schedule, value);
        }

        public Clinician NewClinician
        {
            get => _newClinician;
            set => SetProperty(ref _newClinician, value);
        }

        public Appointment NewAppointment
        {
            get => _newAppointment;
            set => SetProperty(ref _newAppointment, value);
        }

        public ObservableCollection<Clinician> Clinicians
        {
            get => _clinicians;
            set => SetProperty(ref _clinicians, value);
        }

        public ObservableCollection<Appointment> Appointments
        {
            get => _appointments;
            set => SetProperty(ref _appointments, value);
        }

        public ObservableCollection<ClinicianAvailability> AvailabilitySlots
        {
            get => _availabilitySlots;
            set => SetProperty(ref _availabilitySlots, value);
        }

        public int InPersonCount
        {
            get => _inPersonCount;
            set => SetProperty(ref _inPersonCount, value);
        }

        public int PhoneCount
        {
            get => _phoneCount;
            set => SetProperty(ref _phoneCount, value);
        }

        public int VideoCount
        {
            get => _videoCount;
            set => SetProperty(ref _videoCount, value);
        }

        public string NewAppointmentTime
        {
            get => _newAppointmentTime;
            set => SetProperty(ref _newAppointmentTime, value);
        }
        private int? _selectedClinicianIdForAppointment;
        private DateTime? _selectedAppointmentDate;
        private ObservableCollection<string> _availableTimes = new();

        public int? SelectedClinicianIdForAppointment
        {
            get => _selectedClinicianIdForAppointment;
            set
            {
                if (SetProperty(ref _selectedClinicianIdForAppointment, value))
                {
                    _ = RefreshAvailableTimesAsync();
                }
            }
        }

        public DateTime? SelectedAppointmentDate
        {
            get => _selectedAppointmentDate;
            set
            {
                if (SetProperty(ref _selectedAppointmentDate, value))
                {
                    _ = RefreshAvailableTimesAsync();
                }
            }
        }

        public ObservableCollection<string> AvailableTimes
        {
            get => _availableTimes;
            set => SetProperty(ref _availableTimes, value);
        }

        public int? NewAvailabilityClinicianId
        {
            get => _newAvailabilityClinicianId;
            set => SetProperty(ref _newAvailabilityClinicianId, value);
        }

        public DateTime? NewAvailabilityDate
        {
            get => _newAvailabilityDate;
            set => SetProperty(ref _newAvailabilityDate, value);
        }

        public string NewAvailabilityStartTime
        {
            get => _newAvailabilityStartTime;
            set => SetProperty(ref _newAvailabilityStartTime, value);
        }

        public string NewAvailabilityEndTime
        {
            get => _newAvailabilityEndTime;
            set => SetProperty(ref _newAvailabilityEndTime, value);
        }

        public bool IsAdmin
        {
            get => _isAdmin;
            private set => SetProperty(ref _isAdmin, value);
        }

        public ICommand AddClinicianCommand { get; }
        public ICommand AddAppointmentCommand { get; }
        public ICommand BackToListCommand { get; }
        public ICommand DeleteScheduleCommand { get; }
        public ICommand AddAvailabilityCommand { get; }
        public ICommand CancelAppointmentCommand { get; private set; }

        public async Task LoadSchedule(int scheduleId)
        {
            try
            {
                var schedule = await _context.Schedules
                    .Include(s => s.Clinicians)
                    .Include(s => s.Appointments)
                        .ThenInclude(a => a.Clinician)
                    .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);

                if (schedule != null)
                {
                    Schedule = schedule;
                    NewClinician = new Clinician { ScheduleId = scheduleId, ClinicianId = 0 };
                    NewAppointment = new Appointment { ScheduleId = scheduleId, AppointmentId = 0 };
                    // Default time: next nearest 30 minutes
                    var now = DateTime.Now;
                    var minutesToAdd = (30 - (now.Minute % 30)) % 30;
                    var defaultTime = now.AddMinutes(minutesToAdd);
                    NewAppointmentTime = defaultTime.ToString("HH:mm");

                    // Load clinicians and appointments
                    Clinicians.Clear();
                    Appointments.Clear();
                    AvailabilitySlots.Clear();

                    if (schedule.Clinicians != null)
                    {
                        foreach (var clinician in schedule.Clinicians)
                        {
                            Clinicians.Add(clinician);
                        }
                    }

                    if (schedule.Appointments != null)
                    {
                        foreach (var appointment in schedule.Appointments)
                        {
                            Appointments.Add(appointment);
                        }
                    }

                    // Load availability slots for clinicians in this schedule
                    var clinicianIds = Clinicians.Select(c => c.ClinicianId).ToList();
                    var slots = await _context.Set<ClinicianAvailability>()
                        .Include(a => a.Clinician)
                        .Where(a => clinicianIds.Contains(a.ClinicianId))
                        .OrderBy(a => a.StartDateTime)
                        .ToListAsync();
                    foreach (var s in slots)
                    {
                        AvailabilitySlots.Add(s);
                    }

                    // Calculate appointment type counts
                    InPersonCount = Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.InPerson);
                    PhoneCount = Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.Phone);
                    VideoCount = Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.Video);

                    // Initialize dropdown helpers
                    SelectedClinicianIdForAppointment = Clinicians.FirstOrDefault()?.ClinicianId;
                    SelectedAppointmentDate = DateTime.Today;
                    await RefreshAvailableTimesAsync();

                    // Refresh admin flag from current auth context
                    try
                    {
                        var services = ClinicWPF.App.Services;
                        var auth = services.GetRequiredService<ClinicWPF.Services.IAuthenticationService>();
                        if (auth.IsAuthenticated && auth.CurrentUser != null)
                        {
                            var userManager = services.GetRequiredService<UserManager<User>>();
                            IsAdmin = await userManager.IsInRoleAsync(auth.CurrentUser, "Admin");
                        }
                        else
                        {
                            IsAdmin = false;
                        }
                    }
                    catch { IsAdmin = false; }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading schedule: {ex.Message}");
            }
        }

        private async Task AddClinician()
        {
            try
            {
                if (Schedule == null) return;

                // Validate required fields
                if (string.IsNullOrWhiteSpace(NewClinician.FirstName) || 
                    string.IsNullOrWhiteSpace(NewClinician.LastName) ||
                    string.IsNullOrWhiteSpace(NewClinician.ProfessionalRegistrationNumber) ||
                    string.IsNullOrWhiteSpace(NewClinician.Availability))
                {
                    MessageBox.Show("Please fill in all required fields: First Name, Last Name, Professional Registration Number, and Availability.", 
                                  "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Format validations
                // Professional ID: ABC-123456
                if (!Regex.IsMatch(NewClinician.ProfessionalRegistrationNumber ?? string.Empty, @"^[A-Z]{3}-\d{6}$"))
                {
                    MessageBox.Show("Professional ID must be in the format ABC-123456 (3 uppercase letters, dash, 6 digits).", 
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Phone: 123-123-1234 (optional)
                if (!string.IsNullOrWhiteSpace(NewClinician.ContactNumber) &&
                    !Regex.IsMatch(NewClinician.ContactNumber!, @"^\d{3}-\d{3}-\d{4}$"))
                {
                    MessageBox.Show("Contact number must be in 123-123-1234 format.", 
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Email: simple validation (optional)
                if (!string.IsNullOrWhiteSpace(NewClinician.Email) &&
                    !Regex.IsMatch(NewClinician.Email!, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Email must be a valid address like name@example.com.", 
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                NewClinician.ScheduleId = Schedule.ScheduleId;
                NewClinician.ClinicianId = 0; // Let database auto-generate
                _context.Clinicians.Add(NewClinician);
                await _context.SaveChangesAsync();

                // Refresh the clinicians list
                await LoadSchedule(Schedule.ScheduleId);
                
                // Reset the form
                NewClinician = new Clinician { ScheduleId = Schedule.ScheduleId, ClinicianId = 0 };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding clinician: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"Error adding clinician: {ex.Message}");
            }
        }

        private bool IsWithinWorkingHours(string? workingHoursText, DateTime appointmentDateTime)
        {
            if (string.IsNullOrWhiteSpace(workingHoursText))
            {
                // If no working hours provided, allow
                return true;
            }

            // Very simple parser supporting patterns like:
            // "Mon-Fri 09:00-17:00, Sat 09:00-13:00" or "Mon,Wed,Fri 10:00-16:00"
            // This is intentionally basic and forgiving.
            var day = appointmentDateTime.DayOfWeek; // Sunday=0 ... Saturday=6
            var dayToken = day switch
            {
                DayOfWeek.Monday => "Mon",
                DayOfWeek.Tuesday => "Tue",
                DayOfWeek.Wednesday => "Wed",
                DayOfWeek.Thursday => "Thu",
                DayOfWeek.Friday => "Fri",
                DayOfWeek.Saturday => "Sat",
                _ => "Sun"
            };

            foreach (var segment in workingHoursText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                // Examples of segments:
                // "Mon-Fri 09:00-17:00"
                // "Sat 09:00-13:00"
                // "Mon,Wed,Fri 10:00-16:00"
                var parts = segment.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;

                var daysPart = parts[0];
                var timePart = parts[1];

                // Check day membership
                bool dayMatches = false;
                if (daysPart.Contains('-'))
                {
                    var range = daysPart.Split('-', StringSplitOptions.RemoveEmptyEntries);
                    if (range.Length == 2)
                    {
                        var order = new List<string> { "Sun","Mon","Tue","Wed","Thu","Fri","Sat" };
                        var startIdx = order.IndexOf(range[0]);
                        var endIdx = order.IndexOf(range[1]);
                        var currentIdx = order.IndexOf(dayToken);
                        if (startIdx >= 0 && endIdx >= 0 && currentIdx >= 0)
                        {
                            if (startIdx <= endIdx)
                            {
                                dayMatches = currentIdx >= startIdx && currentIdx <= endIdx;
                            }
                            else
                            {
                                // Wrap-around (e.g., Fri-Mon)
                                dayMatches = currentIdx >= startIdx || currentIdx <= endIdx;
                            }
                        }
                    }
                }
                else if (daysPart.Contains(','))
                {
                    var list = daysPart.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    dayMatches = list.Contains(dayToken);
                }
                else
                {
                    dayMatches = daysPart == dayToken;
                }

                if (!dayMatches) continue;

                // Parse time range
                var times = timePart.Split('-', StringSplitOptions.RemoveEmptyEntries);
                if (times.Length != 2) continue;
                if (!TimeSpan.TryParse(times[0], out var start)) continue;
                if (!TimeSpan.TryParse(times[1], out var end)) continue;

                var tod = appointmentDateTime.TimeOfDay;
                if (tod >= start && tod <= end)
                {
                    return true;
                }
            }

            return false;
        }

        private async Task AddAvailability()
        {
            try
            {
                if (Schedule == null) return;
                // Admin-only guard for adding availability
                try
                {
                    var services = ClinicWPF.App.Services;
                    var auth = services.GetRequiredService<ClinicWPF.Services.IAuthenticationService>();
                    if (!auth.IsAuthenticated || auth.CurrentUser == null)
                    {
                        MessageBox.Show("You must be logged in to add availability.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var userManager = services.GetRequiredService<UserManager<User>>();
                    var isAdmin = await userManager.IsInRoleAsync(auth.CurrentUser, "Admin");
                    if (!isAdmin)
                    {
                        MessageBox.Show("Only admins can add availability.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                catch
                {
                    MessageBox.Show("Only admins can add availability.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (NewAvailabilityClinicianId == null || NewAvailabilityDate == null)
                {
                    MessageBox.Show("Please select clinician and date for availability.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!TimeSpan.TryParseExact(NewAvailabilityStartTime, "hh\\:mm", CultureInfo.InvariantCulture, out var start) ||
                    !TimeSpan.TryParseExact(NewAvailabilityEndTime, "hh\\:mm", CultureInfo.InvariantCulture, out var end))
                {
                    MessageBox.Show("Please enter valid start/end time in HH:mm format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var startDt = NewAvailabilityDate.Value.Date + start;
                var endDt = NewAvailabilityDate.Value.Date + end;
                if (endDt <= startDt)
                {
                    MessageBox.Show("End time must be after start time.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ensure no overlap for same clinician
                bool overlaps = await _context.Set<ClinicianAvailability>()
                    .AnyAsync(a => a.ClinicianId == NewAvailabilityClinicianId &&
                                   ((startDt >= a.StartDateTime && startDt < a.EndDateTime) ||
                                    (endDt > a.StartDateTime && endDt <= a.EndDateTime) ||
                                    (startDt <= a.StartDateTime && endDt >= a.EndDateTime)));
                if (overlaps)
                {
                    MessageBox.Show("Availability overlaps with an existing slot.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var availability = new ClinicianAvailability
                {
                    ClinicianId = NewAvailabilityClinicianId.Value,
                    StartDateTime = startDt,
                    EndDateTime = endDt,
                    IsBooked = false
                };
                _context.Add(availability);
                await _context.SaveChangesAsync();

                await LoadSchedule(Schedule.ScheduleId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding availability: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AddAppointment()
        {
            try
            {
                if (Schedule == null) return;

                // Validate required fields
                if (string.IsNullOrWhiteSpace(NewAppointment.PatientName) || 
                    SelectedAppointmentDate == null ||
                    string.IsNullOrWhiteSpace(NewAppointmentTime) ||
                    SelectedClinicianIdForAppointment == null)
                {
                    MessageBox.Show("Please fill in all required fields: Patient Name, Appointment Date & Time, and Clinician.", 
                                  "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Verify clinician exists and is part of this schedule
                var selectedClinician = Clinicians.FirstOrDefault(c => c.ClinicianId == SelectedClinicianIdForAppointment);
                if (selectedClinician == null)
                {
                    MessageBox.Show("Selected clinician is not available in this schedule.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Parse HH:mm (24-hour). Note the escaped colon for TimeSpan format and InvariantCulture
                if (!TimeSpan.TryParseExact(NewAppointmentTime, "hh\\:mm", CultureInfo.InvariantCulture, out var timeOfDay))
                {
                    MessageBox.Show("Time must be in HH:mm 24-hour format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var appointmentDateTime = SelectedAppointmentDate!.Value.Date + timeOfDay;

                // Prevent booking in past
                if (appointmentDateTime < DateTime.Now)
                {
                    MessageBox.Show("Appointment date cannot be in the past.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // It must match some open availability slot for this clinician
                var slot = await _context.Set<ClinicianAvailability>()
                    .FirstOrDefaultAsync(a => a.ClinicianId == selectedClinician.ClinicianId &&
                                              !a.IsBooked &&
                                              appointmentDateTime >= a.StartDateTime &&
                                              appointmentDateTime < a.EndDateTime);
                if (slot == null)
                {
                    MessageBox.Show("Selected time is not within any available slot for this clinician.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Prevent overlapping bookings within a 30-minute window using DateDiffMinute (translatable)
                var exists = await _context.Appointments.AnyAsync(a => a.ClinicianId == selectedClinician.ClinicianId
                    && a.AppointmentDate != null
                    && Math.Abs(EF.Functions.DateDiffMinute(a.AppointmentDate.Value, appointmentDateTime)) < 30);
                if (exists)
                {
                    MessageBox.Show("Selected clinician already has an overlapping appointment.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // finalize
                NewAppointment.ScheduleId = Schedule.ScheduleId;
                NewAppointment.AppointmentDate = appointmentDateTime;
                NewAppointment.ClinicianId = SelectedClinicianIdForAppointment;
                NewAppointment.AppointmentId = 0; // Let database auto-generate
                _context.Appointments.Add(NewAppointment);

                // Mark slot as booked
                slot.IsBooked = true;
                _context.Update(slot);

                await _context.SaveChangesAsync();

                // Refresh the appointments list
                await LoadSchedule(Schedule.ScheduleId);
                
                // Reset the form
                NewAppointment = new Appointment { ScheduleId = Schedule.ScheduleId, AppointmentId = 0 };
                var now2 = DateTime.Now;
                var add = (30 - (now2.Minute % 30)) % 30;
                var def = now2.AddMinutes(add);
                NewAppointmentTime = def.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding appointment: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                System.Diagnostics.Debug.WriteLine($"Error adding appointment: {ex.Message}");
            }
        }

        private async Task CancelAppointment(Appointment? appt)
        {
            try
            {
                if (Schedule == null || appt == null) return;

                var services = ClinicWPF.App.Services;
                var auth = services.GetRequiredService<ClinicWPF.Services.IAuthenticationService>();
                if (!auth.IsAuthenticated || auth.CurrentUser == null)
                {
                    MessageBox.Show("You must be logged in to cancel appointments.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var userManager = services.GetRequiredService<UserManager<User>>();
                var isAdmin = await userManager.IsInRoleAsync(auth.CurrentUser, "Admin");
                if (!isAdmin)
                {
                    MessageBox.Show("Only admins can cancel appointments.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var confirm = MessageBox.Show("Cancel this appointment?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                var entity = await _context.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == appt.AppointmentId);
                if (entity != null)
                {
                    _context.Appointments.Remove(entity);
                    await _context.SaveChangesAsync();
                    await LoadSchedule(Schedule.ScheduleId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error canceling appointment: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackToList()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.ShowScheduleListCommand.Execute(null);
            }
        }

        private async Task DeleteSchedule()
        {
            try
            {
                if (Schedule == null) return;

                // Admin-only guard
                var services = ClinicWPF.App.Services;
                var authService = services.GetRequiredService<ClinicWPF.Services.IAuthenticationService>();
                if (!authService.IsAuthenticated || authService.CurrentUser == null)
                {
                    MessageBox.Show("You must be logged in to delete schedules.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var userManager = services.GetRequiredService<UserManager<User>>();
                var isAdmin = await userManager.IsInRoleAsync(authService.CurrentUser, "Admin");
                if (!isAdmin)
                {
                    MessageBox.Show("Only admins can delete schedules.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to delete the schedule '{Schedule.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes )
                {
                    _context.Schedules.Remove(Schedule);
                    await _context.SaveChangesAsync();
                    BackToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting schedule: {ex.Message}");
            }
        }
    }
} 