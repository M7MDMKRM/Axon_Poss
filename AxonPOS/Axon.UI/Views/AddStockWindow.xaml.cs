using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Axon.UI.ViewModels;

namespace Axon.UI.Views
{
    public partial class AddStockWindow : Window
    {
        public InventoryStockLogViewModel? Result { get; private set; }

        public AddStockWindow()
        {
            InitializeComponent();
            if (System.Windows.Application.Current.MainWindow != null)
            {
                this.Owner = System.Windows.Application.Current.MainWindow;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtItemName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الصنف.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtQuantity.Text) || !int.TryParse(TxtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("يرجى إدخال كمية مضافة صحيحة.", "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Result = new InventoryStockLogViewModel
            {
                ItemName = TxtItemName.Text,
                DocNumber = $"STK-ADD-{new Random().Next(1000, 9999)}",
                QuantityAdded = qty,
                Date = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
            };

            DialogResult = true;
            Close();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}
