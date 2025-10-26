using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Xml.Linq;
using SubHero.Data;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// Interaction logic for <see cref="OrderSummaryControl"/>.
    /// This control displays the current items in an <see cref="Order"/>,
    /// and allows users to edit or remove individual items.
    /// </summary>
    public partial class OrderSummaryControl : UserControl
    {
        /// <summary>
        /// The current order being displayed in the summary.
        /// </summary>
        private Order? _order;

        /// <summary>
        /// Raised when the user clicks the Edit button for an item in the order summary.
        /// The event parameter is the <see cref="IMenuItem"/> that should be edited.
        /// </summary>
        public event Action<IMenuItem>? EditRequested;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderSummaryControl"/> class.
        /// </summary>
        public OrderSummaryControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Binds the control to the specified <see cref="Order"/> object
        /// and sets the <see cref="FrameworkElement.DataContext"/> to enable XAML data bindings.
        /// </summary>
        /// <param name="order">The <see cref="Order"/> to display and modify.</param>
        public void Bind(Order order)
        {
            _order = order;
            DataContext = order;
        }

        /// <summary>
        /// Handles the Edit button click for a specific item.
        /// Raises the <see cref="EditRequested"/> event to notify the parent control.
        /// </summary>
        /// <param name="sender">The button that was clicked.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is IMenuItem item)
                EditRequested?.Invoke(item);
        }

        /// <summary>
        /// Handles the Remove button click for a specific item.
        /// Removes the selected <see cref="IMenuItem"/> from the current <see cref="Order"/>.
        /// </summary>
        /// <param name="sender">The button that was clicked.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private void OnRemoveClick(object sender, RoutedEventArgs e)
        {
            if (_order is null) return;
            if (sender is Button b && b.Tag is IMenuItem item)
                _order.Remove(item);
        }
    }
}
