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
using SubHero.PointOfSale.Controls;

namespace SubHero.PointOfSale.ItemScreens
{
    public partial class ComboControl : UserControl
    {
        public ComboControl() { InitializeComponent(); }

        public event EventHandler? EditEntreeRequested;
        public event EventHandler? EditSideRequested;
        public event EventHandler? EditDrinkRequested;

        private void OnEditEntree(object sender, RoutedEventArgs e) => EditEntreeRequested?.Invoke(this, EventArgs.Empty);
        private void OnEditSide(object sender, RoutedEventArgs e) => EditSideRequested?.Invoke(this, EventArgs.Empty);
        private void OnEditDrink(object sender, RoutedEventArgs e) => EditDrinkRequested?.Invoke(this, EventArgs.Empty);

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(uint), typeof(CountBoxControl),
                new FrameworkPropertyMetadata((uint)1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public uint Value
        {
            get => (uint)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
    }
}

