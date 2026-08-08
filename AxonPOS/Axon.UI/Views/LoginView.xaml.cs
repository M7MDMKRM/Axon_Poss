using System;
using System.Windows;
using System.Windows.Controls;
using Axon.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Axon.UI.Views
{
    public partial class LoginView : Window
    {
        public LoginView(LoginViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.LoginSucceeded += ViewModel_LoginSucceeded;
            
            Loaded += (s, e) =>
            {
                if (PassInput != null)
                {
                    PassInput.Tag = string.IsNullOrEmpty(PassInput.Password) ? "Empty" : "Filled";
                }
            };
        }

        private void ViewModel_LoginSucceeded()
        {
            try
            {
                var mainWindow = App.AppHost!.Services.GetRequiredService<MainWindow>();
                System.Windows.Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر فتح الشاشة الرئيسية:\n{ex.Message}\n{ex.InnerException?.Message}", "خطأ في النظام", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb)
            {
                pb.Tag = string.IsNullOrEmpty(pb.Password) ? "Empty" : "Filled";
                if (DataContext is LoginViewModel vm)
                {
                    vm.Password = pb.Password;
                }
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void TitleBar_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
            {
                DragMove();
            }
        }
    }
}
