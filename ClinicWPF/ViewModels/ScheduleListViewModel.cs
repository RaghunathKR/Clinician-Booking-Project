using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using ClinicApp.DataAccess;
using Clinic.Entities;
using ClinicWPF.Views;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicWPF.ViewModels
{
    public class ScheduleListViewModel : BaseViewModel
    {
        private readonly ClinicScheduleDbContext _context;
        private readonly IServiceProvider _serviceProvider;
        private ObservableCollection<Schedule> _schedules = new();
        private Schedule? _selectedSchedule;
        private string _searchText = "";

        public ScheduleListViewModel(ClinicScheduleDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
            
            LoadSchedulesCommand = new RelayCommand(async () => await LoadSchedules());
            ViewScheduleCommand = new RelayCommand(() => ViewSelectedSchedule(), () => SelectedSchedule != null);
            AddNewScheduleCommand = new RelayCommand(() => AddNewSchedule());
            RefreshCommand = new RelayCommand(async () => await LoadSchedules());
            
            // Load schedules on initialization
            _ = LoadSchedules();
        }

        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set => SetProperty(ref _schedules, value);
        }

        public Schedule? SelectedSchedule
        {
            get => _selectedSchedule;
            set
            {
                SetProperty(ref _selectedSchedule, value);
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                _ = LoadSchedules();
            }
        }

        public ICommand LoadSchedulesCommand { get; }
        public ICommand ViewScheduleCommand { get; }
        public ICommand AddNewScheduleCommand { get; }
        public ICommand RefreshCommand { get; }

        private async Task LoadSchedules()
        {
            try
            {
                // Test database connection first
                var canConnect = await _context.Database.CanConnectAsync();
                System.Diagnostics.Debug.WriteLine($"Database connection test: {canConnect}");
                
                if (!canConnect)
                {
                    System.Diagnostics.Debug.WriteLine("Cannot connect to database!");
                    return;
                }

                var query = _context.Schedules
                    .Include(s => s.Clinicians)
                    .Include(s => s.Appointments)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    query = query.Where(s => s.Name != null && s.Name.Contains(SearchText));
                }

                var schedules = await query
                    .OrderByDescending(s => s.DateCreated)
                    .ToListAsync();

                System.Diagnostics.Debug.WriteLine($"Found {schedules.Count} schedules in database");

                Schedules.Clear();
                foreach (var schedule in schedules)
                {
                    Schedules.Add(schedule);
                }
            }
            catch (Exception ex)
            {
                // In a real application, you'd want proper error handling/logging
                System.Diagnostics.Debug.WriteLine($"Error loading schedules: {ex.Message}");
                MessageBox.Show($"Error loading schedules: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewSelectedSchedule()
        {
            if (SelectedSchedule == null) return;

            var viewModel = _serviceProvider.GetRequiredService<ScheduleDetailsViewModel>();
            viewModel.LoadSchedule(SelectedSchedule.ScheduleId);
            
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.CurrentView = new ScheduleDetailsView { DataContext = viewModel };
                mainViewModel.StatusMessage = $"Viewing schedule: {SelectedSchedule.Name}";
            }
        }

        private void AddNewSchedule()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.ShowAddScheduleCommand.Execute(null);
            }
        }
    }
} 