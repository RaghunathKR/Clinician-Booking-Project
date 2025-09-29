using ClinicApp.Entities;

namespace ClinicWPF.Services
{
    public interface IAuthenticationService
    {
        bool IsAuthenticated { get; }
        User? CurrentUser { get; }
        event EventHandler? AuthenticationStateChanged;
        
        Task<bool> LoginAsync(string email, string password);
        Task<bool> RegisterAsync(string email, string password, string confirmPassword);
        void Logout();
    }
}




