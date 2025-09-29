using Microsoft.AspNetCore.Identity;
using ClinicApp.Entities;

namespace ClinicWPF.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private User? _currentUser;

        public AuthenticationService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public bool IsAuthenticated => _currentUser != null;
        public User? CurrentUser => _currentUser;

        public event EventHandler? AuthenticationStateChanged;

        public async Task<bool> LoginAsync(string email, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return false;
                }

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    return false;
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);
                
                if (result.Succeeded)
                {
                    _currentUser = user;
                    AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RegisterAsync(string email, string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return false;
                }

                if (password != confirmPassword)
                {
                    return false;
                }

                var existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                {
                    return false;
                }

                var user = new User
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, password);
                
                if (result.Succeeded)
                {
                    _currentUser = user;
                    AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public void Logout()
        {
            _currentUser = null;
            AuthenticationStateChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}




