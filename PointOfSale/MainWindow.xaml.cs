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
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// Interaction logic for the main point-of-sale window.
    /// Handles menu navigation, order management, and item customization screens.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// The current order being edited or displayed.
        /// </summary>
        private Order _order = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// Sets up menu and summary bindings and event handlers for adding or editing items.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            //// Wire menu → add & customize
            //Menu.Bind(_order);
            //Menu.ItemAdded += item => ShowEditorFor(item);

            //// Wire summary → edit existing items
            //Summary.Bind(_order);
            //Summary.EditRequested += item => ShowEditorFor(item);
            //EntreeScreen.ComboRequested += OnComboRequested;
            //ComboScreen.EditRequested += OnEditRequested;
        }

        /// <summary>
        /// Handles the event when a menu item is added.
        /// Opens the appropriate customization editor for the selected item.
        /// </summary>
        /// <param name="item">The menu item that was added.</param>
        private void OnItemAdded(IMenuItem item) => ShowEditorFor(item);

        /// <summary>
        /// Handles the event when an existing item is requested for editing.
        /// Opens the appropriate customization screen for the selected item.
        /// </summary>
        /// <param name="item">The menu item that is being edited.</param>
        private void OnEditRequested(IMenuItem item) => ShowEditorFor(item);

        /// <summary>
        /// Displays the correct customization screen for the specified menu item.
        /// Hides all other screens and sets the relevant <see cref="DataContext"/>.
        /// </summary>
        /// <param name="item">The menu item to be customized or edited.</param>
        public void ShowEditorFor(IMenuItem item)
        {
            //Menu.Visibility = Visibility.Collapsed;
            //Summary.Visibility = Visibility.Visible;

            //FountainDrinkScreen.Visibility = Visibility.Collapsed;
            //EntreeScreen.Visibility = Visibility.Collapsed;
            //CookiesScreen.Visibility = Visibility.Collapsed;
            //SideSaladScreen.Visibility = Visibility.Collapsed;
            //ComboScreen.Visibility = Visibility.Collapsed;

            //switch (item)
            //{
            //    case FountainDrink fd:
            //        FountainDrinkScreen.DataContext = fd;
            //        FountainDrinkScreen.Visibility = Visibility.Visible;
            //        break;
            //    case Entree e:
            //        EntreeScreen.DataContext = e;
            //        EntreeScreen.Visibility = Visibility.Visible;
            //        break;
            //    case Cookies c:
            //        CookiesScreen.DataContext = c;
            //        CookiesScreen.Visibility = Visibility.Visible;
            //        break;
            //    case SideSalad ss:
            //        SideSaladScreen.DataContext = ss;
            //        SideSaladScreen.Visibility = Visibility.Visible;
            //        break;

            //    case Combo combo:
            //        ComboScreen.DataContext = combo;
            //        ComboScreen.Visibility = Visibility.Visible;
            //        break;

            //    default:
            //        Menu.Visibility = Visibility.Visible;
            //        break;
            //}
        }

        /// <summary>
        /// Returns the user back to the main menu screen and hides all editor screens.
        /// </summary>
        /// <param name="sender">The object that triggered this event.</param>
        /// <param name="e">The event data.</param>
        public void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            //Menu.Visibility = Visibility.Visible;
            //FountainDrinkScreen.Visibility = Visibility.Collapsed;
            //EntreeScreen.Visibility = Visibility.Collapsed;
            //CookiesScreen.Visibility = Visibility.Collapsed;
            //SideSaladScreen.Visibility = Visibility.Collapsed;
            //ComboScreen.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Cancels the current order while keeping the same order number.
        /// Resets the order and rebinds UI components.
        /// </summary>
        /// <param name="sender">The object that triggered this event.</param>
        /// <param name="e">The event data.</param>
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            // Keep the SAME number; start a fresh cart
            //int currentNumber = _order.Number;
            //_order = new Order(currentNumber);

            //Menu.Bind(_order);
            //Summary.Bind(_order);

            //BackToMenu_Click(sender, e);
        }

        /// <summary>
        /// Completes the current order and starts a new one with a new order number.
        /// Resets the bindings and navigates back to the main menu.
        /// </summary>
        /// <param name="sender">The object that triggered this event.</param>
        /// <param name="e">The event data.</param>
        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            //var vm = new PaymentViewModel(_order);
            //PaymentScreen.DataContext = vm;         

            //Menu.Visibility = Visibility.Collapsed;
            //EntreeScreen.Visibility = Visibility.Collapsed;
            //CookiesScreen.Visibility = Visibility.Collapsed;
            //FountainDrinkScreen.Visibility = Visibility.Collapsed;
            //SideSaladScreen.Visibility = Visibility.Collapsed;
            //ComboScreen.Visibility = Visibility.Collapsed;

            //// show payment
            //PaymentScreen.Visibility = Visibility.Visible;   
        }
        private void OnComboRequested(object? sender, Combo combo)
        {
            var entree = combo.SandwichChoice;
            if (_order.Contains(entree))
            {
                _order.Remove(entree);
                _order.Add(combo);
            }
            else
            {
                _order.Add(combo);
            }

            BackToMenu_Click(this, new RoutedEventArgs());
        }

        public void StartNewOrderAfterPayment()
        {
            //_order = new Order(); // NEW number here
            //Menu.Bind(_order);
            //Summary.Bind(_order);
            //BackToMenu_Click(this, new RoutedEventArgs());
        }
    }
}
