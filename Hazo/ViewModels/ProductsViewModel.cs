using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class ProductsViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public ProductsViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService, IAuditService auditService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _auditService = auditService;
        _ = LoadAsync();
    }

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();

    private string _searchText = "";
    public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); _ = LoadAsync(); } }

    private int? _filterCategoryId;
    public int? FilterCategoryId { get => _filterCategoryId; set { SetProperty(ref _filterCategoryId, value); _ = LoadAsync(); } }

    public int TotalCount => Products.Count;

    private Product? _selectedProduct;
    public Product? SelectedProduct { get => _selectedProduct; set => SetProperty(ref _selectedProduct, value); }

    // Диалог
    private bool _isDialogOpen;
    public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private bool _isEditMode;
    public bool IsEditMode { get => _isEditMode; set => SetProperty(ref _isEditMode, value); }
    private string _dName = ""; public string DName { get => _dName; set => SetProperty(ref _dName, value); }
    private string _dSku = ""; public string DSku { get => _dSku; set => SetProperty(ref _dSku, value); }
    private int _dCategoryId; public int DCategoryId { get => _dCategoryId; set => SetProperty(ref _dCategoryId, value); }
    private string _dUnit = "шт"; public string DUnit { get => _dUnit; set => SetProperty(ref _dUnit, value); }
    private decimal? _dWeight; public decimal? DWeight { get => _dWeight; set => SetProperty(ref _dWeight, value); }
    private string _dDescription = ""; public string DDescription { get => _dDescription; set => SetProperty(ref _dDescription, value); }
    private int _editId;

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var query = db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(p => p.Name.Contains(SearchText) || p.Sku.Contains(SearchText));
        if (FilterCategoryId.HasValue)
            query = query.Where(p => p.CategoryId == FilterCategoryId.Value);

        var list = await query.OrderBy(p => p.Name).ToListAsync();

        if (Categories.Count == 0)
        {
            var cats = await db.Categories.OrderBy(c => c.Name).ToListAsync();
            foreach (var c in cats) Categories.Add(c);
        }

        Products.Clear();
        foreach (var p in list) Products.Add(p);
        OnPropertyChanged(nameof(TotalCount));
    }

    [RelayCommand]
    private void ResetCategoryFilter() => FilterCategoryId = null;

    [RelayCommand]
    private void OpenAddDialog()
    {
        IsEditMode = false;
        DName = ""; DSku = ""; DUnit = "шт"; DWeight = null; DDescription = "";
        DCategoryId = Categories.FirstOrDefault()?.Id ?? 0;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private void OpenEditDialog(Product? product)
    {
        var target = product ?? SelectedProduct;
        if (target is null) return;
        IsEditMode = true;
        _editId = target.Id;
        DName = target.Name; DSku = target.Sku;
        DCategoryId = target.CategoryId; DUnit = target.Unit;
        DWeight = target.WeightKg; DDescription = target.Description ?? "";
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        if (IsEditMode)
        {
            var p = await db.Products.FindAsync(_editId);
            if (p is null) return;
            p.Name = DName; p.Sku = DSku; p.CategoryId = DCategoryId;
            p.Unit = DUnit; p.WeightKg = DWeight; p.Description = DDescription;
            await db.SaveChangesAsync();
            await _auditService.LogAsync(_authService.CurrentUser?.Id, "UPDATE", "products", p.Id, $"Обновлена продукция {p.Sku}");
        }
        else
        {
            var p = new Product { Name = DName, Sku = DSku, CategoryId = DCategoryId, Unit = DUnit, WeightKg = DWeight, Description = DDescription };
            db.Products.Add(p);
            await db.SaveChangesAsync();
            await _auditService.LogAsync(_authService.CurrentUser?.Id, "INSERT", "products", p.Id, $"Создана продукция {p.Sku}");
        }
        IsDialogOpen = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Product? param)
    {
        var target = param ?? SelectedProduct;
        if (target is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        var p = await db.Products.FindAsync(target.Id);
        if (p is null) return;
        db.Products.Remove(p);
        await db.SaveChangesAsync();
        await _auditService.LogAsync(_authService.CurrentUser?.Id, "DELETE", "products", p.Id, $"Удалена продукция {p.Sku}");
        await LoadAsync();
    }
}
