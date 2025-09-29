using System.Windows;
using Clinic.Entities;
using ClinicWPF.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicWPF.Views
{
    public partial class EditScheduleView : Window
    {
        private readonly Schedule _schedule;
        private readonly ClinicScheduleDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public EditScheduleView(Schedule schedule, ClinicScheduleDbContext context, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _schedule = schedule;
            _context = context;
            _serviceProvider = serviceProvider;
            DataContext = _schedule;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_schedule.Name))
            {
                MessageBox.Show("Please enter a schedule name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _context.Schedules.Update(_schedule);
                _context.SaveChanges();
                MessageBox.Show($"Schedule '{_schedule.Name}' was updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating schedule: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
} 