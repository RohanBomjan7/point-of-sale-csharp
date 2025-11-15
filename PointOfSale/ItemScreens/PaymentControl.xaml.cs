using System;
using System.Windows;
using System.Windows.Controls;
using SubHero.Data;

namespace SubHero.PointOfSale.ItemScreens
{
    /// <summary>
    /// Payment screen user control.
    /// Hosts the payment form (via <see cref="PaymentViewModel"/>) on the left
    /// and a live order summary on the right.
    /// </summary>
    public partial class PaymentControl : UserControl
    {
        /// <summary>
        /// The current order associated with this payment screen.
        /// Assigned in <see cref="Bind(Order)"/>.
        /// </summary>
        private Order? _order;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentControl"/> class.
        /// </summary>
        public PaymentControl() => InitializeComponent();

        /// <summary>
        /// Binds the control to the specified <see cref="Order"/>.
        /// </summary>
        /// <param name="order">The active order being paid.</param>
        /// <remarks>
        /// Sets the control <see cref="FrameworkElement.DataContext"/> to a new
        /// <see cref="PaymentViewModel"/> constructed with <paramref name="order"/>.
        /// Also binds the embedded order summary pane directly to the <paramref name="order"/>
        /// so it continues to reflect live changes.
        /// </remarks>
        public void Bind(Order order)
        {
            _order = order;

            // LEFT: view-model for the payment form
            DataContext = new PaymentViewModel(order);

            // RIGHT: keep the live order summary bound to the Order (not the VM)
            //Summary.Bind(order);
        }

        public event EventHandler? PaymentCompleted;

        /// <summary>
        /// Finalizes the payment: writes the receipt, informs the user, and starts a new order.
        /// </summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="e">The routed event data.</param>
        /// <remarks>
        /// Persists the receipt via <see cref="PaymentViewModel.PrintAndPersistReceipt"/>.
        /// Displays a confirmation dialog, then asks the host <see cref="MainWindow"/>
        /// to begin a fresh order by calling <see cref="MainWindow.StartNewOrderAfterPayment"/>.
        /// </remarks>
        private void Finalize_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not PaymentViewModel vm) return;

            vm.PrintAndPersistReceipt();

            MessageBox.Show(
                "Receipt printed to receipts.txt.\nClick OK to start a new order.",
                "Payment Complete", MessageBoxButton.OK, MessageBoxImage.Information);

            (Window.GetWindow(this) as MainWindow)?.StartNewOrderAfterPayment();

            PaymentCompleted?.Invoke(this, EventArgs.Empty);
        }
    }
}
