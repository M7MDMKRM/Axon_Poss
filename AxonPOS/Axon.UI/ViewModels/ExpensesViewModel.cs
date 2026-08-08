using Axon.UI.ViewModels.Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Axon.UI.ViewModels
{
    public partial class ExpensesViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _dateFrom = "2026-08-01";

        [ObservableProperty]
        private string _dateTo = "2026-08-31";

        [ObservableProperty]
        private int _totalExpensesCount;

        [ObservableProperty]
        private decimal _totalExpensesAmount;

        [ObservableProperty]
        private ObservableCollection<ExpenseItemViewModel> _expenses = new();

        [ObservableProperty]
        private ObservableCollection<ExpenseItemViewModel> _filteredExpenses = new();

        public ICommand AddExpenseCommand { get; }
        public ICommand SearchCommand { get; }

        public ExpensesViewModel()
        {
            AddExpenseCommand = new RelayCommand(OnAddExpense);
            SearchCommand = new RelayCommand(OnSearch);

            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Initial empty data list as requested (can add placeholder rows if user wants or keep it clean/empty)
            // Let's create an empty collection, but populate Total metrics for layout completeness
            Expenses = new ObservableCollection<ExpenseItemViewModel>();
            FilteredExpenses = new ObservableCollection<ExpenseItemViewModel>();
            
            TotalExpensesCount = 0;
            TotalExpensesAmount = 0;
        }

        private void OnAddExpense()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Axon.UI.Views.AddExpenseWindow();
                if (dialog.ShowDialog() == true && dialog.Result != null)
                {
                    Expenses.Add(dialog.Result);
                    OnSearch();
                }
            });
        }

        private void OnSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredExpenses = new ObservableCollection<ExpenseItemViewModel>(Expenses);
            }
            else
            {
                var filtered = Expenses.Where(x => 
                    x.DocNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    x.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
                FilteredExpenses = new ObservableCollection<ExpenseItemViewModel>(filtered);
            }
            
            TotalExpensesCount = FilteredExpenses.Count;
            TotalExpensesAmount = FilteredExpenses.Sum(x => x.Amount);
        }
    }

    public class ExpenseItemViewModel
    {
        public string DocNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
