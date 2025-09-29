using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ClinicWPF.DataAccess;
using Clinic.Entities;

namespace ClinicWPF.ViewModels
{
    public class ScheduleDetailsViewModel : INotifyPropertyChanged
    {
        private readonly ClinicScheduleDbContext _context;
        private Schedule? _schedule;
        private Clinician _newClinician;
        private Appointment _newAppointment;
        private int _inPersonCount;
        private int _phoneCount;
        private int _videoCount;
        private string _statusMessage = "";

        public ScheduleDetailsViewModel(ClinicScheduleDbContext context)
        {
            _context = context;
            _newClinician = new Clinician();
            _newAppointment = new Appointment();
            
            AddClinicianCommand = new RelayCommand(AddClinician, CanAddClinician);
            AddAppointmentCommand = new RelayCommand(AddAppointment, CanAddAppointment);
            DeleteClinicianCommand = new RelayCommand(DeleteClinician, CanDeleteClinician);
            DeleteAppointmentCommand = new RelayCommand(DeleteAppointment, CanDeleteAppointment);
        }

        public Schedule? Schedule
        {
            get => _schedule;
            set
            {
                _schedule = value;
                OnPropertyChanged();
                UpdateCounts();
            }
        }

        public Clinician NewClinician
        {
            get => _newClinician;
            set
            {
                _newClinician = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public Appointment NewAppointment
        {
            get => _newAppointment;
            set
            {
                _newAppointment = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public int InPersonCount
        {
            get => _inPersonCount;
            set
            {
                _inPersonCount = value;
                OnPropertyChanged();
            }
        }

        public int PhoneCount
        {
            get => _phoneCount;
            set
            {
                _phoneCount = value;
                OnPropertyChanged();
            }
        }

        public int VideoCount
        {
            get => _videoCount;
            set
            {
                _videoCount = value;
                OnPropertyChanged();
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddClinicianCommand { get; }
        public ICommand AddAppointmentCommand { get; }
        public ICommand DeleteClinicianCommand { get; }
        public ICommand DeleteAppointmentCommand { get; }

        public async void LoadSchedule(int scheduleId)
        {
            try
            {
                StatusMessage = "Loading schedule...";
                var schedule = await _context.Schedules
                    .Include(s => s.Clinicians)
                    .Include(s => s.Appointments)
                    .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);

                if (schedule != null)
                {
                    Schedule = schedule;
                    NewClinician = new Clinician { ScheduleId = scheduleId };
                    NewAppointment = new Appointment { ScheduleId = scheduleId };
                    UpdateCounts();
                    StatusMessage = $"Loaded schedule: {schedule.Name}";
                }
                else
                {
                    StatusMessage = "Schedule not found";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading schedule: {ex.Message}";
            }
        }

        private void UpdateCounts()
        {
            if (Schedule?.Appointments != null)
            {
                InPersonCount = Schedule.Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.InPerson);
                PhoneCount = Schedule.Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.Phone);
                VideoCount = Schedule.Appointments.Count(a => a.AppointmentType == AppointmentTypeOptions.Video);
            }
        }

        private void AddClinician()
        {
            if (Schedule != null && !string.IsNullOrWhiteSpace(NewClinician.FirstName) && 
                !string.IsNullOrWhiteSpace(NewClinician.LastName) && 
                !string.IsNullOrWhiteSpace(NewClinician.ProfessionalRegistrationNumber))
            {
                try
                {
                    NewClinician.ScheduleId = Schedule.ScheduleId;
                    _context.Clinicians.Add(NewClinician);
                    _context.SaveChanges();
                    
                    // Refresh the schedule
                    LoadSchedule(Schedule.ScheduleId);
                    StatusMessage = $"Added clinician: {NewClinician.FullName}";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Error adding clinician: {ex.Message}";
                }
            }
        }

        private bool CanAddClinician()
        {
            return Schedule != null && 
                   !string.IsNullOrWhiteSpace(NewClinician.FirstName) && 
                   !string.IsNullOrWhiteSpace(NewClinician.LastName) && 
                   !string.IsNullOrWhiteSpace(NewClinician.ProfessionalRegistrationNumber);
        }

        private void AddAppointment()
        {
            if (Schedule != null && !string.IsNullOrWhiteSpace(NewAppointment.PatientName))
            {
                try
                {
                    NewAppointment.ScheduleId = Schedule.ScheduleId;
                    NewAppointment.AppointmentId = 0; // Let database auto-generate
                    _context.Appointments.Add(NewAppointment);
                    _context.SaveChanges();
                    
                    // Refresh the schedule
                    LoadSchedule(Schedule.ScheduleId);
                    StatusMessage = $"Added appointment for: {NewAppointment.PatientName}";
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Error adding appointment: {ex.Message}";
                }
            }
        }

        private bool CanAddAppointment()
        {
            return Schedule != null && !string.IsNullOrWhiteSpace(NewAppointment.PatientName);
        }

        private void DeleteClinician()
        {
            // This would be implemented with a selected clinician
            StatusMessage = "Delete clinician functionality to be implemented";
        }

        private bool CanDeleteClinician() => false; // To be implemented

        private void DeleteAppointment()
        {
            // This would be implemented with a selected appointment
            StatusMessage = "Delete appointment functionality to be implemented";
        }

        private bool CanDeleteAppointment() => false; // To be implemented

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 