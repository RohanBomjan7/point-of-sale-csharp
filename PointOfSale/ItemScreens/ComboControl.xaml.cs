using System;
using System.Windows;
using System.Windows.Controls;
using SubHero.Data;
using SubHero.PointOfSale.Controls;

namespace SubHero.PointOfSale.ItemScreens
{
    /// <summary>
    /// Editor control for a <see cref="Combo"/> item.
    /// Exposes "Edit" actions for the entrée, side, and drink components,
    /// and provides an editable <see cref="Value"/> (quantity) dependency property.
    /// </summary>
    public partial class ComboControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ComboControl"/> class.
        /// </summary>
        public ComboControl() => InitializeComponent();

        /// <summary>
        /// Raised when the user requests to edit the combo's entrée component.
        /// </summary>
        public event EventHandler? EditEntreeRequested;

        /// <summary>
        /// Raised when the user requests to edit the combo's side component.
        /// </summary>
        public event EventHandler? EditSideRequested;

        /// <summary>
        /// Raised when the user requests to edit the combo's drink component.
        /// </summary>
        public event EventHandler? EditDrinkRequested;

        /// <summary>
        /// Invokes <see cref="EditEntreeRequested"/> when the Entrée "Edit" button is clicked.
        /// </summary>
        private void OnEditEntree(object sender, RoutedEventArgs e)
            => EditEntreeRequested?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Invokes <see cref="EditSideRequested"/> when the Side "Edit" button is clicked.
        /// </summary>
        private void OnEditSide(object sender, RoutedEventArgs e)
            => EditSideRequested?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// Invokes <see cref="EditDrinkRequested"/> when the Drink "Edit" button is clicked.
        /// </summary>
        private void OnEditDrink(object sender, RoutedEventArgs e)
            => EditDrinkRequested?.Invoke(this, EventArgs.Empty);


        /// <summary>
        /// Identifies the <see cref="Value"/> dependency property.
        /// </summary>
        /// <remarks>
        /// Registered with <see cref="FrameworkPropertyMetadataOptions.BindsTwoWayByDefault"/>
        /// so that bindings without an explicit mode default to TwoWay.
        /// </remarks>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(uint),
                typeof(ComboControl), // ✅ FIX: owner type must be ComboControl (was CountBoxControl)
                new FrameworkPropertyMetadata((uint)1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// Gets or sets the quantity/amount associated with the combo in this editor.
        /// </summary>
        public uint Value
        {
            get => (uint)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>
        /// Optional callback that a host can set to route a generic "edit item" request.
        /// Typically not used when handling the specific events
        /// (<see cref="EditEntreeRequested"/>, <see cref="EditSideRequested"/>, <see cref="EditDrinkRequested"/>).
        /// </summary>
        public Action<IMenuItem>? EditRequested { get; internal set; }
    }
}
