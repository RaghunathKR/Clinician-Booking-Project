using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using ClinicWPF.Views;
using ClinicWPF.Services;
using System.Windows;

namespace ClinicWPF.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAuthenticationService _authenticationService;
        private object? _currentView;
        private string _statusMessage = "";

        public MainWindowViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _authenticationService = serviceProvider.GetRequiredService<IAuthenticationService>();
            
            // Subscribe to authentication state changes
            _authenticationService.AuthenticationStateChanged += OnAuthenticationStateChanged;
            
            // Initialize commands
            ShowScheduleListCommand = new RelayCommand(() => ShowScheduleList(), () => _authenticationService.IsAuthenticated);
            ShowAddScheduleCommand = new RelayCommand(() => ShowAddSchedule(), () => _authenticationService.IsAuthenticated);
            ShowLoginCommand = new RelayCommand(() => ShowLogin(), () => !_authenticationService.IsAuthenticated);
            ShowRegisterCommand = new RelayCommand(() => ShowRegister(), () => !_authenticationService.IsAuthenticated);
            LogoutCommand = new RelayCommand(() => Logout(), () => _authenticationService.IsAuthenticated);
            ExitCommand = new RelayCommand(() => Application.Current.Shutdown());
            
            // Start with login view
            ShowLogin();
        }

        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand ShowScheduleListCommand { get; }
        public ICommand ShowAddScheduleCommand { get; }
        public ICommand ShowLoginCommand { get; }
        public ICommand ShowRegisterCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ExitCommand { get; }

        private void ShowScheduleList()
        {
            var viewModel = _serviceProvider.GetRequiredService<ScheduleListViewModel>();
            CurrentView = new ScheduleListView { DataContext = viewModel };
            StatusMessage = "Viewing all schedules";
        }

        private void ShowAddSchedule()
        {
            var viewModel = _serviceProvider.GetRequiredService<AddScheduleViewModel>();
            CurrentView = new AddScheduleView { DataContext = viewModel };
            StatusMessage = "Adding new schedule";
        }

        private void ShowLogin()
        {
            var viewModel = _serviceProvider.GetRequiredService<LoginViewModel>();
            CurrentView = new LoginView { DataContext = viewModel };
            StatusMessage = "Please log in";
        }

        private void ShowRegister()
        {
            var viewModel = _serviceProvider.GetRequiredService<RegisterViewModel>();
            CurrentView = new RegisterView { DataContext = viewModel };
            StatusMessage = "Create a new account";
        }

        private void OnAuthenticationStateChanged(object? sender, EventArgs e)
        {
            // Refresh command states
            CommandManager.InvalidateRequerySuggested();
            
            // If user logged out, show login view
            if (!_authenticationService.IsAuthenticated)
            {
                ShowLogin();
                StatusMessage = "Logged out";
            }
            else
            {
                // If user logged in, show schedule list
                ShowScheduleList();
                StatusMessage = $"Welcome, {_authenticationService.CurrentUser?.Email}!";
            }
        }

        private void Logout()
        {
            _authenticationService.Logout();
        }
    }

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