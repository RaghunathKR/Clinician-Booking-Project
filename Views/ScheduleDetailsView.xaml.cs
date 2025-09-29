using System.Windows;
using ClinicWPF.ViewModels;
using ClinicWPF.DataAccess;

namespace ClinicWPF.Views
{
    public partial class ScheduleDetailsView : Window
    {
        public ScheduleDetailsView()
        {
            InitializeComponent();
        }

        public ScheduleDetailsView(ClinicScheduleDbContext context)
        {
            InitializeComponent();
            DataContext = new ScheduleDetailsViewModel(context);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
} 