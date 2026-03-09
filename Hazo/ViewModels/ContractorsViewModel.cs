using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class ContractorsViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public ContractorsViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuditService auditService, IAuthService authService)
    {
        _dbFactory = dbFactory;
        _auditService = auditService;
        _authService = authService;
        _ = LoadAsync();
    }

    public ObservableCollection<Contractor> Contractors { get; } = new();

    private Contractor? _selectedContractor;
    public Contractor? SelectedContractor { get => _selectedContractor; set => SetProperty(ref _selectedContractor, value); }

    private string _searchText = "";
    public string SearchText { get => _searchText; set { SetProperty(ref _searchText, value); _ = LoadAsync(); } }

    // Диалог
    private bool _isDialogOpen; public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private bool _isEditMode; public bool IsEditMode { get => _isEditMode; set => SetProperty(ref _isEditMode, value); }
    private string _dName = ""; public string DName { get => _dName; set => SetProperty(ref _dName, value); }
    private string _dInn = ""; public string DInn { get => _dInn; set => SetProperty(ref _dInn, value); }
    private string _dContact = ""; public string DContact { get => _dContact; set => SetProperty(ref _dContact, value); }
    private string _dPhone = ""; public string DPhone { get => _dPhone; set => SetProperty(ref _dPhone, value); }
    private string _dEmail = ""; public string DEmail { get => _dEmail; set => SetProperty(ref _dEmail, value); }
    private string _dAddress = ""; public string DAddress { get => _dAddress; set => SetProperty(ref _dAddress, value); }
    private int _editId;

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var query = db.Contractors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(c => c.Name.Contains(SearchText) || (c.Inn != null && c.Inn.Contains(SearchText)));

        var list = await query.OrderBy(c => c.Name).ToListAsync();
        Contractors.Clear();
        foreach (var c in list) Contractors.Add(c);
    }

    [RelayCommand]
    private void OpenAddDialog()
    {
        IsEditMode = false; DName = ""; DInn = ""; DContact = ""; DPhone = ""; DEmail = ""; DAddress = "";
        IsDialogOpen = true;
    }

    [RelayCommand]
    private void OpenEditDialog(Contractor? contractor)
    {
        var target = contractor ?? SelectedContractor;
        if (target is null) return;
        IsEditMode = true; _editId = target.Id;
        DName = target.Name; DInn = target.Inn ?? "";
        DContact = target.ContactPerson ?? ""; DPhone = target.Phone ?? "";
        DEmail = target.Email ?? ""; DAddress = target.Address;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        if (IsEditMode)
        {
            var c = await db.Contractors.FindAsync(_editId);
            if (c is null) return;
            c.Name = DName; c.Inn = string.IsNullOrWhiteSpace(DInn) ? null : DInn;
            c.ContactPerson = DContact; c.Phone = DPhone; c.Email = DEmail; c.Address = DAddress;
            await db.SaveChangesAsync();
        }
        else
        {
            var c = new Contractor { Name = DName, Inn = string.IsNullOrWhiteSpace(DInn) ? null : DInn, ContactPerson = DContact, Phone = DPhone, Email = DEmail, Address = DAddress };
            db.Contractors.Add(c);
            await db.SaveChangesAsync();
        }
        IsDialogOpen = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Contractor? param)
    {
        var target = param ?? SelectedContractor;
        if (target is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        var c = await db.Contractors.FindAsync(target.Id);
        if (c is null) return;
        db.Contractors.Remove(c);
        await db.SaveChangesAsync();
        await LoadAsync();
    }
}
