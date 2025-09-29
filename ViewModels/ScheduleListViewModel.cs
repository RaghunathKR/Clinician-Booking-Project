using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ClinicWPF.DataAccess;
using Clinic.Entities;
using ClinicWPF.Views;

namespace ClinicWPF.ViewModels
{
    public class ScheduleListViewModel : INotifyPropertyChanged
    {
        private readonly ClinicScheduleDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private ObservableCollection<Schedule> _schedules;
        private Schedule? _selectedSchedule;
        private string _statusMessage = "Loading schedules...";

        public ScheduleListViewModel(ClinicScheduleDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            
            AddScheduleCommand = new RelayCommand(AddSchedule);
            EditScheduleCommand = new RelayCommand(EditSchedule, CanEditSchedule);
            DeleteScheduleCommand = new RelayCommand(DeleteSchedule, CanDeleteSchedule);
            ViewScheduleCommand = new RelayCommand(ViewSchedule, CanViewSchedule);
            RefreshCommand = new RelayCommand(LoadSchedules);

            LoadSchedules();
        }

        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set
            {
                _schedules = value;
                OnPropertyChanged();
            }
        }

        public Schedule? SelectedSchedule
        {
            get => _selectedSchedule;
            set
            {
                _selectedSchedule = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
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

        public ICommand AddScheduleCommand { get; }
        public ICommand EditScheduleCommand { get; }
        public ICommand DeleteScheduleCommand { get; }
        public ICommand ViewScheduleCommand { get; }
        public ICommand RefreshCommand { get; }

        private async void LoadSchedules()
        {
            try
            {
                StatusMessage = "Loading schedules...";
                var schedules = await _context.Schedules
                    .Include(s => s.Clinicians)
                    .Include(s => s.Appointments)
                    .OrderByDescending(s => s.DateCreated)
                    .ToListAsync();

                Schedules = new ObservableCollection<Schedule>(schedules);
                StatusMessage = $"Loaded {schedules.Count} schedules";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error loading schedules: {ex.Message}";
            }
        }

        private void AddSchedule()
        {
            var newSchedule = new Schedule { Name = "New Schedule" };
            var addScheduleView = new AddScheduleView(newSchedule, _context, _serviceProvider);
            addScheduleView.ShowDialog();
            LoadSchedules();
        }

        private void EditSchedule()
        {
            if (SelectedSchedule != null)
            {
                var editScheduleView = new EditScheduleView(SelectedSchedule, _context, _serviceProvider);
                editScheduleView.ShowDialog();
                LoadSchedules();
            }
        }

        private bool CanEditSchedule() => SelectedSchedule != null;

        private void DeleteSchedule()
        {
            if (SelectedSchedule != null)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete the schedule '{SelectedSchedule.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Schedules.Remove(SelectedSchedule);
                        _context.SaveChanges();
                        StatusMessage = $"Schedule '{SelectedSchedule.Name}' was deleted.";
                        LoadSchedules();
                    }
                    catch (Exception ex)
                    {
                        StatusMessage = $"Error deleting schedule: {ex.Message}";
                    }
                }
            }
        }

        private bool CanDeleteSchedule() => SelectedSchedule != null;

        private void ViewSchedule()
        {
            if (SelectedSchedule != null)
            {
                var scheduleDetailsView = _serviceProvider.GetService<ScheduleDetailsView>();
                if (scheduleDetailsView?.DataContext is ScheduleDetailsViewModel viewModel)
                {
                    viewModel.LoadSchedule(SelectedSchedule.ScheduleId);
                }
                scheduleDetailsView?.ShowDialog();
            }
        }

        private bool CanViewSchedule() => SelectedSchedule != null;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
} 