using System.Windows;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Axon.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Axon.Application.Interfaces.Services;
using Axon.Infrastructure.Services;

namespace Axon.UI
{
    public partial class App : System.Windows.Application
    {
        public static IHost? AppHost { get; private set; }

        public App()
        {
            this.DispatcherUnhandledException += (s, args) =>
            {
                System.IO.File.WriteAllText("crash_log.txt", args.Exception.ToString());
                MessageBox.Show($"حدث خطأ: {args.Exception.Message}\n\nالتفاصيل كاملة تم حفظها في crash_log.txt", "خطأ في التطبيق", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
            AppDomain.CurrentDomain.UnhandledException += (s, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    System.IO.File.WriteAllText("crash_log.txt", ex.ToString());
                }
            };
            InitializeHost();
        }

        private static void InitializeHost()
        {
            var configService = new DatabaseConfigService();
            var connectionString = configService.GetConnectionString();

            AppHost = Host.CreateDefaultBuilder()
                .ConfigureServices((hostContext, services) =>
                {
                    // Add Services
                    services.AddSingleton<IDatabaseConfigService>(configService);

                    // Add DbContext with transient lifetime to avoid root provider scope exceptions
                    services.AddDbContext<AxonDbContext>(options =>
                    {
                        if (connectionString.Contains(".db", StringComparison.OrdinalIgnoreCase))
                        {
                            options.UseSqlite(connectionString);
                        }
                        else
                        {
                            options.UseSqlServer(connectionString);
                        }
                    }, ServiceLifetime.Transient, ServiceLifetime.Transient);

                    // Add Views
                    services.AddTransient<MainWindow>();
                    services.AddTransient<Axon.UI.Views.LoginView>();
                    services.AddTransient<Axon.UI.Views.DashboardView>();
                    services.AddTransient<Axon.UI.Views.ProductManagementView>();
                    services.AddTransient<Axon.UI.Views.CategoryManagementView>();
                    services.AddTransient<Axon.UI.Views.BarcodeManagementView>();
                    services.AddTransient<Axon.UI.Views.ExpensesView>();
                    services.AddTransient<Axon.UI.Views.ProfitLossView>();
                    services.AddTransient<Axon.UI.Views.AddStockWindow>();
                    services.AddTransient<Axon.UI.Views.PosTerminalView>();
                    services.AddTransient<Axon.UI.Views.InventoryControlView>();
                    services.AddTransient<Axon.UI.Views.DatabaseSetupWindow>();

                    // Add ViewModels
                    services.AddTransient<Axon.UI.ViewModels.MainWindowViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.LoginViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.DashboardViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.ProductManagementViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.PosTerminalViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.InventoryControlViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.CategoryManagementViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.BarcodeManagementViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.ExpensesViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.ProfitLossViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.ReportsViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.SettingsViewModel>();
                    services.AddTransient<Axon.UI.ViewModels.DatabaseSetupViewModel>();
                    
                    // Add Repositories & Business Services
                    services.AddTransient(typeof(Axon.Application.Interfaces.Repositories.IRepository<>), typeof(Axon.Infrastructure.Data.Repositories.Repository<>));
                    services.AddTransient<Axon.Application.Interfaces.Services.IAuthenticationService, Axon.Infrastructure.Services.AuthenticationService>();
                    services.AddTransient<Axon.Application.Interfaces.Services.ISalesService, Axon.Infrastructure.Services.SalesService>();
                    services.AddTransient<Axon.Application.Interfaces.Services.IInventoryService, Axon.Infrastructure.Services.InventoryService>();
                    services.AddTransient<Axon.Application.Interfaces.Services.IPrintService, Axon.UI.Services.PrintService>();
                    services.AddTransient<Axon.Application.Interfaces.Services.IBarcodeService, Axon.Infrastructure.Services.BarcodeService>();
                    services.AddTransient<Axon.Application.Interfaces.Services.IBackupService, Axon.Infrastructure.Services.BackupService>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost!.StartAsync();

            var configService = AppHost.Services.GetRequiredService<IDatabaseConfigService>();
            var connStr = configService.GetConnectionString();

            var testResult = await configService.TestConnectionAsync(connStr);

            if (!testResult.Success)
            {
                // Connection failed -> Open Configuration Mode
                var setupVm = AppHost.Services.GetRequiredService<Axon.UI.ViewModels.DatabaseSetupViewModel>();
                var setupWindow = new Axon.UI.Views.DatabaseSetupWindow(setupVm);
                
                var dialogResult = setupWindow.ShowDialog();
                if (dialogResult != true)
                {
                    // User closed window without completing setup
                    Shutdown();
                    return;
                }

                // Re-initialize Host with updated connection string
                await AppHost.StopAsync();
                AppHost.Dispose();
                InitializeHost();
                await AppHost.StartAsync();
            }

            // Ensure Database is Created & Seeded cleanly
            try
            {
                using (var scope = AppHost.Services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AxonDbContext>();
                    await dbContext.Database.EnsureCreatedAsync();
                }
            }
            catch
            {
                // Fallback to Setup window if database initialization fails
                var setupVm = AppHost.Services.GetRequiredService<Axon.UI.ViewModels.DatabaseSetupViewModel>();
                var setupWindow = new Axon.UI.Views.DatabaseSetupWindow(setupVm);
                setupWindow.ShowDialog();
            }

            var startupWindow = AppHost.Services.GetRequiredService<Axon.UI.Views.LoginView>();
            startupWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (AppHost != null)
            {
                await AppHost.StopAsync();
                AppHost.Dispose();
            }
            base.OnExit(e);
        }
    }
}
