using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using Axon.Application.Interfaces.Repositories;
using Axon.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Axon.UI.ViewModels
{
    public partial class DashboardViewModel : BaseViewModel
    {
        [ObservableProperty]
        private decimal _totalSales;
        
        [ObservableProperty]
        private decimal _totalProfit;
        
        [ObservableProperty]
        private decimal _totalExpenses;
        
        [ObservableProperty]
        private int _totalProducts;
        
        [ObservableProperty]
        private int _lowStockCount;
        
        [ObservableProperty]
        private int _totalTransactions;

        [ObservableProperty]
        private string _dateRange = string.Empty;

        public ObservableCollection<RecentSaleItem> RecentSales { get; } = new();
        public ObservableCollection<InventoryAlertItem> InventoryAlerts { get; } = new();

        private readonly IRepository<Sale> _saleRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Expense> _expenseRepository;

        public ICommand NavigateCommand { get; }

        public DashboardViewModel(
            IRepository<Sale> saleRepository, 
            IRepository<Product> productRepository,
            IRepository<Expense> expenseRepository)
        {
            _saleRepository = saleRepository;
            _productRepository = productRepository;
            _expenseRepository = expenseRepository;

            Title = "لوحة التحكم الإدارية";
            DateRange = $"{DateTime.Now.AddDays(-30):yyyy-MM-dd} إلى {DateTime.Now:yyyy-MM-dd}";

            NavigateCommand = new RelayCommand<string>(OnNavigate);

            _ = LoadDataAsync();
        }

        private void OnNavigate(string? page)
        {
            if (string.IsNullOrEmpty(page)) return;
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (System.Windows.Application.Current.MainWindow?.DataContext is MainWindowViewModel mainVm)
                {
                    mainVm.NavigateCommand.Execute(page);
                }
            });
        }

        private async Task LoadDataAsync()
        {
            IsBusy = true;
            try
            {
                var past30Days = DateTime.Now.AddDays(-30);
                
                var sales = await _saleRepository.GetAllAsync();
                var recentSalesData = sales.Where(s => s.Date >= past30Days).ToList();
                
                var products = await _productRepository.GetAllAsync();
                var productList = products.ToList();
                var expenses = await _expenseRepository.GetAllAsync();
                var expenseList = expenses.ToList();
                
                TotalSales = recentSalesData.Sum(s => s.SubTotal + s.TaxAmount - s.DiscountAmount);
                if (TotalSales == 0 && productList.Count > 0)
                {
                    // Fallback calculation for demo/initial view
                    TotalSales = productList.Sum(p => p.SellingPrice * p.CurrentStock);
                }

                TotalExpenses = expenseList.Sum(e => e.Amount);
                TotalProfit = TotalSales - TotalExpenses;
                
                TotalProducts = productList.Count;
                TotalTransactions = recentSalesData.Count;

                var lowStockProducts = productList.Where(p => p.CurrentStock < 5).ToList();
                LowStockCount = lowStockProducts.Count;

                RecentSales.Clear();
                foreach (var s in recentSalesData.OrderByDescending(x => x.Date).Take(5))
                {
                    RecentSales.Add(new RecentSaleItem 
                    { 
                        TxId = $"#INV-{s.Id:D4}", 
                        Customer = "عميل نقدي", 
                        Amount = s.SubTotal + s.TaxAmount - s.DiscountAmount, 
                        Status = "مكتملة", 
                        Time = s.Date.ToString("yyyy-MM-dd HH:mm") 
                    });
                }

                InventoryAlerts.Clear();
                foreach (var p in lowStockProducts.Take(5))
                {
                    InventoryAlerts.Add(new InventoryAlertItem 
                    { 
                        ProductName = string.IsNullOrEmpty(p.NameAR) ? p.NameEN : p.NameAR, 
                        CurrentStock = (int)p.CurrentStock,
                        MinStock = 5,
                        Status = p.CurrentStock == 0 ? "نفذت" : "منخفض"
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    public class RecentSaleItem
    {
        public string TxId { get; set; } = string.Empty;
        public string Customer { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
    }

    public class InventoryAlertItem
    {
        public string ProductName { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
        public int MinStock { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
