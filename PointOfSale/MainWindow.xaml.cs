using System.Text;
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
    /// Represents the main window of the Sub Hero Point of Sale (POS) system.
    /// <para>
    /// This class coordinates the user interface by binding a shared
    /// <see cref="Order"/> instance between the <see cref="MenuItemSelectionControl"/>
    /// (for adding items) and the <see cref="OrderSummaryControl"/> (for displaying totals).
    /// </para>
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// The current <see cref="Order"/> being edited or viewed in the POS.
        /// Each new order is assigned a unique number and timestamp automatically.
        /// </summary>
        private Order _order = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// Sets up event bindings so that both menu and summary controls share
        /// the same <see cref="Order"/> object.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Bind both controls to the same Order instance
            Menu.Bind(_order);
            Summary.Bind(_order);
        }

        /// <summary>
        /// Handles the "Cancel Order" button click.
        /// <para>
        /// Clears the current order by creating a brand-new <see cref="Order"/>
        /// (which automatically increments its order number and timestamp),
        /// and re-binds both controls to the new order instance.
        /// </para>
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click action.</param>
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            // Start a new order → new Number + new PlacedAt
            _order = new Order();

            // Re-bind the menu and summary controls
            Menu.Bind(_order);
            Summary.Bind(_order);
        }

        /// <summary>
        /// Handles the "Back to Menu" button click.
        /// <para>
        /// Currently a placeholder; future milestones may add
        /// screen navigation or submenu logic here.
        /// </para>
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click action.</param>
        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            // No-op (will be implemented in later milestone)
        }

        /// <summary>
        /// Handles the "Complete Order" button click.
        /// <para>
        /// Currently a placeholder; later milestones will implement
        /// checkout, payment, and receipt-generation behavior.
        /// </para>
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">Event data for the click action.</param>
        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            // No-op (will be implemented in later milestone)
        }
    }
}
