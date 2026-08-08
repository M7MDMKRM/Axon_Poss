using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using Axon.Application.Interfaces.Services;
using Axon.Application.Interfaces.Repositories;
using Axon.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace Axon.UI.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _legalStoreName = AppResources.GetString("DefaultStoreName", "Axon POS Store");

        [ObservableProperty]
        private string _displayName = AppResources.GetString("DefaultTerminalName", "Axon POS Terminal 01");

        [ObservableProperty]
        private string _registrationNumber = "REG-00000-AXON";

        [ObservableProperty]
        private string _primaryAddress = "";

        [ObservableProperty]
        private string _city = "";

        [ObservableProperty]
        private string _state = "";

        [ObservableProperty]
        private string _postal = "";

        [ObservableProperty]
        private string _supportEmail = "support@axonpos.com";

        [ObservableProperty]
        private string _supportPhone = "";

        [ObservableProperty]
        private bool _isAcceptingOrders = true;

        // Database Configuration Properties
        [ObservableProperty]
        private string _serverName = ".\\SQLEXPRESS";

        [ObservableProperty]
        private string _databaseName = "AxonPOS";

        [ObservableProperty]
        private bool _useWindowsAuth = true;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _isAdvancedMode;

        [ObservableProperty]
        private string _fullConnectionString = string.Empty;

        [ObservableProperty]
        private string _dbStatusMessage = string.Empty;

        [ObservableProperty]
        private bool _isDbSuccessStatus;

        [ObservableProperty]
        private bool _isDbStatusVisible;

        // User Management Properties
        [ObservableProperty]
        private bool _isAddUserDialogOpen;

        [ObservableProperty]
        private string _newUsername = string.Empty;

        [ObservableProperty]
        private string _newUserPassword = string.Empty;

        [ObservableProperty]
        private RoleModel? _selectedRole;

        public ObservableCollection<UserModel> Users { get; } = new();
        public ObservableCollection<RoleModel> Roles { get; } = new();

        private readonly IBackupService _backupService;
        private readonly IRepository<SystemSetting> _systemSettingRepository;
        private readonly IDatabaseConfigService _databaseConfigService;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Role> _roleRepository;

        public SettingsViewModel(
            IBackupService backupService, 
            IRepository<SystemSetting> systemSettingRepository, 
            IDatabaseConfigService databaseConfigService,
            IRepository<User> userRepository,
            IRepository<Role> roleRepository)
        {
            _backupService = backupService;
            _systemSettingRepository = systemSettingRepository;
            _databaseConfigService = databaseConfigService;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            Title = AppResources.GetString("Settings", "System Settings");

            LoadDatabaseConfig();
            _ = LoadSettingsAsync();
            _ = LoadUsersAndRolesAsync();
        }

        private async Task LoadUsersAndRolesAsync()
        {
            try
            {
                Roles.Clear();
                var dbRoles = await _roleRepository.GetAllAsync();
                if (dbRoles.Count == 0)
                {
                    var adminRole = await _roleRepository.AddAsync(new Role { Name = "مدير النظام (Admin)", Description = "صلاحيات كاملة للتحكم بالنظام" });
                    var cashierRole = await _roleRepository.AddAsync(new Role { Name = "كاشير (Cashier)", Description = "صلاحيات نقطة البيع والمبيعات فقط" });
                    var managerRole = await _roleRepository.AddAsync(new Role { Name = "مدير مخزن (Inventory Manager)", Description = "صلاحيات إدارة المنتجات والمخزون" });
                    dbRoles = new[] { adminRole, cashierRole, managerRole };
                }

                foreach (var r in dbRoles)
                {
                    Roles.Add(new RoleModel { Id = r.Id, Name = r.Name });
                }
                SelectedRole = Roles.FirstOrDefault();

                Users.Clear();
                var dbUsers = await _userRepository.GetAllAsync();
                foreach (var u in dbUsers)
                {
                    var roleName = dbRoles.FirstOrDefault(r => r.Id == u.RoleId)?.Name ?? "عام";
                    Users.Add(new UserModel
                    {
                        Id = u.Id,
                        Username = u.Username,
                        RoleName = roleName,
                        IsActive = u.IsActive
                    });
                }
            }
            catch
            {
                // Soft fallback if DB uninitialized
            }
        }

        [RelayCommand]
        private void OpenAddUserDialog()
        {
            NewUsername = string.Empty;
            NewUserPassword = string.Empty;
            SelectedRole = Roles.FirstOrDefault();
            IsAddUserDialogOpen = true;
        }

        [RelayCommand]
        private void CloseAddUserDialog()
        {
            IsAddUserDialogOpen = false;
        }

        [RelayCommand]
        private async Task SaveUserAsync()
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || SelectedRole == null) return;

            IsBusy = true;
            try
            {
                var newUser = new User
                {
                    Username = NewUsername,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(string.IsNullOrWhiteSpace(NewUserPassword) ? "123456" : NewUserPassword),
                    RoleId = SelectedRole.Id,
                    IsActive = true
                };

                await _userRepository.AddAsync(newUser);
                IsAddUserDialogOpen = false;
                await LoadUsersAndRolesAsync();
            }
            catch (System.Exception ex)
            {
                DbStatusMessage = $"فشل إضافة المستخدم: {ex.Message}";
                IsDbStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void LoadDatabaseConfig()
        {
            try
            {
                var connStr = _databaseConfigService.GetConnectionString();
                if (!string.IsNullOrWhiteSpace(connStr))
                {
                    FullConnectionString = connStr;
                }
            }
            catch
            {
                // Fallback
            }
        }

        private string GetActiveConnectionString()
        {
            return _databaseConfigService.BuildConnectionString(
                ServerName,
                DatabaseName,
                UseWindowsAuth,
                Username,
                Password,
                IsAdvancedMode ? FullConnectionString : null
            );
        }

        [RelayCommand]
        private void SetLocalExpressSample()
        {
            IsAdvancedMode = true;
            FullConnectionString = "Data Source=.\\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"AxonPOS\";Command Timeout=0";
        }

        [RelayCommand]
        private void SetCloudDbSample()
        {
            IsAdvancedMode = true;
            FullConnectionString = "Data Source=db42178.public.databaseasp.net;Initial Catalog=db42178;Persist Security Info=False;User ID=db42178;Password=your_password;Pooling=False;MultipleActiveResultSets=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True;Application Name=AxonPOS;Command Timeout=0";
        }

        [RelayCommand]
        private async Task TestDbConnectionAsync()
        {
            IsBusy = true;
            IsDbStatusVisible = false;
            try
            {
                var connStr = GetActiveConnectionString();
                var result = await _databaseConfigService.TestConnectionAsync(connStr);
                DbStatusMessage = result.Message;
                IsDbSuccessStatus = result.Success;
                IsDbStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveDbConnectionAsync()
        {
            IsBusy = true;
            IsDbStatusVisible = false;
            try
            {
                var connStr = GetActiveConnectionString();
                _databaseConfigService.SaveConnectionString(connStr);
                DbStatusMessage = "تم حفظ إعدادات اتصال قاعدة البيانات بنجاح.";
                IsDbSuccessStatus = true;
                IsDbStatusVisible = true;
            }
            catch (System.Exception ex)
            {
                DbStatusMessage = $"فشل الحفظ: {ex.Message}";
                IsDbSuccessStatus = false;
                IsDbStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CreateAndMigrateDbAsync()
        {
            IsBusy = true;
            IsDbStatusVisible = false;
            try
            {
                var connStr = GetActiveConnectionString();
                var result = await _databaseConfigService.CreateAndMigrateDatabaseAsync(connStr);
                if (result.Success)
                {
                    _databaseConfigService.SaveConnectionString(connStr);
                }
                DbStatusMessage = result.Message;
                IsDbSuccessStatus = result.Success;
                IsDbStatusVisible = true;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadSettingsAsync()
        {
            IsBusy = true;
            try
            {
                var settings = await _systemSettingRepository.GetAllAsync();
                var storeName = settings.FirstOrDefault(s => s.Key == "LegalStoreName");
                if (storeName != null && !string.IsNullOrEmpty(storeName.Value))
                {
                    LegalStoreName = storeName.Value;
                }
            }
            catch
            {
                // Soft fallback if DB is uninitialized
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveSettingsAsync()
        {
            IsBusy = true;
            try
            {
                var settings = await _systemSettingRepository.GetAllAsync();
                var storeName = settings.FirstOrDefault(s => s.Key == "LegalStoreName");
                if (storeName == null)
                {
                    await _systemSettingRepository.AddAsync(new SystemSetting { Key = "LegalStoreName", Value = LegalStoreName });
                }
                else
                {
                    storeName.Value = LegalStoreName;
                    await _systemSettingRepository.UpdateAsync(storeName);
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task BackupDatabaseAsync()
        {
            IsBusy = true;
            try
            {
                var path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "AxonPOSBackup.bak");
                await _backupService.BackupDatabaseAsync(path);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    public class UserModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class RoleModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
