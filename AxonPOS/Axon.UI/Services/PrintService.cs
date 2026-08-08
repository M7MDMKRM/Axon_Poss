using Axon.Application.Interfaces.Repositories;
using Axon.Application.Interfaces.Services;
using Axon.Domain.Entities;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Axon.UI.Services
{
    public class PrintService : IPrintService
    {
        private readonly IRepository<Sale> _saleRepository;

        public PrintService(IRepository<Sale> saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task PrintReceiptAsync(int saleId)
        {
            Sale? sale = null;
            try
            {
                sale = await _saleRepository.GetByIdAsync(saleId);
            }
            catch
            {
                // Fallback
            }

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    var printDialog = new PrintDialog();
                    if (printDialog.ShowDialog() == true)
                    {
                        var receiptElement = CreateReceiptVisualElement(sale, saleId);
                        
                        // Measure and arrange element for visual rendering
                        receiptElement.Measure(new Size(printDialog.PrintableAreaWidth > 0 ? printDialog.PrintableAreaWidth : 350, double.PositiveInfinity));
                        receiptElement.Arrange(new Rect(new Point(0, 0), receiptElement.DesiredSize));
                        receiptElement.UpdateLayout();

                        printDialog.PrintVisual(receiptElement, $"AxonPOS_Receipt_#{saleId}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Printing failed: {ex.Message}");
                }
            });
        }

        private FrameworkElement CreateReceiptVisualElement(Sale? sale, int saleId)
        {
            var container = new Border
            {
                Width = 340,
                Background = Brushes.White,
                Padding = new Thickness(16),
                FlowDirection = FlowDirection.RightToLeft,
                SnapsToDevicePixels = true
            };

            var mainPanel = new StackPanel();

            // Header Icon / Title
            var txtTitle = new TextBlock
            {
                Text = "Axon POS Store",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            };
            mainPanel.Children.Add(txtTitle);

            var txtSubTitle = new TextBlock
            {
                Text = $"فاتورة مبيعات - POS Receipt\nرقم الفاتورة: #{saleId}\nالتاريخ: {DateTime.Now:yyyy/MM/dd HH:mm}",
                FontSize = 12,
                Foreground = Brushes.DarkGray,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            mainPanel.Children.Add(txtSubTitle);

            // Separator
            mainPanel.Children.Add(new Border { Height = 1, Background = Brushes.LightGray, Margin = new Thickness(0, 0, 0, 12) });

            // Items Grid
            var gridItems = new Grid { Margin = new Thickness(0, 0, 0, 12) };
            gridItems.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gridItems.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            gridItems.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });

            gridItems.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            
            var headerName = new TextBlock { Text = "الصنف", FontWeight = FontWeights.Bold, Foreground = Brushes.Black, FontSize = 12 };
            var headerQty = new TextBlock { Text = "الكمية", FontWeight = FontWeights.Bold, Foreground = Brushes.Black, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center };
            var headerPrice = new TextBlock { Text = "السعر", FontWeight = FontWeights.Bold, Foreground = Brushes.Black, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Left };

            Grid.SetColumn(headerName, 0); Grid.SetRow(headerName, 0); gridItems.Children.Add(headerName);
            Grid.SetColumn(headerQty, 1); Grid.SetRow(headerQty, 0); gridItems.Children.Add(headerQty);
            Grid.SetColumn(headerPrice, 2); Grid.SetRow(headerPrice, 0); gridItems.Children.Add(headerPrice);

            int rowIndex = 1;
            if (sale != null && sale.LineItems != null && sale.LineItems.Count > 0)
            {
                foreach (var item in sale.LineItems)
                {
                    gridItems.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                    
                    var productName = item.Product != null && !string.IsNullOrEmpty(item.Product.NameAR) ? item.Product.NameAR : $"صنف #{item.ProductId}";
                    var txtName = new TextBlock { Text = productName, Foreground = Brushes.Black, FontSize = 12, Margin = new Thickness(0, 4, 0, 4) };
                    var txtQty = new TextBlock { Text = item.Quantity.ToString(), Foreground = Brushes.Black, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 4) };
                    var txtLineTotal = new TextBlock { Text = $"{(item.Quantity * item.UnitPrice):N2} ج.م", Foreground = Brushes.Black, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 4) };

                    Grid.SetColumn(txtName, 0); Grid.SetRow(txtName, rowIndex); gridItems.Children.Add(txtName);
                    Grid.SetColumn(txtQty, 1); Grid.SetRow(txtQty, rowIndex); gridItems.Children.Add(txtQty);
                    Grid.SetColumn(txtLineTotal, 2); Grid.SetRow(txtLineTotal, rowIndex); gridItems.Children.Add(txtLineTotal);
                    rowIndex++;
                }
            }
            mainPanel.Children.Add(gridItems);

            // Separator
            mainPanel.Children.Add(new Border { Height = 1, Background = Brushes.LightGray, Margin = new Thickness(0, 0, 0, 12) });

            // Totals Section
            decimal subTotal = sale?.SubTotal ?? 0m;
            decimal tax = sale?.TaxAmount ?? 0m;
            decimal discount = sale?.DiscountAmount ?? 0m;
            decimal total = sale?.Total ?? (subTotal + tax - discount);

            var spTotals = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 0, 16) };
            spTotals.Children.Add(new TextBlock { Text = $"الإجمالي الفرعي: {subTotal:N2} ج.م", Foreground = Brushes.DarkSlateGray, FontSize = 12, Margin = new Thickness(0, 2, 0, 2) });
            spTotals.Children.Add(new TextBlock { Text = $"الضريبة: {tax:N2} ج.م", Foreground = Brushes.DarkSlateGray, FontSize = 12, Margin = new Thickness(0, 2, 0, 2) });
            spTotals.Children.Add(new TextBlock { Text = $"الخصم: -{discount:N2} ج.م", Foreground = Brushes.Red, FontSize = 12, Margin = new Thickness(0, 2, 0, 2) });
            spTotals.Children.Add(new TextBlock { Text = $"الصافي الإجمالي: {total:N2} ج.م", Foreground = Brushes.DarkGreen, FontSize = 16, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 6, 0, 2) });
            
            mainPanel.Children.Add(spTotals);

            // Footer
            var txtFooter = new TextBlock
            {
                Text = "شكراً لتسوقكم معنا!\nAxon POS System",
                FontSize = 11,
                Foreground = Brushes.Gray,
                TextAlignment = TextAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 12, 0, 0)
            };
            mainPanel.Children.Add(txtFooter);

            container.Child = mainPanel;
            return container;
        }

        public Task PrintReportAsync(string reportName, object data)
        {
            Debug.WriteLine($"Printing report: {reportName}");
            return Task.CompletedTask;
        }
    }
}
