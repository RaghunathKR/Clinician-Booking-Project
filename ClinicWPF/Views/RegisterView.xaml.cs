using System.Windows.Controls;

namespace ClinicWPF.Views
{
    public partial class RegisterView : UserControl
    {
        public RegisterView()
        {
            InitializeComponent();
            
            // Bind password boxes to ViewModel
            this.Loaded += (s, e) =>
            {
                if (DataContext is ViewModels.RegisterViewModel viewModel)
                {
                    PasswordBox.PasswordChanged += (sender, args) =>
                    {
                        viewModel.Password = PasswordBox.Password;
                    };
                    
                    ConfirmPasswordBox.PasswordChanged += (sender, args) =>
                    {
                        viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
                    };
                }
            };
        }
    }
} 