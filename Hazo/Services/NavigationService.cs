using Microsoft.Extensions.DependencyInjection;

namespace Hazo.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public object? CurrentViewModel { get; private set; }
    public event Action<object>? CurrentViewModelChanged;

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        var vm = _serviceProvider.GetRequiredService<TViewModel>();
        CurrentViewModel = vm;
        CurrentViewModelChanged?.Invoke(vm);
    }

    public void NavigateTo<TViewModel>(object parameter) where TViewModel : class
    {
        var vm = _serviceProvider.GetRequiredService<TViewModel>();
        if (vm is IParameterReceiver receiver)
            receiver.ReceiveParameter(parameter);
        CurrentViewModel = vm;
        CurrentViewModelChanged?.Invoke(vm);
    }
}

public interface IParameterReceiver
{
    void ReceiveParameter(object parameter);
}
