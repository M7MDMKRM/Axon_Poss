using Axon.UI.Helpers;
using Axon.UI.ViewModels.Base;
using Axon.Application.Interfaces.Repositories;
using Axon.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Axon.UI.ViewModels
{
    public partial class ReportsViewModel : BaseViewModel
    {
        [ObservableProperty]
        private decimal _totalRevenue;

        [ObservableProperty]
        private decimal _averageOrderValue;

        [ObservableProperty]
        private decimal _netProfit;

        [ObservableProperty]
        private string _selectedDateRange = "آخر 30 يوم";

        public ObservableCollection<string> DateRanges { get; } = new()
        {
            "آخر 30 يوم",
            "آخر 7 أيام",
            "اليوم",
            "هذا الشهر",
            "كافة الأوقات"
        };

        public ObservableCollection<TopSellingItem> TopSellingItems { get; } = new();
        public ObservableCollection<CategoryBreakdownItem> CategoryBreakdowns { get; } = new();

        private readonly IRepository<Sale> _saleRepository;
        private readonly IRepository<Expense> _expenseRepository;
        private readonly IRepository<Product> _productRepository;

        public ReportsViewModel(
            IRepository<Sale> saleRepository,
            IRepository<Expense> expenseRepository,
            IRepository<Product> productRepository)
        {
            _saleRepository = saleRepository;
            _expenseRepository = expenseRepository;
            _productRepository = productRepository;

            Title = AppResources.GetString("Reports", "التقارير والتحليلات");

            _ = LoadDataAsync();
        }

        partial void OnSelectedDateRangeChanged(string value)
        {
            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            IsBusy = true;
            try
            {
                var sales = await _saleRepository.GetAllAsync();
                var expenses = await _expenseRepository.GetAllAsync();
                var products = await _productRepository.GetAllAsync();

                DateTime startDate = DateTime.MinValue;
                var now = DateTime.Now;

                switch (SelectedDateRange)
                {
                    case "اليوم":
                        startDate = DateTime.Today;
                        break;
                    case "آخر 7 أيام":
                        startDate = DateTime.Today.AddDays(-7);
                        break;
                    case "آخر 30 يوم":
                        startDate = DateTime.Today.AddDays(-30);
                        break;
                    case "هذا الشهر":
                        startDate = new DateTime(now.Year, now.Month, 1);
                        break;
                    case "كافة الأوقات":
                    default:
                        startDate = DateTime.MinValue;
                        break;
                }

                var filteredSales = sales.Where(s => s.Date >= startDate).ToList();
                var filteredExpenses = expenses.Where(e => e.ExpenseDate >= startDate).ToList();

                TotalRevenue = filteredSales.Sum(s => s.Total);
                AverageOrderValue = filteredSales.Count > 0 ? TotalRevenue / filteredSales.Count : 0m;
                var totalExpenses = filteredExpenses.Sum(e => e.Amount);
                NetProfit = TotalRevenue - totalExpenses;

                // Group line items by product
                TopSellingItems.Clear();
                var allLineItems = filteredSales.SelectMany(s => s.LineItems).ToList();
                var grouped = allLineItems.GroupBy(li => li.ProductId).ToList();

                foreach (var g in grouped)
                {
                    var prod = products.FirstOrDefault(p => p.Id == g.Key);
                    var name = prod != null && !string.IsNullOrEmpty(prod.NameAR) ? prod.NameAR : (prod?.NameEN ?? $"صنف #{g.Key}");
                    var sku = prod?.SKU ?? $"SKU-{g.Key}";
                    var qtySold = (int)g.Sum(x => x.Quantity);
                    var revenue = g.Sum(x => x.Quantity * x.UnitPrice);

                    TopSellingItems.Add(new TopSellingItem
                    {
                        Name = name,
                        Sku = sku,
                        Sold = qtySold,
                        Revenue = revenue
                    });
                }

                var sortedTop = TopSellingItems.OrderByDescending(x => x.Revenue).ToList();
                TopSellingItems.Clear();
                foreach (var item in sortedTop)
                {
                    TopSellingItems.Add(item);
                }

                // Category Breakdowns
                CategoryBreakdowns.Clear();
                var catGrouped = products.GroupBy(p => string.IsNullOrEmpty(p.Category?.NameAR) ? "أصناف عامة" : p.Category.NameAR);
                foreach (var cat in catGrouped)
                {
                    var catProdIds = cat.Select(p => p.Id).ToHashSet();
                    var catRev = allLineItems.Where(li => catProdIds.Contains(li.ProductId)).Sum(li => li.Quantity * li.UnitPrice);
                    var catPct = TotalRevenue > 0 ? (catRev / TotalRevenue) * 100m : 0m;

                    CategoryBreakdowns.Add(new CategoryBreakdownItem
                    {
                        CategoryName = cat.Key,
                        Revenue = catRev,
                        Percentage = (int)catPct
                    });
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ExportCsvAsync()
        {
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv",
                    FileName = $"AxonPOS_Report_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                    Title = "تصدير التقرير كملف CSV"
                };

                if (dialog.ShowDialog() == true)
                {
                    var sb = new StringBuilder();
                    // UTF-8 BOM for Excel compatibility
                    sb.Append('\uFEFF');
                    sb.AppendLine("تقرير التحليلات والمبيعات - Axon POS");
                    sb.AppendLine($"الفترة الزمنية,{SelectedDateRange}");
                    sb.AppendLine($"تاريخ التصدير,{DateTime.Now:yyyy/MM/dd HH:mm}");
                    sb.AppendLine();
                    sb.AppendLine($"إجمالي الإيرادات,{TotalRevenue:N2} ج.م,متوسط قيمة الطلب,{AverageOrderValue:N2} ج.م,صافي الربح,{NetProfit:N2} ج.م");
                    sb.AppendLine();
                    sb.AppendLine("اسم الصنف,رمز الصنف (SKU),الكمية المباعة,إجمالي الإيرادات (ج.م)");

                    foreach (var item in TopSellingItems)
                    {
                        sb.AppendLine($"\"{item.Name}\",\"{item.Sku}\",{item.Sold},{item.Revenue:N2}");
                    }

                    await File.WriteAllTextAsync(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("تم تصدير ملف CSV بنجاح!", "تصدير البيانات", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل تصدير CSV:\n{ex.Message}", "خطأ في التصدير", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task ExportPdfAsync()
        {
            try
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"AxonPOS_Report_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
                    Title = "حفظ التقرير كملف PDF"
                };

                if (dialog.ShowDialog() == true)
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        var printDialog = new PrintDialog();
                        var reportVisual = CreateReportVisualElement();
                        reportVisual.Measure(new Size(800, double.PositiveInfinity));
                        reportVisual.Arrange(new Rect(new Point(0, 0), reportVisual.DesiredSize));
                        reportVisual.UpdateLayout();

                        if (printDialog.ShowDialog() == true)
                        {
                            printDialog.PrintVisual(reportVisual, "AxonPOS Analytics Report");
                            MessageBox.Show("تمت عملية تصدير/طباعة التقرير بنجاح!", "تصدير PDF", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل تصدير PDF:\n{ex.Message}", "خطأ في التصدير", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private FrameworkElement CreateReportVisualElement()
        {
            var container = new Border
            {
                Width = 750,
                Background = Brushes.White,
                Padding = new Thickness(24),
                FlowDirection = FlowDirection.RightToLeft,
                SnapsToDevicePixels = true
            };

            var mainPanel = new StackPanel();

            // Header
            var txtTitle = new TextBlock
            {
                Text = "تقرير التحليلات والمبيعات - Axon POS",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                Margin = new Thickness(0, 0, 0, 4)
            };
            mainPanel.Children.Add(txtTitle);

            var txtSub = new TextBlock
            {
                Text = $"الفترة الزمنية: {SelectedDateRange} | تاريخ التقرير: {DateTime.Now:yyyy/MM/dd HH:mm}",
                FontSize = 12,
                Foreground = Brushes.DimGray,
                Margin = new Thickness(0, 0, 0, 20)
            };
            mainPanel.Children.Add(txtSub);

            // KPIs Summary Box
            var kpiBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(245, 245, 245)),
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 24)
            };
            var spKpis = new StackPanel { Orientation = Orientation.Horizontal };
            spKpis.Children.Add(new TextBlock { Text = $"إجمالي الإيرادات: {TotalRevenue:N2} ج.م   |   ", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Brushes.DarkGreen });
            spKpis.Children.Add(new TextBlock { Text = $"متوسط الطلب: {AverageOrderValue:N2} ج.م   |   ", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Brushes.DarkBlue });
            spKpis.Children.Add(new TextBlock { Text = $"صافي الربح: {NetProfit:N2} ج.م", FontSize = 14, FontWeight = FontWeights.Bold, Foreground = Brushes.DarkRed });
            kpiBorder.Child = spKpis;
            mainPanel.Children.Add(kpiBorder);

            // Table Header Title
            mainPanel.Children.Add(new TextBlock
            {
                Text = "جدول الأصناف الأكثر مبيعاً",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                Margin = new Thickness(0, 0, 0, 12)
            });

            // Data Table
            var grid = new Grid { Margin = new Thickness(0, 0, 0, 16) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });

            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            
            var h1 = new TextBlock { Text = "اسم الصنف", FontWeight = FontWeights.Bold, Foreground = Brushes.Black };
            var h2 = new TextBlock { Text = "رمز الصنف (SKU)", FontWeight = FontWeights.Bold, Foreground = Brushes.Black };
            var h3 = new TextBlock { Text = "الكمية المباعة", FontWeight = FontWeights.Bold, Foreground = Brushes.Black, HorizontalAlignment = HorizontalAlignment.Center };
            var h4 = new TextBlock { Text = "الإيرادات", FontWeight = FontWeights.Bold, Foreground = Brushes.Black, HorizontalAlignment = HorizontalAlignment.Left };

            Grid.SetColumn(h1, 0); Grid.SetRow(h1, 0); grid.Children.Add(h1);
            Grid.SetColumn(h2, 1); Grid.SetRow(h2, 0); grid.Children.Add(h2);
            Grid.SetColumn(h3, 2); Grid.SetRow(h3, 0); grid.Children.Add(h3);
            Grid.SetColumn(h4, 3); Grid.SetRow(h4, 0); grid.Children.Add(h4);

            int r = 1;
            foreach (var item in TopSellingItems)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var t1 = new TextBlock { Text = item.Name, Foreground = Brushes.Black, Margin = new Thickness(0, 4, 0, 4) };
                var t2 = new TextBlock { Text = item.Sku, Foreground = Brushes.DarkGray, Margin = new Thickness(0, 4, 0, 4) };
                var t3 = new TextBlock { Text = item.Sold.ToString(), Foreground = Brushes.Black, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 4) };
                var t4 = new TextBlock { Text = $"{item.Revenue:N2} ج.م", Foreground = Brushes.Black, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 4) };

                Grid.SetColumn(t1, 0); Grid.SetRow(t1, r); grid.Children.Add(t1);
                Grid.SetColumn(t2, 1); Grid.SetRow(t2, r); grid.Children.Add(t2);
                Grid.SetColumn(t3, 2); Grid.SetRow(t3, r); grid.Children.Add(t3);
                Grid.SetColumn(t4, 3); Grid.SetRow(t4, r); grid.Children.Add(t4);
                r++;
            }
            mainPanel.Children.Add(grid);

            // Footer
            mainPanel.Children.Add(new TextBlock
            {
                Text = "تم إنشاء التقرير آلياً عبر نظام Axon POS Enterprise",
                FontSize = 11,
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 20, 0, 0)
            });

            container.Child = mainPanel;
            return container;
        }
    }

    public class TopSellingItem
    {
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int Sold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CategoryBreakdownItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Percentage { get; set; }
    }
}
