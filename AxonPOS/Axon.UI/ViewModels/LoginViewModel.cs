using Axon.Application.DTOs.Authentication;
using Axon.Application.Interfaces.Services;
using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace Axon.UI.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly IAuthenticationService _authService;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _keepMeSignedIn;

        public event System.Action? LoginSucceeded;

        public LoginViewModel(IAuthenticationService authService)
        {
            _authService = authService;
            Title = AppResources.GetString("Login", "Login");
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = AppResources.GetString("Error", "Please enter both User ID and Password.");
                HasError = true;
                return;
            }

            IsBusy = true;
            HasError = false;

            var request = new LoginRequestDto
            {
                Username = Username,
                Password = Password,
                KeepMeSignedIn = KeepMeSignedIn
            };

            var response = await _authService.LoginAsync(request);

            IsBusy = false;

            if (response.Success)
            {
                Axon.UI.Services.UserSessionService.SetSession(response);
                LoginSucceeded?.Invoke();
            }
            else
            {
                ErrorMessage = response.ErrorMessage;
                HasError = true;
            }
        }
    }
}
