using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SubHero.PointOfSale.ItemScreens
{
    public partial class PaymentControl : UserControl
    {
        public PaymentControl() { InitializeComponent(); }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.BackToMenu_Click(sender, e);
        }

        private void Finalize_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not PaymentViewModel vm) return;

            vm.PrintAndPersistReceipt();
            MessageBox.Show("Receipt printed to receipts.txt.\nClick OK to start a new order.", "Payment Complete");

            // Start a brand new order with a NEW number
            (Window.GetWindow(this) as MainWindow)?.StartNewOrderAfterPayment();
        }
    }
}

