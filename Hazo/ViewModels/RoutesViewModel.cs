using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class RoutesViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public RoutesViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuditService auditService, IAuthService authService)
    {
        _dbFactory = dbFactory;
        _auditService = auditService;
        _authService = authService;
        _ = LoadAsync();
    }

    public ObservableCollection<DeliveryRoute> Routes { get; } = new();
    public ObservableCollection<ShipmentOrder> ShippedOrders { get; } = new();
    public ObservableCollection<Vehicle> AvailableVehicles { get; } = new();

    private DeliveryRoute? _selectedRoute;
    public DeliveryRoute? SelectedRoute { get => _selectedRoute; set => SetProperty(ref _selectedRoute, value); }

    // Диалог
    private bool _isDialogOpen;
    public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private int _dOrderId; public int DOrderId { get => _dOrderId; set => SetProperty(ref _dOrderId, value); }
    private int _dVehicleId; public int DVehicleId { get => _dVehicleId; set => SetProperty(ref _dVehicleId, value); }
    private string _dDriverName = ""; public string DDriverName { get => _dDriverName; set => SetProperty(ref _dDriverName, value); }
    private DateTime _dDepartureDate = DateTime.UtcNow; public DateTime DDepartureDate { get => _dDepartureDate; set => SetProperty(ref _dDepartureDate, value); }
    private decimal? _dDistance; public decimal? DDistance { get => _dDistance; set => SetProperty(ref _dDistance, value); }

    private async Task LoadAsync()
    {
        try
        {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var list = await db.DeliveryRoutes
            .Include(r => r.Order).ThenInclude(o => o.Contractor)
            .Include(r => r.Order).ThenInclude(o => o.Warehouse)
            .Include(r => r.Vehicle)
            .OrderByDescending(r => r.DepartureDate)
            .ToListAsync();

        Routes.Clear();
        foreach (var r in list) Routes.Add(r);

        ShippedOrders.Clear();
        var shipped = await db.ShipmentOrders.Where(o => o.Status == "shipped").Include(o => o.Contractor).ToListAsync();
        foreach (var o in shipped) ShippedOrders.Add(o);

        AvailableVehicles.Clear();
        var vehicles = await db.Vehicles.Where(v => v.IsAvailable).ToListAsync();
        foreach (var v in vehicles) AvailableVehicles.Add(v);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"RoutesViewModel.LoadAsync ERROR: {ex}");
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void OpenAssignDialog()
    {
        DOrderId = ShippedOrders.FirstOrDefault()?.Id ?? 0;
        DVehicleId = AvailableVehicles.FirstOrDefault()?.Id ?? 0;
        DDriverName = ""; DDepartureDate = DateTime.UtcNow; DDistance = null;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task AssignRouteAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var departureUtc = DDepartureDate.Kind == DateTimeKind.Local
            ? DDepartureDate.ToUniversalTime()
            : DDepartureDate;

        var route = new DeliveryRoute
        {
            OrderId = DOrderId, VehicleId = DVehicleId,
            DriverName = DDriverName, DepartureDate = departureUtc,
            DistanceKm = DDistance, Status = "in_transit"
        };
        db.DeliveryRoutes.Add(route);

        var order = await db.ShipmentOrders.FindAsync(DOrderId);
        if (order is not null) order.Status = "in_transit";

        var vehicle = await db.Vehicles.FindAsync(DVehicleId);
        if (vehicle is not null) vehicle.IsAvailable = false;

        await db.SaveChangesAsync();
        await _auditService.LogAsync(_authService.CurrentUser?.Id, "CREATE_ROUTE", "delivery_routes", route.Id,
            $"Маршрут для заказа {order?.OrderNumber}");
        IsDialogOpen = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task CompleteDeliveryAsync(DeliveryRoute? param)
    {
        var target = param ?? SelectedRoute;
        if (target is null || target.Status is "completed" or "cancelled") return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        var route = await db.DeliveryRoutes.FindAsync(target.Id);
        if (route is null) return;
        route.Status = "completed";
        route.ArrivalDate = DateTime.UtcNow;

        var order = await db.ShipmentOrders.FindAsync(route.OrderId);
        if (order is not null) order.Status = "delivered";

        var vehicle = await db.Vehicles.FindAsync(route.VehicleId);
        if (vehicle is not null) vehicle.IsAvailable = true;

        await db.SaveChangesAsync();
        await LoadAsync();
    }
}
