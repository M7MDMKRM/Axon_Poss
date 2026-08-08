using System.Windows.Controls;
using Axon.UI.ViewModels;

namespace Axon.UI.Views
{
    public partial class ExpensesView : UserControl
    {
        public ExpensesView()
        {
            InitializeComponent();
            DataContext = new ExpensesViewModel();
        }
    }
}
