using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using ClinicWPF.ViewModels;

namespace ClinicWPF.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Get the ViewModel from the service provider
            var viewModel = App.Services.GetRequiredService<MainWindowViewModel>();
            DataContext = viewModel;
        }
    }
} 