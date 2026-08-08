using System.Windows.Controls;
using Axon.UI.ViewModels;

namespace Axon.UI.Views
{
    public partial class BarcodeManagementView : UserControl
    {
        public BarcodeManagementView()
        {
            InitializeComponent();
            DataContext = new BarcodeManagementViewModel();
        }
    }
}
