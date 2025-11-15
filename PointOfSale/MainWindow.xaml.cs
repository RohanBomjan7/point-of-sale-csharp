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
    /// Main point-of-sale window.
    /// Handles menu navigation, order lifecycle, and item/combination customization screens.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// The current order being edited or displayed.
        /// </summary>
        private Order _order = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// Wires up bindings and event handlers for menu, summary, and editor screens.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            // Payment is bound up-front so totals mirror current order.
            PaymentScreen.Bind(_order);

            // LEFT: Menu → add & customize
            Menu.Bind(_order);
            Menu.ItemAdded += item => ShowEditorFor(item);

            // RIGHT: Order summary → edit existing items
            Summary.Bind(_order);
            Summary.EditRequested += item => ShowEditorFor(item);

            // Entree → request combo
            EntreeScreen.ComboRequested += OnComboRequested;

            // Combo screen → generic edit request
            ComboScreen.EditRequested += OnEditRequested;

            // Combo screen → targeted edit requests
            ComboScreen.EditEntreeRequested += (_, __) =>
            {
                if (ComboScreen.DataContext is Combo c)
                {
                    ShowEditorFor(c.SandwichChoice);
                    // Per spec, hide “Make it a Combo” when editing an entrée.
                    EntreeScreen.MakeComboButton.Visibility = Visibility.Hidden;
                }
            };

            ComboScreen.EditSideRequested += (_, __) =>
            {
                if (ComboScreen.DataContext is Combo c)
                    ShowEditorFor(c.SideChoice);
            };

            ComboScreen.EditDrinkRequested += (_, __) =>
            {
                if (ComboScreen.DataContext is Combo c)
                    ShowEditorFor(c.DrinkChoice);
            };

            StartNewOrderAfterPayment();
        }

        /// <summary>
        /// Handles when a menu item is added to the order and opens its customization editor.
        /// </summary>
        /// <param name="item">The newly added menu item.</param>
        private void OnItemAdded(IMenuItem item) => ShowEditorFor(item);

        /// <summary>
        /// Handles when an existing item is requested for editing and opens its customization editor.
        /// </summary>
        /// <param name="item">The item being edited.</param>
        private void OnEditRequested(IMenuItem item) => ShowEditorFor(item);

        /// <summary>
        /// Displays the correct customization screen for the specified menu item,
        /// hides all other editors, and updates the corresponding <see cref="FrameworkElement.DataContext"/>.
        /// </summary>
        /// <param name="item">The item to be customized or edited.</param>
        /// <remarks>
        /// Keeps the order summary visible while switching editors.
        /// </remarks>
        public void ShowEditorFor(IMenuItem item)
        {
            Menu.Visibility = Visibility.Collapsed;
            Summary.Visibility = Visibility.Visible;

            FountainDrinkScreen.Visibility = Visibility.Collapsed;
            EntreeScreen.Visibility = Visibility.Collapsed;
            CookiesScreen.Visibility = Visibility.Collapsed;
            SideSaladScreen.Visibility = Visibility.Collapsed;
            ComboScreen.Visibility = Visibility.Collapsed;
            LemonadeScreen.Visibility = Visibility.Collapsed;

            switch (item)
            {
                case FountainDrink fd:
                    FountainDrinkScreen.DataContext = fd;
                    FountainDrinkScreen.Visibility = Visibility.Visible;
                    break;

                case Entree e:
                    EntreeScreen.DataContext = e;
                    // Show “Make it a Combo” only for standalone entrées.
                    EntreeScreen.MakeComboButton.Visibility =
                        _order.Contains(e) ? Visibility.Visible : Visibility.Collapsed;
                    EntreeScreen.Visibility = Visibility.Visible;
                    break;

                case Cookies c:
                    CookiesScreen.DataContext = c;
                    CookiesScreen.Visibility = Visibility.Visible;
                    break;

                case SideSalad ss:
                    SideSaladScreen.DataContext = ss;
                    SideSaladScreen.Visibility = Visibility.Visible;
                    break;

                case Combo combo:
                    ComboScreen.DataContext = combo;
                    ComboScreen.Visibility = Visibility.Visible;
                    break;

                case Lemonade lem:                
                    LemonadeScreen.Bind(lem);
                    LemonadeScreen.Visibility = Visibility.Visible;
                    break;

                default:
                    // Unknown type → return to menu.
                    Menu.Visibility = Visibility.Visible;
                    break;
            }
        }

        public void ReturnToActiveOrder()
        {
            PaymentScreen.DataContext = null;
            ShowOnly(Menu); // or ShowOnly(the last editor you want visible)
        }

        /// <summary>
        /// Navigates back to the main menu screen and hides all editor screens.
        /// </summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="e">The routed event data.</param>
        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            (Window.GetWindow(this) as MainWindow)?.ReturnToActiveOrder();
        }


        /// <summary>
        /// Cancels the current order but keeps the same order number.
        /// Rebinds UI and returns to the menu.
        /// </summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="e">The routed event data.</param>
        private void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            _order = new Order();

            Menu.Bind(_order);
            Summary.Bind(_order);

            BackToMenu_Click(sender, e);
        }

        /// <summary>
        /// Completes the current order and navigates to the payment screen.
        /// </summary>
        /// <param name="sender">The source of the click event.</param>
        /// <param name="e">The routed event data.</param>
        private void CompleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var vm = new PaymentViewModel(_order);
            PaymentScreen.DataContext = vm;
            PaymentScreen.Bind(_order);

            Menu.Visibility = Visibility.Collapsed;
            EntreeScreen.Visibility = Visibility.Collapsed;
            CookiesScreen.Visibility = Visibility.Collapsed;
            FountainDrinkScreen.Visibility = Visibility.Collapsed;
            SideSaladScreen.Visibility = Visibility.Collapsed;
            ComboScreen.Visibility = Visibility.Collapsed;

            PaymentScreen.Visibility = Visibility.Visible;
            ShowOnly(PaymentScreen);
        }
        private void ShowOnly(FrameworkElement target)
        {
            var screens = new FrameworkElement[]
            {
        Menu,                // your menu grid/control
        EntreeScreen,
        CookiesScreen,
        FountainDrinkScreen,
        LemonadeScreen,
        SideSaladScreen,
        ComboScreen,
        PaymentScreen
            };

            foreach (var s in screens)
                s.Visibility = (s == target) ? Visibility.Visible : Visibility.Collapsed;
        }


        /// <summary>
        /// Handles conversion from an entrée to a combo:
        /// removes the entrée from the order, adds the combo, and opens the combo editor.
        /// </summary>
        /// <param name="sender">The control that triggered the request.</param>
        /// <param name="combo">The newly created combo to edit.</param>
        private void OnComboRequested(object? sender, Combo combo)
        {
            var entree = combo.SandwichChoice;

            if (_order.Contains(entree))
                _order.Remove(entree);

            _order.Add(combo);

            ComboScreen.DataContext = combo;
            Menu.Visibility = Visibility.Collapsed;
            Summary.Visibility = Visibility.Visible;

            FountainDrinkScreen.Visibility = Visibility.Collapsed;
            EntreeScreen.Visibility = Visibility.Collapsed;
            CookiesScreen.Visibility = Visibility.Collapsed;
            SideSaladScreen.Visibility = Visibility.Collapsed;
            ComboScreen.Visibility = Visibility.Visible;
        }

        /// <summary>
        /// Starts a brand-new order after payment has been completed.
        /// </summary>
        /// <remarks>
        /// Rebinds menu and summary to the new <see cref="Order"/> and
        /// navigates back to the menu view.
        /// </remarks>
        public void StartNewOrderAfterPayment()
        {
            // 1) Hide payment completely and clear its VM
            PaymentScreen.DataContext = null;
            PaymentScreen.Visibility = Visibility.Collapsed;

            // 2) Create a fresh order and re-bind the summary
            _order = new Order();
            Summary.Bind(_order);
            Menu.Bind(_order);

            EntreeScreen.DataContext = null;
            CookiesScreen.DataContext = null;
            FountainDrinkScreen.DataContext = null;
            SideSaladScreen.DataContext = null;
            ComboScreen.DataContext = null;

            // 3) Return to the menu UI
            ShowOnly(Menu);
        }

        /// <summary>
        /// Wires the combo’s internal “Edit” buttons to open the correct customization screens
        /// for its entree, side, and drink children.
        /// </summary>
        /// <param name="combo">The combo whose children will be edited.</param>
        /// <remarks>
        /// Unsubscribes any prior handlers to avoid duplicate invocation when screens are reused.
        /// </remarks>
        private void WireComboEditButtons(Combo combo)
        {
            ComboScreen.EditEntreeRequested -= Combo_EditEntreeRequested;
            ComboScreen.EditSideRequested -= Combo_EditSideRequested;
            ComboScreen.EditDrinkRequested -= Combo_EditDrinkRequested;

            void Combo_EditEntreeRequested(object? _, EventArgs __)
            {
                ShowEditorFor(combo.SandwichChoice);
                // Hide “Make it a Combo” when editing an entrée that’s already in a combo.
                EntreeScreen.MakeComboButton.Visibility = Visibility.Hidden;
            }

            void Combo_EditSideRequested(object? _, EventArgs __)
            {
                var side = combo.SideChoice;
                if (side is Cookies) ShowEditorFor(side);
                else if (side is SideSalad) ShowEditorFor(side);
                else if (side is Apple) ShowEditorFor(side);
                else if (side is Chips) ShowEditorFor(side);
            }

            void Combo_EditDrinkRequested(object? _, EventArgs __)
            {
                var drink = combo.DrinkChoice;
                if (drink is FountainDrink) ShowEditorFor(drink);
                else if (drink is IcedTea) ShowEditorFor(drink);
                else if (drink is Lemonade) ShowEditorFor(drink);
            }

            ComboScreen.EditEntreeRequested += Combo_EditEntreeRequested;
            ComboScreen.EditSideRequested += Combo_EditSideRequested;
            ComboScreen.EditDrinkRequested += Combo_EditDrinkRequested;
        }

        /// <summary>
        /// Converts an existing entrée into a combo and opens the combo editor screen.
        /// </summary>
        /// <param name="entree">The entrée to convert into a combo.</param>
        private void MakeComboFromCurrentEntree(Entree entree)
        {
            var combo = new Combo(entree);
            ShowEditorFor(combo);
            WireComboEditButtons(combo);
        }

        /// <summary>
        /// Displays the correct customization screen for the provided item type
        /// (overload that accepts <see cref="object"/>). Hides all other screens first.
        /// </summary>
        /// <param name="item">The object representing the item to edit.</param>
        /// <remarks>
        /// Supports <see cref="Combo"/>, <see cref="Entree"/>, <see cref="Side"/> variants,
        /// and <see cref="Drink"/> variants currently handled by dedicated editors.
        /// </remarks>
        private void ShowEditorFor(object item)
        {
            // Hide everything...
            Menu.Visibility = Visibility.Collapsed;
            PaymentScreen.Visibility = Visibility.Collapsed;
            EntreeScreen.Visibility = Visibility.Collapsed;
            FountainDrinkScreen.Visibility = Visibility.Collapsed;
            CookiesScreen.Visibility = Visibility.Collapsed;
            SideSaladScreen.Visibility = Visibility.Collapsed;
            ComboScreen.Visibility = Visibility.Collapsed;

            // ...then show the matching editor.
            switch (item)
            {
                case Combo c:
                    ComboScreen.DataContext = c;
                    ComboScreen.Visibility = Visibility.Visible;
                    break;

                case Entree e:
                    EntreeScreen.DataContext = e;
                    EntreeScreen.Visibility = Visibility.Visible;
                    break;

                case Side s when s is Cookies:
                    CookiesScreen.DataContext = s;
                    CookiesScreen.Visibility = Visibility.Visible;
                    break;

                case Side s when s is SideSalad:
                    SideSaladScreen.DataContext = s;
                    SideSaladScreen.Visibility = Visibility.Visible;
                    break;

                case Drink d when d is FountainDrink:
                    FountainDrinkScreen.DataContext = d;
                    FountainDrinkScreen.Visibility = Visibility.Visible;
                    break;

                    // Add IcedTea / Lemonade editors as needed.
            }
        }
    }
}
