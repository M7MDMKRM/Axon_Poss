using Axon.UI.ViewModels.Base;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace Axon.UI.ViewModels
{
    public class BarcodeManagementViewModel : BaseViewModel
    {
        // ===== Header =====
        private string _dateFrom = "2026-08-01";
        public string DateFrom { get => _dateFrom; set { _dateFrom = value; OnPropertyChanged(); } }

        private string _dateTo = "2026-08-31";
        public string DateTo { get => _dateTo; set { _dateTo = value; OnPropertyChanged(); } }

        // ===== Barcode Type Toggle =====
        private bool _isBarcodeMode = true;
        public bool IsBarcodeMode { get => _isBarcodeMode; set { _isBarcodeMode = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsQRMode)); } }
        public bool IsQRMode { get => !_isBarcodeMode; set { _isBarcodeMode = !value; OnPropertyChanged(); OnPropertyChanged(nameof(IsBarcodeMode)); } }

        // ===== Product Info =====
        private string _selectedProduct = "سويتش سيسكو 24 هاتف ديجيتال (CIS-CBS110-24T)";
        public string SelectedProduct { get => _selectedProduct; set { _selectedProduct = value; OnPropertyChanged(); } }

        private string _productName = "سويتش سيسكو 24 هاتف ديجيتات";
        public string ProductName { get => _productName; set { _productName = value; OnPropertyChanged(); } }

        // ===== Label Settings =====
        private int _labelWidth = 75;
        public int LabelWidth { get => _labelWidth; set { _labelWidth = value; OnPropertyChanged(); } }

        private int _labelHeight = 18;
        public int LabelHeight { get => _labelHeight; set { _labelHeight = value; OnPropertyChanged(); } }

        private int _rowCount = 5;
        public int RowCount { get => _rowCount; set { _rowCount = value; OnPropertyChanged(); } }

        private int _labelCount = 12;
        public int LabelCount { get => _labelCount; set { _labelCount = value; OnPropertyChanged(); } }

        private int _fontSize = 9;
        public int FontSize { get => _fontSize; set { _fontSize = value; OnPropertyChanged(); } }

        private int _symbolHeight = 12;
        public int SymbolHeight { get => _symbolHeight; set { _symbolHeight = value; OnPropertyChanged(); } }

        // ===== Display Options =====
        private bool _showProductName = true;
        public bool ShowProductName { get => _showProductName; set { _showProductName = value; OnPropertyChanged(); } }

        private bool _showBrandName = true;
        public bool ShowBrandName { get => _showBrandName; set { _showBrandName = value; OnPropertyChanged(); } }

        private bool _showCategoryName = true;
        public bool ShowCategoryName { get => _showCategoryName; set { _showCategoryName = value; OnPropertyChanged(); } }

        private bool _showSerialNumber = true;
        public bool ShowSerialNumber { get => _showSerialNumber; set { _showSerialNumber = value; OnPropertyChanged(); } }

        // ===== State =====
        private bool _hasGenerated = false;
        public bool HasGenerated { get => _hasGenerated; set { _hasGenerated = value; OnPropertyChanged(); } }

        // ===== Preview Info =====
        public string BarcodeTypeDisplay => IsBarcodeMode ? "Barcode" : "QR Code";
        public string ProductCode => "CIS-CBS110-24T";

        // ===== Commands =====
        public ICommand GenerateCommand { get; }
        public ICommand PrintNowCommand { get; }
        public ICommand SetBarcodeMode { get; }
        public ICommand SetQRMode { get; }

        public BarcodeManagementViewModel()
        {
            GenerateCommand = new RelayCommand(DoGenerate);
            PrintNowCommand = new RelayCommand(DoPrint);
            SetBarcodeMode = new RelayCommand(DoSetBarcode);
            SetQRMode = new RelayCommand(DoSetQR);
        }

        private void DoGenerate() { HasGenerated = true; }
        private void DoPrint() { }
        private void DoSetBarcode() { IsBarcodeMode = true; }
        private void DoSetQR() { IsBarcodeMode = false; }
    }
}
