using System.Windows.Input;
using Microsoft.AspNetCore.Identity;
using ClinicApp.Entities;
using ClinicWPF.Services;
using System.Windows;

namespace ClinicWPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authenticationService;
        private string _email = "";
        private string _password = "";
        private string _statusMessage = "";

        public LoginViewModel(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
            
            LoginCommand = new RelayCommand(async () => await Login());
            RegisterCommand = new RelayCommand(() => ShowRegister());
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RegisterCommand { get; }

        private async Task Login()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    StatusMessage = "Email and password are required.";
                    return;
                }

                var success = await _authenticationService.LoginAsync(Email, Password);
                
                if (success)
                {
                    StatusMessage = "Login successful!";
                }
                else
                {
                    StatusMessage = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Login error: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
            }
        }

        private void ShowRegister()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.ShowRegisterCommand.Execute(null);
            }
        }
    }
} 