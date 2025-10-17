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
using SubHero.Data;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// Displays an order's header, items, and running totals via data binding.
    /// </summary>
    public partial class OrderSummaryControl : UserControl
    {
        public OrderSummaryControl()
        {
            InitializeComponent();
        }

        /// <summary>
        ///  Optional helper if you prefer to set DataContext in code.
        /// </summary>
        /// <param name="order">p</param>
        public void Bind(Order order)
        {
            DataContext = order;
        }

        /// <summary>
        /// Removes the clicked item from the bound order.
        /// Button.DataContext is the IMenuItem; control DataContext is the Order.
        /// </summary>
        /// <param name="sender">p</param>
        /// <param name="e">a</param>
        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not Order order) return;
            if (sender is not Button btn) return;
            if (btn.DataContext is not IMenuItem item) return;

            order.Remove(item);
        }
    }
}
