namespace Hazo.Services;

public interface INavigationService
{
    void NavigateTo<TViewModel>() where TViewModel : class;
    void NavigateTo<TViewModel>(object parameter) where TViewModel : class;
    event Action<object>? CurrentViewModelChanged;
    object? CurrentViewModel { get; }
}
