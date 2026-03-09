using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;

    public DashboardViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _ = LoadDataAsync();
    }

    private int _activeOrders;
    public int ActiveOrders { get => _activeOrders; set => SetProperty(ref _activeOrders, value); }

    private int _vehicleCount;
    public int VehicleCount { get => _vehicleCount; set => SetProperty(ref _vehicleCount, value); }

    private int _totalStock;
    public int TotalStock { get => _totalStock; set => SetProperty(ref _totalStock, value); }

    private int _contractorCount;
    public int ContractorCount { get => _contractorCount; set => SetProperty(ref _contractorCount, value); }

    public string TodayDate => DateTime.Now.ToString("d MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));

    public ObservableCollection<RecentOrderDto> RecentOrders { get; } = new();
    public ObservableCollection<ActiveRouteDto> ActiveRoutes { get; } = new();

    private async Task LoadDataAsync()
    {
        IsBusy = true;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            ActiveOrders = await db.ShipmentOrders.CountAsync(o => o.Status != "delivered" && o.Status != "cancelled");
            VehicleCount = await db.Vehicles.CountAsync();
            TotalStock = await db.WarehouseStocks.SumAsync(s => s.Quantity);
            ContractorCount = await db.Contractors.CountAsync();

            var recent = await db.ShipmentOrders
                .Include(o => o.Contractor)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .Select(o => new RecentOrderDto
                {
                    OrderNumber = o.OrderNumber,
                    ContractorName = o.Contractor.Name,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            RecentOrders.Clear();
            foreach (var order in recent)
                RecentOrders.Add(order);

            var routes = await db.DeliveryRoutes
                .Where(r => r.Status == "in_transit")
                .Include(r => r.Order).ThenInclude(o => o.Contractor)
                .OrderByDescending(r => r.DepartureDate)
                .Take(5)
                .ToListAsync();

            ActiveRoutes.Clear();
            foreach (var r in routes)
                ActiveRoutes.Add(new ActiveRouteDto
                {
                    DriverName = r.DriverName,
                    RouteName = r.Order?.Contractor?.Address ?? "Маршрут"
                });
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public class RecentOrderDto
{
    public string OrderNumber { get; set; } = "";
    public string ContractorName { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public string StatusDisplay => Status switch
    {
        "new" => "Новый",
        "processing" => "В обработке",
        "shipped" => "Отгружен",
        "in_transit" => "В пути",
        "delivered" => "Доставлен",
        "cancelled" => "Отменён",
        _ => Status
    };
}

public class ActiveRouteDto
{
    public string DriverName { get; set; } = "";
    public string RouteName { get; set; } = "";
}
