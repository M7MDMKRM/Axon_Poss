using Axon.UI.Services;
using Axon.UI.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace Axon.UI.ViewModels
{
    public partial class MainWindowViewModel : BaseViewModel
    {
        [ObservableProperty]
        private BaseViewModel _currentViewModel;

        [ObservableProperty]
        private string _username = "admin";

        [ObservableProperty]
        private string _roleName = "المدير العام";

        [ObservableProperty]
        private bool _isAdmin = true;

        [ObservableProperty]
        private bool _isCashier = false;

        [ObservableProperty]
        private bool _isDarkMode = true;

        public MainWindowViewModel()
        {
            Title = "Axon-POS";
            RefreshUserSession();

            // Set default view: Cashier goes straight to POS, Admin to Dashboard
            if (UserSessionService.IsCashier)
            {
                _currentViewModel = App.AppHost!.Services.GetRequiredService<PosTerminalViewModel>();
            }
            else
            {
                _currentViewModel = App.AppHost!.Services.GetRequiredService<DashboardViewModel>();
            }
        }

        public void RefreshUserSession()
        {
            Username = string.IsNullOrEmpty(UserSessionService.CurrentUsername) ? "admin" : UserSessionService.CurrentUsername;
            RoleName = UserSessionService.RoleName;
            IsAdmin = UserSessionService.IsAdmin;
            IsCashier = UserSessionService.IsCashier;
        }

        [RelayCommand]
        private void ToggleTheme()
        {
            IsDarkMode = !IsDarkMode;
            ThemeService.SetTheme(IsDarkMode);
        }

        [RelayCommand]
        private void Navigate(string viewName)
        {
            switch (viewName)
            {
                case "Dashboard":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<DashboardViewModel>();
                    break;
                case "PosTerminal":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<PosTerminalViewModel>();
                    break;
                case "Inventory":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<InventoryControlViewModel>();
                    break;
                case "Products":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<ProductManagementViewModel>();
                    break;
                case "Categories":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<CategoryManagementViewModel>();
                    break;
                case "Barcodes":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<BarcodeManagementViewModel>();
                    break;
                case "Expenses":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<ExpensesViewModel>();
                    break;
                case "ProfitLoss":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<ProfitLossViewModel>();
                    break;
                case "Reports":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<ReportsViewModel>();
                    break;
                case "Settings":
                    CurrentViewModel = App.AppHost!.Services.GetRequiredService<SettingsViewModel>();
                    break;
            }
        }

        [RelayCommand]
        private void Logout()
        {
            UserSessionService.ClearSession();
            var loginView = App.AppHost!.Services.GetRequiredService<Views.LoginView>();
            loginView.Show();
            System.Windows.Application.Current.Windows[0].Close();
        }
    }
}
