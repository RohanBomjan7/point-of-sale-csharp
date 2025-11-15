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

namespace SubHero.PointOfSale.Controls
{
    /// <summary>
    /// Interaction logic for <see cref="CountBoxControl"/>.
    /// This control provides increment and decrement buttons for a numeric value within a specified range.
    /// Commonly used for selecting a quantity or count in the point-of-sale interface.
    /// </summary>
    public partial class CountBoxControl : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CountBoxControl"/> class.
        /// </summary>
        public CountBoxControl() => InitializeComponent();

        /// <summary>
        /// Dependency property for the <see cref="Value"/> of the control.
        /// Supports two-way data binding by default.
        /// </summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(uint),
                typeof(CountBoxControl),
                new FrameworkPropertyMetadata(
                    (uint)2,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// Gets or sets the current numeric value displayed by the control.
        /// This property supports two-way binding with the UI.
        /// </summary>
        public uint Value
        {
            get => (uint)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>
        /// Gets or sets the minimum allowed value.
        /// Defaults to <c>2</c>.
        /// </summary>
        public uint Min { get; set; } = 2;

        /// <summary>
        /// Gets or sets the maximum allowed value.
        /// Defaults to <c>6</c>.
        /// </summary>
        public uint Max { get; set; } = 6;

        /// <summary>
        /// Handles the Decrement button click.
        /// Decreases the <see cref="Value"/> by one, ensuring it does not go below <see cref="Min"/>.
        /// </summary>
        /// <param name="sender">The button that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void Decrement_Click(object sender, RoutedEventArgs e)
        {
            if (Value > Min) Value--;
        }

        /// <summary>
        /// Handles the Increment button click.
        /// Increases the <see cref="Value"/> by one, ensuring it does not exceed <see cref="Max"/>.
        /// </summary>
        /// <param name="sender">The button that triggered the event.</param>
        /// <param name="e">Event data for the click event.</param>
        private void Increment_Click(object sender, RoutedEventArgs e)
        {
            if (Value < Max) Value++;
        }
    }
}
