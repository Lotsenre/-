using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class VehiclesViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public VehiclesViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuditService auditService, IAuthService authService)
    {
        _dbFactory = dbFactory;
        _auditService = auditService;
        _authService = authService;
        _ = LoadAsync();
    }

    public ObservableCollection<Vehicle> Vehicles { get; } = new();

    private Vehicle? _selectedVehicle;
    public Vehicle? SelectedVehicle { get => _selectedVehicle; set => SetProperty(ref _selectedVehicle, value); }

    // Диалог
    private bool _isDialogOpen; public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private bool _isEditMode; public bool IsEditMode { get => _isEditMode; set => SetProperty(ref _isEditMode, value); }
    private string _dModel = ""; public string DModel { get => _dModel; set => SetProperty(ref _dModel, value); }
    private string _dPlate = ""; public string DPlate { get => _dPlate; set => SetProperty(ref _dPlate, value); }
    private decimal _dCapacity; public decimal DCapacity { get => _dCapacity; set => SetProperty(ref _dCapacity, value); }
    private bool _dAvailable = true; public bool DAvailable { get => _dAvailable; set => SetProperty(ref _dAvailable, value); }
    private int _editId;

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var list = await db.Vehicles.OrderBy(v => v.Model).ToListAsync();
        Vehicles.Clear();
        foreach (var v in list) Vehicles.Add(v);
    }

    [RelayCommand]
    private void OpenAddDialog()
    {
        IsEditMode = false; DModel = ""; DPlate = ""; DCapacity = 0; DAvailable = true; DialogError = null;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private void OpenEditDialog(Vehicle? vehicle)
    {
        var v = vehicle ?? SelectedVehicle;
        if (v is null) return;
        IsEditMode = true; _editId = v.Id;
        DModel = v.Model; DPlate = v.PlateNumber;
        DCapacity = v.CapacityKg; DAvailable = v.IsAvailable;
        DialogError = null;
        IsDialogOpen = true;
    }

    private string? _dialogError;
    public string? DialogError { get => _dialogError; set => SetProperty(ref _dialogError, value); }

    [RelayCommand]
    private async Task SaveAsync()
    {
        DialogError = null;

        if (string.IsNullOrWhiteSpace(DModel) || string.IsNullOrWhiteSpace(DPlate))
        {
            DialogError = "Заполните модель и гос. номер";
            return;
        }

        if (DCapacity < 0 || DCapacity > 99999999)
        {
            DialogError = "Грузоподъёмность должна быть от 0 до 99 999 999 кг";
            return;
        }

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            if (IsEditMode)
            {
                var v = await db.Vehicles.FindAsync(_editId);
                if (v is null) return;
                v.Model = DModel; v.PlateNumber = DPlate; v.CapacityKg = DCapacity; v.IsAvailable = DAvailable;
                await db.SaveChangesAsync();
            }
            else
            {
                var v = new Vehicle { Model = DModel, PlateNumber = DPlate, CapacityKg = DCapacity, IsAvailable = DAvailable };
                db.Vehicles.Add(v);
                await db.SaveChangesAsync();
            }
            IsDialogOpen = false;
            await LoadAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx)
        {
            DialogError = pgEx.SqlState switch
            {
                "22003" => "Значение грузоподъёмности слишком большое (макс. 99 999 999,99)",
                "23505" => "Транспорт с таким гос. номером уже существует",
                _ => pgEx.MessageText
            };
        }
        catch (Exception ex)
        {
            DialogError = $"Ошибка: {ex.Message}";
        }
    }

    private string? _deleteError;
    public string? DeleteError { get => _deleteError; set => SetProperty(ref _deleteError, value); }

    [RelayCommand]
    private async Task DeleteAsync(Vehicle? vehicle)
    {
        var target = vehicle ?? SelectedVehicle;
        if (target is null) return;
        DeleteError = null;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var v = await db.Vehicles.FindAsync(target.Id);
            if (v is null) return;
            db.Vehicles.Remove(v);
            await db.SaveChangesAsync();
            await LoadAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException pgEx && pgEx.SqlState == "23001")
        {
            DeleteError = "Невозможно удалить: транспорт используется в маршрутах";
        }
        catch (Exception ex)
        {
            DeleteError = $"Ошибка удаления: {ex.Message}";
        }
    }
}
