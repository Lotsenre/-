using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IAuthService _authService;
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly Action<object> _navHandler;

    public MainViewModel(INavigationService navigationService, IAuthService authService, IDbContextFactory<AppDbContext> dbFactory)
    {
        _navigationService = navigationService;
        _authService = authService;
        _dbFactory = dbFactory;

        _navHandler = vm =>
        {
            if (vm != this)
            {
                OnPropertyChanged(nameof(CurrentPage));
                OnPropertyChanged(nameof(ActivePageName));
            }
        };
        _navigationService.CurrentViewModelChanged += _navHandler;

        Initialize();
    }

    public object? CurrentPage => _navigationService.CurrentViewModel is MainViewModel ? null : _navigationService.CurrentViewModel;

    public string ActivePageName => _navigationService.CurrentViewModel?.GetType().Name.Replace("ViewModel", "") ?? "";

    public string UserFullName => _authService.CurrentUser?.FullName ?? "";
    public string UserRole => _authService.CurrentUser?.Role.Name ?? "";

    public string UserRoleDisplay => UserRole switch
    {
        "admin" => "Администратор",
        "logist" => "Логист",
        "warehouse" => "Кладовщик",
        _ => ""
    };

    public string UserInitials
    {
        get
        {
            var parts = UserFullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return parts.Length == 1 ? parts[0][..1].ToUpper() : "?";
        }
    }

    public bool IsAdmin => UserRole == "admin";
    public bool IsLogist => UserRole == "logist";
    public bool IsWarehouse => UserRole == "warehouse";

    public bool CanSeeUsers => IsAdmin;
    public bool CanSeeProducts => true;
    public bool CanSeeWarehouse => IsAdmin || IsWarehouse;
    public bool CanSeeOrders => IsAdmin || IsLogist;
    public bool CanSeeRoutes => IsAdmin || IsLogist;
    public bool CanSeeVehicles => IsAdmin || IsLogist;
    public bool CanSeeContractors => IsAdmin || IsLogist;
    public bool CanSeeReports => true;

    // Уведомления
    public ObservableCollection<Notification> Notifications { get; } = new();

    private int _unreadCount;
    public int UnreadCount { get => _unreadCount; set => SetProperty(ref _unreadCount, value); }

    private bool _isNotificationsOpen;
    public bool IsNotificationsOpen { get => _isNotificationsOpen; set => SetProperty(ref _isNotificationsOpen, value); }

    [RelayCommand]
    private void ToggleNotifications()
    {
        IsNotificationsOpen = !IsNotificationsOpen;
    }

    [RelayCommand]
    private async Task MarkAllReadAsync()
    {
        if (_authService.CurrentUser is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.Notifications
            .Where(n => n.UserId == _authService.CurrentUser.Id && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        foreach (var n in Notifications) n.IsRead = true;
        UnreadCount = 0;
    }

    [RelayCommand]
    private async Task MarkReadAsync(Notification? notification)
    {
        if (notification is null || notification.IsRead) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        await db.Notifications.Where(n => n.Id == notification.Id).ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        notification.IsRead = true;
        UnreadCount = Notifications.Count(n => !n.IsRead);
    }

    private async Task LoadNotificationsAsync()
    {
        if (_authService.CurrentUser is null) return;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var list = await db.Notifications
                .Where(n => n.UserId == _authService.CurrentUser.Id || n.UserId == null)
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .ToListAsync();

            Notifications.Clear();
            foreach (var n in list) Notifications.Add(n);
            UnreadCount = list.Count(n => !n.IsRead);
        }
        catch { /* silently fail */ }
    }

    [RelayCommand]
    private void NavigateToDashboard() => _navigationService.NavigateTo<DashboardViewModel>();

    [RelayCommand]
    private void NavigateToUsers() => _navigationService.NavigateTo<UsersViewModel>();

    [RelayCommand]
    private void NavigateToProducts() => _navigationService.NavigateTo<ProductsViewModel>();

    [RelayCommand]
    private void NavigateToWarehouse() => _navigationService.NavigateTo<WarehouseViewModel>();

    [RelayCommand]
    private void NavigateToOrders() => _navigationService.NavigateTo<OrdersViewModel>();

    [RelayCommand]
    private void NavigateToRoutes() => _navigationService.NavigateTo<RoutesViewModel>();

    [RelayCommand]
    private void NavigateToVehicles() => _navigationService.NavigateTo<VehiclesViewModel>();

    [RelayCommand]
    private void NavigateToContractors() => _navigationService.NavigateTo<ContractorsViewModel>();

    [RelayCommand]
    private void NavigateToReports() => _navigationService.NavigateTo<ReportsViewModel>();

    [RelayCommand]
    private void Logout()
    {
        _navigationService.CurrentViewModelChanged -= _navHandler;
        _authService.Logout();
        _navigationService.NavigateTo<LoginViewModel>();
    }

    public void Initialize()
    {
        OnPropertyChanged(nameof(UserFullName));
        OnPropertyChanged(nameof(UserRole));
        OnPropertyChanged(nameof(UserRoleDisplay));
        OnPropertyChanged(nameof(UserInitials));

        _ = LoadNotificationsAsync();

        System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
        {
            _navigationService.NavigateTo<DashboardViewModel>();
        });
    }
}
