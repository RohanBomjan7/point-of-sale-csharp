using System;
using System.Windows;
using System.Windows.Controls;
using SubHero.Data;
using SubHero.Data.Entrees;

namespace SubHero.PointOfSale.ItemScreens
{
    /// <summary>
    /// User control for customizing an <see cref="Entree"/>.
    /// Exposes an event to request upgrading the current entrée to a <see cref="Combo"/>.
    /// </summary>
    public partial class EntreeControl : UserControl
    {
        /// <summary>
        /// Raised when the user requests to make the current entrée into a <see cref="Combo"/>.
        /// </summary>
        /// <remarks>
        /// The event argument carries a <see cref="Combo"/> built from the very same
        /// entrée instance in <see cref="FrameworkElement.DataContext"/> so the host (e.g., <c>MainWindow</c>)
        /// can swap the entrée out of the order and add the combo while preserving customizations.
        /// </remarks>
        public event EventHandler<Combo>? ComboRequested;

        /// <summary>
        /// Initializes a new instance of the <see cref="EntreeControl"/> class.
        /// </summary>
        public EntreeControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the click on the “Make it a Combo” button.
        /// Creates a <see cref="Combo"/> from the current entrée and raises <see cref="ComboRequested"/>.
        /// </summary>
        /// <param name="sender">The button that initiated the action.</param>
        /// <param name="e">The routed event data.</param>
        /// <remarks>
        /// This method expects the control’s <see cref="FrameworkElement.DataContext"/> to be an
        /// <see cref="Entree"/> instance. If the context is not an entrée, the request is ignored.
        /// </remarks>
        private void MakeCombo_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is Entree currentEntree)
            {
                // IMPORTANT: pass the SAME entree instance so the host can replace it with a Combo.
                var combo = new Combo(currentEntree);
                ComboRequested?.Invoke(this, combo);
            }
        }

        /// <summary>
        /// Hides the “Make it a Combo” button (used when editing an entrée that is already part of a combo).
        /// </summary>
        public void HideMakeComboButton() => MakeComboButton.Visibility = Visibility.Hidden;
    }
}
