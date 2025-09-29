using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ClinicWPF.DataAccess;
using ClinicWPF.ViewModels;
using ClinicWPF.Views;
using System.Windows;

namespace ClinicWPF
{
    public partial class App : Application
    {
        private ServiceProvider serviceProvider;

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // Configuration
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton(configuration);

            // Logging
            services.AddLogging(builder =>
            {
                builder.AddDebug();
                builder.SetMinimumLevel(LogLevel.Debug);
            });

            // Database Context
            string connectionString = configuration.GetConnectionString("FinalExamDb");
            services.AddDbContext<ClinicScheduleDbContext>(options =>
                options.UseSqlServer(connectionString));

            // ViewModels
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<ScheduleListViewModel>();
            services.AddTransient<ScheduleDetailsViewModel>();

            // Views
            services.AddTransient<MainWindow>();
            services.AddTransient<ScheduleListView>();
            services.AddTransient<ScheduleDetailsView>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = serviceProvider.GetService<MainWindow>();
            mainWindow?.Show();
        }
    }
} 