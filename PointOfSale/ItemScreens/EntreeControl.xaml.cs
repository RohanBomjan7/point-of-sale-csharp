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
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.PointOfSale.ItemScreens
{
    /// <summary>
    /// Interaction logic for <see cref="EntreeControl"/>.
    /// </summary>
    public partial class EntreeControl : UserControl
    {
        public event EventHandler<Combo>? ComboRequested;

        public EntreeControl() { InitializeComponent(); }

        // EntreeControl.xaml.cs
        private void MakeCombo_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is SubHero.Data.Entrees.Entree entree)
            {
                var combo = new SubHero.Data.Combo(entree);  // keep the current entree customizations
                (Application.Current.MainWindow as SubHero.PointOfSale.MainWindow)
                    ?.ShowEditorFor(combo);
            }
        }

        public void HideMakeComboButton() => MakeComboButton.Visibility = Visibility.Hidden;
    }
}


