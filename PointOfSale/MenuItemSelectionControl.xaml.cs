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
using SubHero.Data.Entrees;
using SubHero.Data.Sides;
using SubHero.Data.Drinks;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// A user control that provides buttons for adding each available menu item
    /// (entrees, sides, and drinks) to the current <see cref="Order"/>.
    /// <para>
    /// Each button corresponds to a specific menu item type and, when clicked,
    /// adds a new instance of that item to the current order.
    /// </para>
    /// </summary>
    public partial class MenuItemSelectionControl : UserControl
    {

        /// <summary>
        /// The order that items will be added to.
        /// </summary>
        private Order? _order;

        /// <summary>
        /// Raised after a new <see cref="IMenuItem"/> is successfully added to the order.
        /// Used by <see cref="MainWindow"/> to refresh the order summary display.
        /// </summary>
        public event Action<IMenuItem>? ItemAdded;

        /// <summary>
        /// Initializes a new instance of the <see cref="MenuItemSelectionControl"/> class.
        /// </summary>
        public MenuItemSelectionControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Binds this control to a specific <see cref="Order"/> instance so that
        /// all subsequent button clicks will add items to that order.
        /// </summary>
        /// <param name="order">The <see cref="Order"/> to attach to this control.</param>
        public void Bind(Order order) => _order = order;

        /// <summary>
        /// Adds a specified <see cref="IMenuItem"/> to the bound order (if one is set),
        /// and raises the <see cref="ItemAdded"/> event to notify listeners.
        /// </summary>
        /// <param name="item">The <see cref="IMenuItem"/> to add to the current order.</param>
        private void Add(IMenuItem item)
        {
            if (_order == null) return;
            _order.Add(item);
            ItemAdded?.Invoke(item);
        }
        public event EventHandler<IMenuItem>? EditRequested;

        private void OnEditRequested(IMenuItem item)
        {
            EditRequested?.Invoke(this, item);
        }

        //private void Edit_Click(object sender, RoutedEventArgs e)
        //{
        //    if ((sender as FrameworkElement)?.DataContext is IMenuItem item)
        //    {
        //        EditRequested?.Invoke(this, item);
        //    }
        //}
        //  Entree Button Handlers

        /// <summary>
        /// <summary>Adds a <see cref="CustomSandwich"/> to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">m</param>
        private void AddCustomSandwich_Click(object s, RoutedEventArgs e) => Add(new CustomSandwich());

        /// <summary>
        /// <summary>Adds a <see cref="CaliforniaClubWrap"/> to the order.</summary>
        /// </summary>
        /// <param name="s">c</param>
        /// <param name="e">g</param>
        private void AddCaliforniaClubWrap_Click(object s, RoutedEventArgs e) => Add(new CaliforniaClubWrap());

        /// <summary>
        /// <summary>Adds a <see cref="ClubSub"/> to the order.</summary>
        /// </summary>
        /// <param name="s">k</param>
        /// <param name="e">l</param>
        private void AddClubSub_Click(object s, RoutedEventArgs e) => Add(new ClubSub());

        /// <summary>
        /// <summary>Adds an <see cref="ItalianSub"/> to the order.</summary>
        /// </summary>
        /// <param name="s">v</param>
        /// <param name="e">v</param>
        private void AddItalianSub_Click(object s, RoutedEventArgs e) => Add(new ItalianSub());

        /// <summary>
        /// <summary>Adds a <see cref="MediterraneanWrap"/> to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">m</param>
        private void AddMediterraneanWrap_Click(object s, RoutedEventArgs e) => Add(new MediterraneanWrap());

        /// <summary>
        /// // <summary>Adds a <see cref="TurkeyCranberrySandwich"/> to the order.</summary>
        /// </summary>
        /// <param name="s">b</param>
        /// <param name="e">b</param>
        private void AddTurkeyCranberry_Click(object s, RoutedEventArgs e) => Add(new TurkeyCranberrySandwich());

        /// <summary>
        /// <summary>Adds a <see cref="VeggieSandwich"/> to the order.</summary>
        /// </summary>
        /// <param name="s">h</param>
        /// <param name="e">j</param>
        private void AddVeggieSandwich_Click(object s, RoutedEventArgs e) => Add(new VeggieSandwich());

        
        //  Side Button Handlers

        /// <summary>
        /// <summary>Adds an <see cref="Apple"/> side item to the order.</summary>
        /// </summary>
        /// <param name="s">m</param>
        /// <param name="e">n</param>
        private void AddApple_Click(object s, RoutedEventArgs e) => Add(new Apple());

        /// <summary>
        /// <summary>Adds a <see cref="Chips"/> side item to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">n</param>
        private void AddChips_Click(object s, RoutedEventArgs e) => Add(new Chips());

        /// <summary>
        /// <summary>Adds a <see cref="SideSalad"/> to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">k</param>
        private void AddSideSalad_Click(object s, RoutedEventArgs e) => Add(new SideSalad());

        /// <summary>
        /// <summary>Adds a <see cref="Cookies"/> side item to the order.</summary>
        /// </summary>
        /// <param name="s">m</param>
        /// <param name="e">n</param>
        private void AddCookies_Click(object s, RoutedEventArgs e) => Add(new Cookies());


        //  Drink Button Handlers

        /// <summary>
        /// <summary>Adds a <see cref="FountainDrink"/> to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">m</param>
        private void AddFountainDrink_Click(object s, RoutedEventArgs e) => Add(new FountainDrink());
        /// <summary>
        /// <summary>Adds an <see cref="IcedTea"/> to the order.</summary>
        /// </summary>
        /// <param name="s">s</param>
        /// <param name="e">m</param>
        private void AddIcedTea_Click(object s, RoutedEventArgs e) => Add(new IcedTea());
        /// <summary>
        /// <summary>Adds a <see cref="Lemonade"/> to the order.</summary>
        /// </summary>
        /// <param name="s">n</param>
        /// <param name="e">m</param>
        private void AddLemonade_Click(object s, RoutedEventArgs e) => Add(new Lemonade());
    }
}
