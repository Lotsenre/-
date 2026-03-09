using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Hazo.Data;
using Hazo.Services;
using Hazo.ViewModels;
using Hazo.Views;

namespace Hazo;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql("Host=localhost;Port=5432;Database=logiflow;Username=postgres;Password=root"));

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddTransient<IAuditService, AuditService>();

        services.AddTransient<LoginViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<UsersViewModel>();
        services.AddTransient<ProductsViewModel>();
        services.AddTransient<WarehouseViewModel>();
        services.AddTransient<OrdersViewModel>();
        services.AddTransient<RoutesViewModel>();
        services.AddTransient<VehiclesViewModel>();
        services.AddTransient<ContractorsViewModel>();
        services.AddTransient<ReportsViewModel>();

        services.AddTransient<ShellWindow>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (s, args) =>
        {
            System.IO.File.WriteAllText(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.log"),
                $"{DateTime.Now}\n{args.Exception}");
            MessageBox.Show(args.Exception.ToString(), "HAZO — Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        var shell = _serviceProvider.GetRequiredService<ShellWindow>();
        shell.Show();

        var nav = _serviceProvider.GetRequiredService<INavigationService>();
        nav.NavigateTo<LoginViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();
        base.OnExit(e);
    }
}
