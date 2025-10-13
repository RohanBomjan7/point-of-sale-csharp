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
    /// Displays the order number, date, items, and running totals.
    /// </summary>
    public partial class OrderSummaryControl : UserControl
    {
        /// <summary>
        /// The order currently bound to this summary control.
        /// </summary>
        private Order? _order;

        /// <summary>
        /// Creates a new <see cref="OrderSummaryControl"/>.
        /// </summary>
        public OrderSummaryControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Binds the control to a specific order and sets the order header.
        /// </summary>
        /// <param name="order">The order whose items/totals should be displayed.</param>
        /// <param name="orderNumber">The human-readable order number to show.</param>
        public void Bind(Order order, int orderNumber)
        {
            _order = order;

            // (set just the values; the labels come from XAML)
            OrderNumberText.Text = orderNumber.ToString();
            DateText.Text = DateTime.Now.ToShortDateString();

            Refresh();
        }

        /// <summary>
        /// Refreshes the item list and money totals from the bound order.
        /// Call this after items are added/removed or tax rate changes.
        /// </summary>
        public void Refresh()
        {
            if (_order is null) return;

            // Because Order is an ICollection&lt;IMenuItem&gt; (not observable),
            // reset the ItemsSource to force the ListView to redraw.
            ItemsList.ItemsSource = null;
            ItemsList.ItemsSource = _order.ToList();

            SubtotalText.Text = $"Subtotal: {_order.Subtotal:C}";
            TaxText.Text = $"Tax: {_order.Tax:C}";
            TotalText.Text = $"Total: {_order.Total:C}";
        }
    }
}

