using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class OrdersViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public OrdersViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService, IAuditService auditService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _auditService = auditService;
        _ = LoadAsync();
    }

    public ObservableCollection<ShipmentOrder> Orders { get; } = new();
    public ObservableCollection<Contractor> Contractors { get; } = new();
    public ObservableCollection<Warehouse> Warehouses { get; } = new();
    public ObservableCollection<Product> Products { get; } = new();

    private ShipmentOrder? _selectedOrder;
    public ShipmentOrder? SelectedOrder { get => _selectedOrder; set => SetProperty(ref _selectedOrder, value); }

    private string? _filterStatus;
    public string? FilterStatus { get => _filterStatus; set { SetProperty(ref _filterStatus, value); _ = LoadAsync(); } }

    private int _inTransitCount;
    public int InTransitCount { get => _inTransitCount; set => SetProperty(ref _inTransitCount, value); }

    private int _newCount;
    public int NewCount { get => _newCount; set => SetProperty(ref _newCount, value); }

    private int _deliveredCount;
    public int DeliveredCount { get => _deliveredCount; set => SetProperty(ref _deliveredCount, value); }

    // Диалог
    private bool _isDialogOpen;
    public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private int _dContractorId; public int DContractorId { get => _dContractorId; set => SetProperty(ref _dContractorId, value); }
    private int _dWarehouseId; public int DWarehouseId { get => _dWarehouseId; set => SetProperty(ref _dWarehouseId, value); }
    private int _dProductId; public int DProductId { get => _dProductId; set => SetProperty(ref _dProductId, value); }
    private int _dQuantity = 1; public int DQuantity { get => _dQuantity; set => SetProperty(ref _dQuantity, value); }
    private string _dNotes = ""; public string DNotes { get => _dNotes; set => SetProperty(ref _dNotes, value); }

    private async Task LoadAsync()
    {
        try
        {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var query = db.ShipmentOrders
            .Include(o => o.Contractor)
            .Include(o => o.Warehouse)
            .Include(o => o.Creator)
            .AsQueryable();

        if (!string.IsNullOrEmpty(FilterStatus))
        {
            if (FilterStatus == "pending")
                query = query.Where(o => o.Status == "new" || o.Status == "processing");
            else
                query = query.Where(o => o.Status == FilterStatus);
        }

        var list = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();

        if (Contractors.Count == 0)
        {
            foreach (var c in await db.Contractors.OrderBy(c => c.Name).ToListAsync()) Contractors.Add(c);
            foreach (var w in await db.Warehouses.OrderBy(w => w.Name).ToListAsync()) Warehouses.Add(w);
            foreach (var p in await db.Products.OrderBy(p => p.Name).ToListAsync()) Products.Add(p);
        }

        InTransitCount = await db.ShipmentOrders.CountAsync(o => o.Status == "in_transit");
        NewCount = await db.ShipmentOrders.CountAsync(o => o.Status == "new" || o.Status == "processing");
        DeliveredCount = await db.ShipmentOrders.CountAsync(o => o.Status == "delivered");

        Orders.Clear();
        foreach (var o in list) Orders.Add(o);

        // SetProperty уже вызывает PropertyChanged
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"OrdersViewModel.LoadAsync ERROR: {ex}");
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void OpenCreateDialog()
    {
        DContractorId = Contractors.FirstOrDefault()?.Id ?? 0;
        DWarehouseId = Warehouses.FirstOrDefault()?.Id ?? 0;
        DProductId = Products.FirstOrDefault()?.Id ?? 0;
        DQuantity = 1; DNotes = "";
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task CreateOrderAsync()
    {
        if (_authService.CurrentUser is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();

        var items = $"[{{\"product_id\": {DProductId}, \"quantity\": {DQuantity}}}]";
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"CALL sp_create_shipment_order({DContractorId}, {DWarehouseId}, {_authService.CurrentUser.Id}, {DNotes}, {items}::jsonb)");

        IsDialogOpen = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task AdvanceStatusAsync(ShipmentOrder? order)
    {
        var target = order ?? SelectedOrder;
        if (target is null) return;

        // Только до "shipped" — дальше статус меняется через маршруты
        var next = target.Status switch
        {
            "new" => "processing",
            "processing" => "shipped",
            _ => (string?)null
        };
        if (next is null) return;

        await using var db = await _dbFactory.CreateDbContextAsync();
        var dbOrder = await db.ShipmentOrders.FindAsync(target.Id);
        if (dbOrder is null) return;
        dbOrder.Status = next;
        await db.SaveChangesAsync();
        await LoadAsync();
    }

    [RelayCommand]
    private async Task CancelOrderAsync()
    {
        if (SelectedOrder is null || SelectedOrder.Status is "delivered" or "cancelled") return;

        await using var db = await _dbFactory.CreateDbContextAsync();
        var order = await db.ShipmentOrders.FindAsync(SelectedOrder.Id);
        if (order is null) return;

        // Если заказ в пути — отменить связанные маршруты и вернуть транспорт
        if (order.Status == "in_transit")
        {
            var activeRoutes = await db.DeliveryRoutes
                .Where(r => r.OrderId == order.Id && r.Status != "completed" && r.Status != "cancelled")
                .Include(r => r.Vehicle)
                .ToListAsync();

            foreach (var route in activeRoutes)
            {
                route.Status = "cancelled";
                if (route.Vehicle is not null)
                    route.Vehicle.IsAvailable = true;
            }
        }

        order.Status = "cancelled";
        await db.SaveChangesAsync();
        await LoadAsync();
    }
}
