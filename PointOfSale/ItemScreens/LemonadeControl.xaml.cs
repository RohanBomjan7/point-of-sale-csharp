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

namespace SubHero.PointOfSale.ItemScreens
{
    /// <summary>
    /// Interaction logic for LemonadeControl.xaml
    /// </summary>
    public partial class LemonadeControl : UserControl
    {
        public LemonadeControl() => InitializeComponent();

        public void Bind(SubHero.Data.Drinks.Lemonade drink)
        {
            DataContext = drink;   // <-- critical: hook the lemonade instance
        }
    }
}
