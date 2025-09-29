using System.Windows.Controls;
using System.Windows.Input;

namespace ClinicWPF.Views
{
    public partial class ScheduleListView : UserControl
    {
        public ScheduleListView()
        {
            InitializeComponent();
        }

        private void DataGridRow_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is ViewModels.ScheduleListViewModel viewModel)
            {
                viewModel.ViewScheduleCommand.Execute(null);
            }
        }
    }
} 