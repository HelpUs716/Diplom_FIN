using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Учет.ViewModels;

namespace Учет.Views
{
    public partial class AuthWindow : Window
    {
        private AuthViewModel _viewModel;

        public AuthWindow()
        {
            InitializeComponent();
            _viewModel = App.ServiceProvider.GetRequiredService<AuthViewModel>();
            DataContext = _viewModel;
        }
        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Login = LoginBox.Text;
            _viewModel.Password = PasswordBox.Password;
            var success = await _viewModel.LoginAsync();
            if (success)
            {
                this.Hide();
                var mainWindow = App.ServiceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();

                mainWindow.Closed += (s, args) => this.Close();
            }
            else
            {
                ErrorText.Text = _viewModel.ErrorMessage;
                ErrorText.Visibility = Visibility.Visible;
            }
        }
    }
}
