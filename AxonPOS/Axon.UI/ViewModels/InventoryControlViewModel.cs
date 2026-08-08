using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using Axon.Application.Interfaces.Services;
using Axon.Application.Interfaces.Repositories;
using Axon.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace Axon.UI.ViewModels
{
    public partial class InventoryControlViewModel : BaseViewModel
    {
        [ObservableProperty]
        private int _totalItemsCount;

        [ObservableProperty]
        private int _lowStockAlertsCount;

        [ObservableProperty]
        private int _pendingRestockCount;

        [ObservableProperty]
        private int _warehouseCapacity;

        [ObservableProperty]
        private string _entriesCountDisplay = string.Empty;

        private readonly IInventoryService _inventoryService;
        private readonly IRepository<Product> _productRepository;
        public ObservableCollection<InventoryItemModel> InventoryItems { get; } = new();

        public InventoryControlViewModel(IInventoryService inventoryService, IRepository<Product> productRepository)
        {
            _inventoryService = inventoryService;
            _productRepository = productRepository;
            Title = AppResources.GetString("InventoryControl", "Stock Control");

            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            IsBusy = true;
            try
            {
                InventoryItems.Clear();
                var products = await _productRepository.GetAllAsync();
                var productList = products.ToList();

                TotalItemsCount = productList.Count;
                LowStockAlertsCount = productList.Count(p => p.CurrentStock > 0 && p.CurrentStock < 10);
                PendingRestockCount = productList.Count(p => p.CurrentStock == 0);
                WarehouseCapacity = TotalItemsCount > 0 ? Math.Min(100, (TotalItemsCount * 100) / 500) : 0;
                EntriesCountDisplay = string.Format(AppResources.GetString("EntriesCountFormat", "{0} عناصر"), TotalItemsCount);

                foreach (var p in productList)
                {
                    string status = AppResources.GetString("Optimal", "Optimal");
                    string icon = "CheckCircle";
                    if (p.CurrentStock == 0)
                    {
                        status = AppResources.GetString("OutOfStock", "Out of Stock");
                        icon = "AlertCircle";
                    }
                    else if (p.CurrentStock < 10)
                    {
                        status = AppResources.GetString("LowStock", "Low Stock");
                        icon = "Alert";
                    }

                    InventoryItems.Add(new InventoryItemModel
                    {
                        Id = p.Id,
                        Sku = p.SKU,
                        Name = string.IsNullOrEmpty(p.NameAR) ? p.NameEN : p.NameAR,
                        Location = "Warehouse A",
                        CurrentStock = (int)p.CurrentStock,
                        RequiredStock = 50,
                        Status = status,
                        Icon = icon
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RestockItemAsync(InventoryItemModel item)
        {
            if (item == null) return;
            IsBusy = true;
            try
            {
                var product = await _productRepository.GetByIdAsync(item.Id);
                if (product != null)
                {
                    product.CurrentStock += 50;
                    await _productRepository.UpdateAsync(product);
                    await LoadDataAsync();
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    public class InventoryItemModel
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int RequiredStock { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }
}
