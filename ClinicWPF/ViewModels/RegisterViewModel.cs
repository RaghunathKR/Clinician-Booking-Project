using System.Windows.Input;
using Microsoft.AspNetCore.Identity;
using ClinicApp.Entities;
using ClinicWPF.Services;
using System.Windows;

namespace ClinicWPF.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authenticationService;
        private string _email = "";
        private string _username = "";
        private string _password = "";
        private string _confirmPassword = "";
        private string _statusMessage = "";

        public RegisterViewModel(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
            
            RegisterCommand = new RelayCommand(async () => await Register());
            BackToLoginCommand = new RelayCommand(() => BackToLogin());
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ICommand RegisterCommand { get; }
        public ICommand BackToLoginCommand { get; }

        private async Task Register()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Username) || 
                    string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    StatusMessage = "All fields are required.";
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    StatusMessage = "Passwords do not match.";
                    return;
                }

                if (Password.Length < 6)
                {
                    StatusMessage = "Password must be at least 6 characters long.";
                    return;
                }

                var success = await _authenticationService.RegisterAsync(Email, Password, ConfirmPassword);
                
                if (success)
                {
                    StatusMessage = "Registration successful! You are now logged in.";
                    
                    // Clear form
                    Email = "";
                    Username = "";
                    Password = "";
                    ConfirmPassword = "";
                }
                else
                {
                    StatusMessage = "Registration failed. Email might already be in use.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Registration error: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Registration error: {ex.Message}");
            }
        }

        private void BackToLogin()
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow?.DataContext is MainWindowViewModel mainViewModel)
            {
                mainViewModel.ShowLoginCommand.Execute(null);
            }
        }
    }
} 