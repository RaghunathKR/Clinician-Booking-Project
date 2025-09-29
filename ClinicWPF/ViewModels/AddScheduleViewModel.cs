using System.Windows.Input;
using ClinicApp.DataAccess;
using Clinic.Entities;
using System.Windows;

namespace ClinicWPF.ViewModels
{
    public class AddScheduleViewModel : BaseViewModel
    {
        private readonly ClinicScheduleDbContext _context;
        private Schedule _newSchedule = new();
        private string _statusMessage = "";

        public AddScheduleViewModel(ClinicScheduleDbContext context)
        {
            _context = context;
            
            SaveScheduleCommand = new RelayCommand(async () => await SaveSchedule());
            CancelCommand = new RelayCommand(() => Cancel());
        }

        public Schedule NewSchedule
        {
            get => _newSchedule;
            set => SetProperty(ref _newSchedule, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand SaveScheduleCommand { get; }
        public ICommand CancelCommand { get; }

        private async Task SaveSchedule()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewSchedule.Name))
                {
                    StatusMessage = "Schedule name is required.";
                    return;
                }

                NewSchedule.DateCreated = DateTime.Now;
                _context.Schedules.Add(NewSchedule);
                await _context.SaveChangesAsync();

                StatusMessage = $"Schedule '{NewSchedule.Name}' was added successfully.";
                
                // Navigate back to schedule list
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
                {
                    mainViewModel.ShowScheduleListCommand.Execute(null);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error saving schedule: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Error saving schedule: {ex.Message}");
            }
        }

        private void Cancel()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.ShowScheduleListCommand.Execute(null);
            }
        }
    }
} 