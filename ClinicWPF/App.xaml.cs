using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using ClinicApp.DataAccess;
using ClinicApp.Entities;
using Microsoft.AspNetCore.Identity;
using System.Windows;
using ClinicWPF.ViewModels;
using ClinicWPF.Views;
using ClinicWPF.Services;

namespace ClinicWPF
{
    public partial class App : Application
    {
        private static IHost? _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            _host = CreateHostBuilder(e.Args).Build();
            
            // Initialize database and create admin user
            using (var scope = _host.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ClinicScheduleDbContext>();
                await context.Database.MigrateAsync();
                await ClinicScheduleDbContext.CreateAdminUser(scope.ServiceProvider);
            }

            await _host.StartAsync();
            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }
            base.OnExit(e);
        }

        private IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    // Database context
                    string connStr = context.Configuration.GetConnectionString("FinalExamDb") ?? 
                        "Server=(localdb)\\mssqllocaldb;Database=ClinicScheduleDb;Trusted_Connection=true;MultipleActiveResultSets=true";
                    
                    services.AddDbContext<ClinicScheduleDbContext>(options => 
                        options.UseSqlServer(connStr));

                    // Identity services
                    services.AddIdentity<User, IdentityRole>(options =>
                    {
                        options.Password.RequiredLength = 6;
                        options.Password.RequireDigit = true;
                        options.Password.RequireNonAlphanumeric = true;
                    })
                    .AddEntityFrameworkStores<ClinicScheduleDbContext>()
                    .AddDefaultTokenProviders();

                    // Services
                    services.AddSingleton<IAuthenticationService, AuthenticationService>();

                    // ViewModels
                    services.AddTransient<MainWindowViewModel>();
                    services.AddTransient<ScheduleListViewModel>();
                    services.AddTransient<ScheduleDetailsViewModel>();
                    services.AddTransient<AddScheduleViewModel>();
                    services.AddTransient<LoginViewModel>();
                    services.AddTransient<RegisterViewModel>();

                    // Views
                    services.AddTransient<MainWindow>();
                    services.AddTransient<RegisterView>();
                });

        public static IServiceProvider Services => _host?.Services ?? throw new InvalidOperationException("Host not initialized");
    }
} 