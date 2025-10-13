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
    /// Represents the main application window for the SubHero Point of Sale system.
    /// <para>
    /// This window serves as the top-level container that holds and coordinates
    /// the <see cref="MenuItemSelectionControl"/> and <see cref="OrderSummaryControl"/>.
    /// It maintains the current <see cref="Order"/> instance and connects both controls
    /// so that adding items from the menu updates the order summary.
    /// </para>
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// The current order being built by the cashier.
        /// </summary>
        private readonly Order _order = new();

        /// <summary>
        /// The sequential order number for display and tracking purposes.
        /// </summary>
        private int _orderNumber = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// Sets up event bindings between the menu and order summary controls.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            Menu.Bind(_order);
            Menu.ItemAdded += _ => Summary.Refresh();

            Summary.Bind(_order, _orderNumber);
        }

        /// <summary>
        /// Handles the Cancel Order button click.
        /// Clears the current order and refreshes the order summary display.
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            _order.Clear();
            Summary.Refresh();
        }

        /// <summary>
        /// Handles the Back to Menu button click.
        /// <para>
        /// Currently a placeholder for Milestone 5; real navigation
        /// or screen management logic will be implemented in later milestones.
        /// </para>
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            // No operation yet; to be implemented in a milestone 5.
        }

        /// <summary>
        /// Handles the Complete Order button click.
        /// <para>
        /// Currently a placeholder for Milestone 5. In future milestones,
        /// this will finalize the order and proceed to payment or receipt generation.
        /// </para>
        /// </summary>
        /// <param name="sender">The control that triggered the event.</param>
        /// <param name="e">The event data associated with the click event.</param>
        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            // No operation yet; to be implemented in a future milestone.
        }
    }
}
