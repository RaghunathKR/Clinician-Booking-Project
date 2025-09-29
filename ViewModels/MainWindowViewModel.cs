using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ClinicWPF.Views;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicWPF.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly IServiceProvider _serviceProvider;
        private object _currentView;
        private string _statusMessage = "Ready";

        public MainWindowViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            NavigateToSchedulesCommand = new RelayCommand(NavigateToSchedules);
            NavigateToHomeCommand = new RelayCommand(NavigateToHome);
            
            // Start with home view
            NavigateToHome();
        }

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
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

        public ICommand NavigateToSchedulesCommand { get; }
        public ICommand NavigateToHomeCommand { get; }

        private void NavigateToSchedules()
        {
            var scheduleListView = _serviceProvider.GetService<ScheduleListView>();
            CurrentView = scheduleListView;
            StatusMessage = "Viewing Schedules";
        }

        private void NavigateToHome()
        {
            // Create a simple home view
            CurrentView = new HomeView();
            StatusMessage = "Home";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Simple RelayCommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();
    }
} 