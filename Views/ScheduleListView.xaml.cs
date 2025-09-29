using System.Windows.Controls;
using ClinicWPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicWPF.Views
{
    public partial class ScheduleListView : UserControl
    {
        public ScheduleListView()
        {
            InitializeComponent();
        }

        public ScheduleListView(ClinicWPF.DataAccess.ClinicScheduleDbContext context, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            DataContext = new ScheduleListViewModel(context, serviceProvider);
        }
    }
} 