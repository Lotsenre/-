using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using Hazo.Data;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class ReportsViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;

    public ReportsViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _ = LoadAsync();
    }

    private int _completedOrders;
    public int CompletedOrders { get => _completedOrders; set => SetProperty(ref _completedOrders, value); }

    private decimal _totalDistance;
    public decimal TotalDistance { get => _totalDistance; set => SetProperty(ref _totalDistance, value); }

    private int _totalRoutes;
    public int TotalRoutes { get => _totalRoutes; set => SetProperty(ref _totalRoutes, value); }

    private string _activePeriod = "month";
    public string ActivePeriod { get => _activePeriod; set { SetProperty(ref _activePeriod, value); _ = LoadAsync(); } }

    public ObservableCollection<TopRouteDto> TopRoutes { get; } = new();
    public ObservableCollection<VehicleLoadDto> VehicleLoads { get; } = new();

    // LiveCharts: Столбчатый график — динамика заказов по неделям
    private ISeries[] _ordersSeries = [];
    public ISeries[] OrdersSeries { get => _ordersSeries; set => SetProperty(ref _ordersSeries, value); }

    private Axis[] _ordersXAxes = [];
    public Axis[] OrdersXAxes { get => _ordersXAxes; set => SetProperty(ref _ordersXAxes, value); }

    private Axis[] _ordersYAxes = [];
    public Axis[] OrdersYAxes { get => _ordersYAxes; set => SetProperty(ref _ordersYAxes, value); }

    // LiveCharts: Горизонтальный bar chart — загрузка транспорта
    private ISeries[] _vehicleSeries = [];
    public ISeries[] VehicleSeries { get => _vehicleSeries; set => SetProperty(ref _vehicleSeries, value); }

    private Axis[] _vehicleXAxes = [];
    public Axis[] VehicleXAxes { get => _vehicleXAxes; set => SetProperty(ref _vehicleXAxes, value); }

    private Axis[] _vehicleYAxes = [];
    public Axis[] VehicleYAxes { get => _vehicleYAxes; set => SetProperty(ref _vehicleYAxes, value); }

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var fromDate = ActivePeriod switch
        {
            "month" => DateTime.UtcNow.AddMonths(-1),
            "quarter" => DateTime.UtcNow.AddMonths(-3),
            "year" => DateTime.UtcNow.AddYears(-1),
            _ => DateTime.UtcNow.AddMonths(-1)
        };

        CompletedOrders = await db.ShipmentOrders.CountAsync(o => o.Status == "delivered" && o.CreatedAt >= fromDate);
        TotalDistance = await db.DeliveryRoutes
            .Where(r => r.DistanceKm.HasValue && r.DepartureDate >= fromDate)
            .SumAsync(r => r.DistanceKm!.Value);
        TotalRoutes = await db.DeliveryRoutes.CountAsync(r => r.DepartureDate >= fromDate);

        // Top routes
        var top = await db.DeliveryRoutes
            .Where(r => r.DepartureDate >= fromDate)
            .Include(r => r.Order).ThenInclude(o => o.Contractor)
            .GroupBy(r => r.Order.Contractor.Address)
            .Select(g => new TopRouteDto { Destination = g.Key, Count = g.Count() })
            .OrderByDescending(t => t.Count)
            .Take(5)
            .ToListAsync();

        TopRoutes.Clear();
        foreach (var t in top) TopRoutes.Add(t);

        // Weekly order dynamics (last 6 weeks) — real chart
        var weekLabels = new List<string>();
        var weekValues = new List<double>();
        for (int i = 5; i >= 0; i--)
        {
            var weekStart = DateTime.UtcNow.Date.AddDays(-(int)DateTime.UtcNow.DayOfWeek - 7 * i);
            var weekEnd = weekStart.AddDays(7);
            var count = await db.ShipmentOrders.CountAsync(o => o.CreatedAt >= weekStart && o.CreatedAt < weekEnd);
            weekLabels.Add(weekStart.ToString("dd.MM"));
            weekValues.Add(count);
        }

        OrdersSeries =
        [
            new ColumnSeries<double>
            {
                Values = weekValues,
                Fill = new SolidColorPaint(new SKColor(0xA0, 0x8A, 0x81)),
                MaxBarWidth = 40,
                Rx = 4,
                Ry = 4
            }
        ];
        OrdersXAxes =
        [
            new Axis
            {
                Labels = weekLabels,
                LabelsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66)),
                SeparatorsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66, 0x30)),
                TextSize = 11
            }
        ];
        OrdersYAxes =
        [
            new Axis
            {
                LabelsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66)),
                SeparatorsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66, 0x20)),
                TextSize = 11,
                MinLimit = 0
            }
        ];

        // Vehicle loads — real horizontal bar chart
        var vehicles = await db.DeliveryRoutes
            .Where(r => r.DepartureDate >= fromDate)
            .Include(r => r.Vehicle)
            .GroupBy(r => r.Vehicle.Model)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(v => v.Count)
            .Take(5)
            .ToListAsync();

        VehicleLoads.Clear();
        foreach (var v in vehicles)
            VehicleLoads.Add(new VehicleLoadDto { VehicleName = v.Name, TripCount = v.Count });

        var vehicleLabels = vehicles.Select(v => v.Name).Reverse().ToList();
        var vehicleValues = vehicles.Select(v => (double)v.Count).Reverse().ToList();

        VehicleSeries =
        [
            new RowSeries<double>
            {
                Values = vehicleValues,
                Fill = new SolidColorPaint(new SKColor(0x4C, 0xAF, 0x82)),
                MaxBarWidth = 16,
                Rx = 4,
                Ry = 4
            }
        ];
        VehicleYAxes =
        [
            new Axis
            {
                Labels = vehicleLabels,
                LabelsPaint = new SolidColorPaint(new SKColor(0xD7, 0xD7, 0xD6)),
                SeparatorsPaint = new SolidColorPaint(SKColors.Transparent),
                TextSize = 11
            }
        ];
        VehicleXAxes =
        [
            new Axis
            {
                LabelsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66)),
                SeparatorsPaint = new SolidColorPaint(new SKColor(0x59, 0x5D, 0x66, 0x20)),
                TextSize = 11,
                MinLimit = 0
            }
        ];
    }

    [RelayCommand]
    private void SetPeriod(string? period)
    {
        if (period is not null) ActivePeriod = period;
    }

    [RelayCommand]
    private void ExportPdf()
    {
        // TODO: QuestPDF
    }
}

public class TopRouteDto
{
    public string Destination { get; set; } = "";
    public int Count { get; set; }
}

public class VehicleLoadDto
{
    public string VehicleName { get; set; } = "";
    public int TripCount { get; set; }
}
