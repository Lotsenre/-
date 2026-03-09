using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class WarehouseViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public WarehouseViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService, IAuditService auditService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _auditService = auditService;
        _ = LoadAsync();
    }

    public ObservableCollection<Warehouse> Warehouses { get; } = new();
    public ObservableCollection<WarehouseStock> Stocks { get; } = new();
    public ObservableCollection<Product> AllProducts { get; } = new();

    private Warehouse? _selectedWarehouse;
    public Warehouse? SelectedWarehouse
    {
        get => _selectedWarehouse;
        set { SetProperty(ref _selectedWarehouse, value); _ = LoadStocksAsync(); }
    }

    private int _totalCells;
    public int TotalCells { get => _totalCells; set => SetProperty(ref _totalCells, value); }
    private int _occupiedCells;
    public int OccupiedCells { get => _occupiedCells; set => SetProperty(ref _occupiedCells, value); }
    private int _freeCells;
    public int FreeCells { get => _freeCells; set => SetProperty(ref _freeCells, value); }
    private string _fillPercent = "0%";
    public string FillPercent { get => _fillPercent; set => SetProperty(ref _fillPercent, value); }

    private WarehouseStock? _selectedStock;
    public WarehouseStock? SelectedStock { get => _selectedStock; set => SetProperty(ref _selectedStock, value); }

    // Диалог приход/расход
    private bool _isStockDialogOpen;
    public bool IsStockDialogOpen { get => _isStockDialogOpen; set => SetProperty(ref _isStockDialogOpen, value); }
    private bool _isIncome;
    public bool IsIncome { get => _isIncome; set => SetProperty(ref _isIncome, value); }
    private int _stockProductId;
    public int StockProductId { get => _stockProductId; set => SetProperty(ref _stockProductId, value); }
    private int _stockQuantity;
    public int StockQuantity { get => _stockQuantity; set => SetProperty(ref _stockQuantity, value); }

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var warehouses = await db.Warehouses.OrderBy(w => w.Name).ToListAsync();
        Warehouses.Clear();
        foreach (var w in warehouses) Warehouses.Add(w);

        if (AllProducts.Count == 0)
        {
            var products = await db.Products.OrderBy(p => p.Name).ToListAsync();
            foreach (var p in products) AllProducts.Add(p);
        }

        SelectedWarehouse ??= Warehouses.FirstOrDefault();
    }

    private async Task LoadStocksAsync()
    {
        if (SelectedWarehouse is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        var stocks = await db.WarehouseStocks
            .Include(s => s.Product).ThenInclude(p => p.Category)
            .Where(s => s.WarehouseId == SelectedWarehouse.Id && s.Quantity > 0)
            .OrderBy(s => s.Product.Name)
            .ToListAsync();

        Stocks.Clear();
        foreach (var s in stocks) Stocks.Add(s);

        OccupiedCells = stocks.Count;
        TotalCells = SelectedWarehouse.Capacity ?? stocks.Count;
        FreeCells = TotalCells - OccupiedCells;
        FillPercent = TotalCells > 0 ? $"{(double)OccupiedCells / TotalCells * 100:F1}%" : "0%";
    }

    [RelayCommand]
    private void OpenIncomeDialog()
    {
        IsIncome = true;
        StockProductId = AllProducts.FirstOrDefault()?.Id ?? 0;
        StockQuantity = 1;
        StockError = null;
        IsStockDialogOpen = true;
    }

    [RelayCommand]
    private void OpenExpenseDialog()
    {
        IsIncome = false;
        StockProductId = AllProducts.FirstOrDefault()?.Id ?? 0;
        StockQuantity = 1;
        StockError = null;
        IsStockDialogOpen = true;
    }

    private string? _stockError;
    public string? StockError { get => _stockError; set => SetProperty(ref _stockError, value); }

    [RelayCommand]
    private async Task SaveStockAsync()
    {
        if (SelectedWarehouse is null || StockQuantity <= 0) return;
        StockError = null;

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var userId = _authService.CurrentUser?.Id;

            if (IsIncome)
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"CALL sp_stock_income({SelectedWarehouse.Id}, {StockProductId}, {StockQuantity}, {userId})");
            }
            else
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"CALL sp_stock_expense({SelectedWarehouse.Id}, {StockProductId}, {StockQuantity}, {userId})");
            }

            IsStockDialogOpen = false;
            await LoadStocksAsync();
        }
        catch (Npgsql.PostgresException ex) when (ex.SqlState == "P0001")
        {
            StockError = ex.MessageText;
        }
        catch (Exception ex)
        {
            StockError = $"Ошибка: {ex.Message}";
        }
    }
}
