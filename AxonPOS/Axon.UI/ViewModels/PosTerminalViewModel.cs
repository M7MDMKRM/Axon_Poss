using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using Axon.Application.Interfaces.Services;
using Axon.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Threading.Tasks;
using Axon.Application.Interfaces.Repositories;

namespace Axon.UI.ViewModels
{
    public partial class PosTerminalViewModel : BaseViewModel
    {
        private readonly ISalesService _salesService;
        private readonly IPrintService _printService;
        [ObservableProperty]
        private decimal _subtotal;

        [ObservableProperty]
        private decimal _tax;

        [ObservableProperty]
        private decimal _discount;

        public decimal Total => Math.Max(0, Subtotal + Tax - Discount);

        // Discount Modal Properties
        [ObservableProperty]
        private bool _isDiscountDialogOpen;

        [ObservableProperty]
        private decimal _discountInput;

        [ObservableProperty]
        private bool _isDiscountPercentage = true;

        // Receipt Modal Properties
        [ObservableProperty]
        private bool _isReceiptDialogOpen;

        [ObservableProperty]
        private int _receiptSaleId;

        [ObservableProperty]
        private DateTime _receiptDate = DateTime.Now;

        [ObservableProperty]
        private decimal _receiptSubtotal;

        [ObservableProperty]
        private decimal _receiptTax;

        [ObservableProperty]
        private decimal _receiptDiscount;

        [ObservableProperty]
        private decimal _receiptTotal;

        public ObservableCollection<CartItem> ReceiptItems { get; } = new();

        public ObservableCollection<ProductItem> Products { get; } = new();
        public ObservableCollection<CartItem> Cart { get; } = new();
        public ObservableCollection<string> Categories { get; } = new();

        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Category> _categoryRepository;

        public PosTerminalViewModel(ISalesService salesService, IPrintService printService, IRepository<Product> productRepository, IRepository<Category> categoryRepository)
        {
            _salesService = salesService;
            _printService = printService;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            
            Title = AppResources.GetString("PosTerminal", "POS Terminal");
            
            _ = LoadDataAsync();
        }

        [RelayCommand]
        private void OpenDiscountDialog()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Axon.UI.Views.DiscountWindow(Discount);
                if (dialog.ShowDialog() == true)
                {
                    if (dialog.IsPercentage)
                    {
                        Discount = Subtotal * (dialog.DiscountAmount / 100m);
                    }
                    else
                    {
                        Discount = dialog.DiscountAmount;
                    }
                    RecalculateTotals();
                }
            });
        }

        [RelayCommand]
        private async Task PrintCurrentReceiptAsync()
        {
            if (ReceiptSaleId > 0)
            {
                await _printService.PrintReceiptAsync(ReceiptSaleId);
            }
        }

        [RelayCommand]
        private void CloseReceiptDialog()
        {
            IsReceiptDialogOpen = false;
        }

        private async Task LoadDataAsync()
        {
            IsBusy = true;
            try
            {
                Categories.Clear();
                Products.Clear();
                Cart.Clear();
                
                Subtotal = 0;
                Tax = 0;
                Discount = 0;

                Categories.Add(AppResources.GetString("AllCategories", "جميع الأصناف"));
                
                var categories = await _categoryRepository.GetAllAsync();
                foreach (var category in categories)
                {
                    Categories.Add(string.IsNullOrEmpty(category.NameAR) ? category.NameEN : category.NameAR);
                }

                var products = await _productRepository.GetAllAsync();
                foreach (var p in products)
                {
                    Products.Add(new ProductItem 
                    { 
                        Id = p.Id,
                        Name = string.IsNullOrEmpty(p.NameAR) ? p.NameEN : p.NameAR, 
                        Sku = p.SKU, 
                        Price = p.SellingPrice, 
                        InStock = p.CurrentStock > 0 ? (int)p.CurrentStock : null,
                        OutOfStock = p.CurrentStock == 0,
                        ImageUrl = string.IsNullOrEmpty(p.ImagePath) ? "https://via.placeholder.com/150" : p.ImagePath
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void AddToCart(ProductItem product)
        {
            if (product == null || product.OutOfStock) return;

            var existingItem = Cart.FirstOrDefault(c => c.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                Cart.Add(new CartItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Sku = product.Sku,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            RecalculateTotals();
        }

        [RelayCommand]
        private void IncreaseQty(CartItem item)
        {
            if (item == null) return;
            item.Quantity++;
            RecalculateTotals();
        }

        [RelayCommand]
        private void DecreaseQty(CartItem item)
        {
            if (item == null) return;
            if (item.Quantity > 1)
            {
                item.Quantity--;
            }
            else
            {
                Cart.Remove(item);
            }
            RecalculateTotals();
        }

        [RelayCommand]
        private void ClearCart()
        {
            Cart.Clear();
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            Subtotal = Cart.Sum(x => x.TotalPrice);
            Tax = Subtotal * 0.085m;
            OnPropertyChanged(nameof(Total));
        }

        [RelayCommand]
        private async Task CheckoutAsync()
        {
            if (Cart.Count == 0) return;

            IsBusy = true;
            try
            {
                var sale = new Sale
                {
                    Date = DateTime.Now,
                    SubTotal = Subtotal,
                    TaxAmount = Tax,
                    DiscountAmount = Discount,
                    Status = "Completed",
                    CashierId = 1,
                };

                foreach (var item in Cart)
                {
                    sale.LineItems.Add(new SaleLineItem
                    {
                        ProductId = item.Id, 
                        Quantity = item.Quantity,
                        UnitPrice = item.Price
                    });
                }

                var processedSale = await _salesService.ProcessSaleAsync(sale);

                // Populate Receipt Modal
                ReceiptSaleId = processedSale.Id;
                ReceiptDate = processedSale.Date;
                ReceiptSubtotal = Subtotal;
                ReceiptTax = Tax;
                ReceiptDiscount = Discount;
                ReceiptTotal = Total;

                ReceiptItems.Clear();
                foreach (var item in Cart)
                {
                    ReceiptItems.Add(new CartItem
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Sku = item.Sku,
                        Price = item.Price,
                        Quantity = item.Quantity
                    });
                }

                IsReceiptDialogOpen = true;

                // Clear POS Cart
                Cart.Clear();
                RecalculateTotals();
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    public class ProductItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int? InStock { get; set; }
        public bool OutOfStock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        
        public string InStockDisplay => InStock.HasValue 
            ? string.Format(Axon.UI.Helpers.AppResources.GetString("InStockFormat", "In Stock: {0}"), InStock.Value)
            : string.Empty;
    }

    public class CartItem : ObservableObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (SetProperty(ref _quantity, value))
                {
                    OnPropertyChanged(nameof(TotalPrice));
                }
            }
        }

        public decimal Price { get; set; }
        public string Promo { get; set; } = string.Empty;
        public decimal? DiscountedPrice { get; set; }
        
        public decimal TotalPrice => DiscountedPrice ?? (Price * Quantity);
    }
}
