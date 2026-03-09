using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Hazo.Data;
using Hazo.Models;
using Hazo.Services;
using Hazo.ViewModels.Base;

namespace Hazo.ViewModels;

public partial class UsersViewModel : BaseViewModel
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;
    private readonly IAuthService _authService;
    private readonly IAuditService _auditService;

    public UsersViewModel(IDbContextFactory<AppDbContext> dbFactory, IAuthService authService, IAuditService auditService)
    {
        _dbFactory = dbFactory;
        _authService = authService;
        _auditService = auditService;
        _ = LoadAsync();
    }

    public ObservableCollection<User> Users { get; } = new();
    public ObservableCollection<Role> Roles { get; } = new();

    private User? _selectedUser;
    public User? SelectedUser { get => _selectedUser; set => SetProperty(ref _selectedUser, value); }

    private string _searchText = "";
    public string SearchText
    {
        get => _searchText;
        set { SetProperty(ref _searchText, value); _ = LoadAsync(); }
    }

    private int? _filterRoleId;
    public int? FilterRoleId
    {
        get => _filterRoleId;
        set { SetProperty(ref _filterRoleId, value); _ = LoadAsync(); }
    }

    // Поля диалога
    private bool _isDialogOpen;
    public bool IsDialogOpen { get => _isDialogOpen; set => SetProperty(ref _isDialogOpen, value); }
    private bool _isEditMode;
    public bool IsEditMode { get => _isEditMode; set => SetProperty(ref _isEditMode, value); }
    private string _dialogLogin = "";
    public string DialogLogin { get => _dialogLogin; set => SetProperty(ref _dialogLogin, value); }
    private string _dialogFullName = "";
    public string DialogFullName { get => _dialogFullName; set => SetProperty(ref _dialogFullName, value); }
    private string _dialogPassword = "";
    public string DialogPassword { get => _dialogPassword; set => SetProperty(ref _dialogPassword, value); }
    private int _dialogRoleId;
    public int DialogRoleId { get => _dialogRoleId; set => SetProperty(ref _dialogRoleId, value); }
    private int _editUserId;

    public int TotalCount => Users.Count;

    private async Task LoadAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var query = db.Users.Include(u => u.Role).AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(u => u.FullName.Contains(SearchText) || u.Login.Contains(SearchText));

        if (FilterRoleId.HasValue)
            query = query.Where(u => u.RoleId == FilterRoleId.Value);

        var list = await query.OrderBy(u => u.FullName).ToListAsync();

        if (Roles.Count == 0)
        {
            var roles = await db.Roles.ToListAsync();
            foreach (var r in roles) Roles.Add(r);
        }

        Users.Clear();
        foreach (var u in list) Users.Add(u);
        OnPropertyChanged(nameof(TotalCount));
    }

    [RelayCommand]
    private void OpenAddDialog()
    {
        IsEditMode = false;
        DialogLogin = "";
        DialogFullName = "";
        DialogPassword = "";
        DialogRoleId = Roles.FirstOrDefault()?.Id ?? 0;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private void OpenEditDialog(User? user)
    {
        var target = user ?? SelectedUser;
        if (target is null) return;
        IsEditMode = true;
        _editUserId = target.Id;
        DialogLogin = target.Login;
        DialogFullName = target.FullName;
        DialogPassword = "";
        DialogRoleId = target.RoleId;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task SaveUserAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (IsEditMode)
        {
            var user = await db.Users.FindAsync(_editUserId);
            if (user is null) return;
            user.Login = DialogLogin;
            user.FullName = DialogFullName;
            user.RoleId = DialogRoleId;
            if (!string.IsNullOrWhiteSpace(DialogPassword))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(DialogPassword);
            await db.SaveChangesAsync();
            await _auditService.LogAsync(_authService.CurrentUser?.Id, "UPDATE", "users", user.Id, $"Обновлён пользователь {user.Login}");
        }
        else
        {
            var user = new User
            {
                Login = DialogLogin,
                FullName = DialogFullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(DialogPassword),
                RoleId = DialogRoleId
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            await _auditService.LogAsync(_authService.CurrentUser?.Id, "INSERT", "users", user.Id, $"Создан пользователь {user.Login}");
        }

        IsDialogOpen = false;
        await LoadAsync();
    }

    [RelayCommand]
    private async Task ToggleActiveAsync(User? param)
    {
        var target = param ?? SelectedUser;
        if (target is null) return;
        await using var db = await _dbFactory.CreateDbContextAsync();
        var user = await db.Users.FindAsync(target.Id);
        if (user is null) return;
        user.IsActive = !user.IsActive;
        await db.SaveChangesAsync();
        await _auditService.LogAsync(_authService.CurrentUser?.Id, "UPDATE", "users", user.Id,
            user.IsActive ? "Активирован" : "Деактивирован");
        await LoadAsync();
    }
}
