using CommunityToolkit.Mvvm.Input;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    public LoginViewModel(IAuthService authService, INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;
    }

    private string _login = string.Empty;
    public string Login
    {
        get => _login;
        set
        {
            SetProperty(ref _login, value);
            LoginCommand.NotifyCanExecuteChanged();
        }
    }

    private string _password = string.Empty;
    public string Password
    {
        get => _password;
        set
        {
            SetProperty(ref _password, value);
            LoginCommand.NotifyCanExecuteChanged();
        }
    }

    private bool CanLogin() => !string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(Password) && !IsBusy;

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        ErrorMessage = null;
        IsBusy = true;
        LoginCommand.NotifyCanExecuteChanged();

        try
        {
            var user = await _authService.LoginAsync(Login, Password);
            if (user is null)
            {
                ErrorMessage = "Неверный логин или пароль";
                return;
            }
            _navigationService.NavigateTo<MainViewModel>();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка подключения: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            LoginCommand.NotifyCanExecuteChanged();
        }
    }
}
