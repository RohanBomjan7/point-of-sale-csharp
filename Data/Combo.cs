using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Enums;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    /// <summary>
    /// A discounted combo meal that bundles an entrée, side, and drink
    /// together at 20% off the sum of their individual prices.
    /// </summary>
    public sealed class Combo : IMenuItem, INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for the specified property.
        /// </summary>
        /// <param name="name">The name of the property that changed.</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Raises property change notifications for all combo-level
        /// calculated properties: <see cref="Price"/>, <see cref="Calories"/>,
        /// and <see cref="PreparationInformation"/>.
        /// </summary>
        private void BubbleAll()
        {
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }
        /// <summary>
        /// entrees
        /// </summary>
        private Entree _sandwichChoice = new CustomSandwich();
        /// <summary>
        /// drink
        /// </summary>
        private Drink _drinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
        /// <summary>
        /// chips
        /// </summary>
        private Side _sideChoice = new Chips();

        /// <summary>
        /// Gets or sets the entrée chosen for this combo.
        /// Changing the value updates event hooks and recalculates
        /// combo-level totals and preparation information.
        /// </summary>
        public Entree SandwichChoice
        {
            get => _sandwichChoice;
            set => ReplaceEntree(value);
        }

        /// <summary>
        /// Gets or sets the side chosen for this combo.
        /// Changing the value updates event hooks and recalculates
        /// combo-level totals and preparation information.
        /// </summary>
        public Side SideChoice
        {
            get => _sideChoice;
            set => ReplaceSide(value);
        }

        /// <summary>
        /// Gets or sets the drink chosen for this combo.
        /// Changing the value updates event hooks and recalculates
        /// combo-level totals and preparation information.
        /// </summary>
        public Drink DrinkChoice
        {
            get => _drinkChoice;
            set => ReplaceDrink(value);
        }

        /// <summary>
        /// Gets the display name for this combo menu item.
        /// </summary>
        public string Name => "Combo";

        /// <summary>
        /// Gets a short description of this combo menu item.
        /// </summary>
        public string Description => "A sandwich plus your choice of side and drink (20% off)";

        /// <summary>
        /// Gets the discounted price of the combo.
        /// The price is 80% of the sum of entrée, side, and drink prices,
        /// rounded to two decimal places using <see cref="MidpointRounding.AwayFromZero"/>.
        /// </summary>
        public decimal Price =>
            Math.Round(
                0.80m * ((_sandwichChoice?.Price ?? 0m) +
                         (_sideChoice?.Price ?? 0m) +
                         (_drinkChoice?.Price ?? 0m)),
                2,
                MidpointRounding.AwayFromZero);

        /// <summary>
        /// Gets the total calories of the combo, equal to the sum of the
        /// entrée, side, and drink calories.
        /// </summary>
        public uint Calories =>
            (uint)((_sandwichChoice?.Calories ?? 0) +
                   (_sideChoice?.Calories ?? 0) +
                   (_drinkChoice?.Calories ?? 0));

        /// <summary>
        /// Gets the preparation instructions for the combo.
        /// Includes the name and preparation information of the entrée,
        /// side, and drink, grouped and indented for readability.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>
                {
                    $"Sandwich: {_sandwichChoice.Name}"
                };
                foreach (var s in _sandwichChoice.PreparationInformation)
                    info.Add("\t" + s);

                info.Add($"Side: {_sideChoice.Name}");
                foreach (var s in _sideChoice.PreparationInformation)
                    info.Add("\t" + s);

                info.Add($"Drink: {_drinkChoice.Name}");
                foreach (var s in _drinkChoice.PreparationInformation)
                    info.Add("\t" + s);

                return info;
            }
        }

        /// <summary>
        /// Builds a specific combo configured with a <see cref="ClubSub"/>,
        /// a <see cref="SideSalad"/> with custom toppings, and a large
        /// Mountain Dew <see cref="FountainDrink"/> with no ice.
        /// </summary>
        /// <returns>A fully configured <see cref="Combo"/> instance.</returns>
        public static Combo MakeSpecifiedCombo()
        {
            var combo = new Combo
            {
                SandwichChoice = new ClubSub()
            };

            var club = (ClubSub)combo.SandwichChoice;
            club.Size = SizeType.Small;
            club.Bread = BreadType.Wheat;

            club.Ingredients[IngredientType.SwissCheese].Included = true;
            club.Ingredients[IngredientType.CheddarCheese].Included = true;
            club.Ingredients[IngredientType.Bacon].Included = false;

            combo.SideChoice = new SideSalad();
            var salad = (SideSalad)combo.SideChoice;
            salad.Avocado = true;
            salad.FetaCheese = false;

            combo.DrinkChoice = new FountainDrink
            {
                Size = SizeType.Large,
                Flavor = FountainDrink.SodaType.MountainDew,
                Ice = false
            };

            return combo;
        }

        /// <summary>
        /// Returns the combo's display name.
        /// </summary>
        /// <returns>The combo name.</returns>
        public override string ToString() => Name;

        /// <summary>
        /// Initializes a new instance of the <see cref="Combo"/> class
        /// with default entrée, side, and drink selections.
        /// </summary>
        public Combo()
        {
            SandwichChoice = new CustomSandwich();
            DrinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
            SideChoice = new Chips();

            _sandwichChoiceName = "Custom Sandwich";
            _sideChoiceName = "Chips";
            _drinkChoiceName = "Fountain Drink";
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Combo"/> class
        /// using the provided entrée, side, and drink.
        /// </summary>
        /// <param name="entree">The entrée to include in the combo.</param>
        /// <param name="side">The side to include in the combo.</param>
        /// <param name="drink">The drink to include in the combo.</param>
        public Combo(Entree entree, Side side, Drink drink) : this()
        {
            SandwichChoice = entree;
            SideChoice = side;
            DrinkChoice = drink;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Combo"/> class
        /// using an existing entrée and default side and drink.
        /// </summary>
        /// <param name="existingEntree">The entrée to use in the combo.</param>
        public Combo(Entree existingEntree) : this()
        {
            SandwichChoice = existingEntree;
        }

        /// <summary>
        /// Attaches to child <see cref="INotifyPropertyChanged"/> objects
        /// so that combo-level values can be updated when they change.
        /// </summary>
        /// <param name="child">The child object to hook.</param>
        private void HookChild(object child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged += OnChildPropertyChanged;
        }

        /// <summary>
        /// Detaches from child <see cref="INotifyPropertyChanged"/> objects.
        /// </summary>
        /// <param name="child">The child object to unhook.</param>
        private void UnhookChild(object? child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged -= OnChildPropertyChanged;
        }

        /// <summary>
        /// Handles property changes from any child component (entrée, side, or drink)
        /// and recalculates combo-level totals and preparation information.
        /// </summary>
        /// <param name="sender">The child object that raised the event.</param>
        /// <param name="e">Details about the changed property.</param>
        private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            BubbleAll();
        }

        /// <summary>
        /// Replaces the current entrée with a new one, updating hooks and notifications.
        /// </summary>
        /// <param name="newEntree">The new entrée to use.</param>
        private void ReplaceEntree(Entree newEntree)
        {
            if (newEntree is null || ReferenceEquals(newEntree, _sandwichChoice)) return;

            UnhookChild(_sandwichChoice);
            _sandwichChoice = newEntree;
            HookChild(_sandwichChoice);
            OnPropertyChanged(nameof(SandwichChoice));
            BubbleAll();
        }

        /// <summary>
        /// Replaces the current side with a new one, updating hooks and notifications.
        /// </summary>
        /// <param name="newSide">The new side to use.</param>
        private void ReplaceSide(Side newSide)
        {
            if (newSide is null || ReferenceEquals(newSide, _sideChoice)) return;

            UnhookChild(_sideChoice);
            _sideChoice = newSide;
            HookChild(_sideChoice);
            OnPropertyChanged(nameof(SideChoice));
            BubbleAll();
        }

        /// <summary>
        /// Replaces the current drink with a new one, updating hooks and notifications.
        /// </summary>
        /// <param name="newDrink">The new drink to use.</param>
        private void ReplaceDrink(Drink newDrink)
        {
            if (newDrink is null || ReferenceEquals(newDrink, _drinkChoice)) return;

            UnhookChild(_drinkChoice);
            _drinkChoice = newDrink;
            HookChild(_drinkChoice);
            OnPropertyChanged(nameof(DrinkChoice));
            BubbleAll();
        }

        /// <summary>
        /// Gets the list of all entrée names that can be used in a combo.
        /// Intended for binding to selection controls.
        /// </summary>
        public static string[] AllEntreeNames { get; } =
        {
            "Custom Sandwich", "California Club Wrap", "Club Sub",
            "Italian Sub", "Mediterranean Wrap", "Turkey Cranberry Sandwich",
            "Veggie Sandwich"
        };

        /// <summary>
        /// Gets the list of all side names that can be used in a combo.
        /// Intended for binding to selection controls.
        /// </summary>
        public static string[] AllSideNames { get; } =
        {
            "Chips", "Cookies", "Side Salad", "Apple"
        };

        /// <summary>
        /// Gets the list of all drink names that can be used in a combo.
        /// Intended for binding to selection controls.
        /// </summary>
        public static string[] AllDrinkNames { get; } =
        {
            "Fountain Drink", "Iced Tea", "Lemonade"
        };
        /// <summary>
        /// custom
        /// </summary>
        private string _sandwichChoiceName = "Custom Sandwich";

        /// <summary>
        /// Gets or sets the selected entrée name for this combo.
        /// Changing this value replaces the underlying <see cref="SandwichChoice"/>.
        /// </summary>
        public string SandwichChoiceName
        {
            get => _sandwichChoiceName;
            set
            {
                if (_sandwichChoiceName == value) return;
                _sandwichChoiceName = value;
                ReplaceEntreeByName(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(SandwichChoice));
                BubbleAll();
            }
        }
        /// <summary>
        /// chips
        /// </summary>
        private string _sideChoiceName = "Chips";

        /// <summary>
        /// Gets or sets the selected side name for this combo.
        /// Changing this value replaces the underlying <see cref="SideChoice"/>.
        /// </summary>
        public string SideChoiceName
        {
            get => _sideChoiceName;
            set
            {
                if (_sideChoiceName == value) return;
                _sideChoiceName = value;
                ReplaceSideByName(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(SideChoice));
                BubbleAll();
            }
        }
        /// <summary>
        /// fountain drink
        /// </summary>
        private string _drinkChoiceName = "Fountain Drink";

        /// <summary>
        /// Gets or sets the selected drink name for this combo.
        /// Changing this value replaces the underlying <see cref="DrinkChoice"/>.
        /// </summary>
        public string DrinkChoiceName
        {
            get => _drinkChoiceName;
            set
            {
                if (_drinkChoiceName == value) return;
                _drinkChoiceName = value;
                ReplaceDrinkByName(value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(DrinkChoice));
                BubbleAll();
            }
        }

        /// <summary>
        /// Replaces the current entrée based on a display name string.
        /// </summary>
        /// <param name="name">The display name of the entrée to create.</param>
        private void ReplaceEntreeByName(string name)
        {
            Entree newE = name switch
            {
                "California Club Wrap" => new CaliforniaClubWrap(),
                "Club Sub" => new ClubSub(),
                "Italian Sub" => new ItalianSub(),
                "Mediterranean Wrap" => new MediterraneanWrap(),
                "Turkey Cranberry Sandwich" => new TurkeyCranberrySandwich(),
                "Veggie Sandwich" => new VeggieSandwich(),
                _ => new CustomSandwich(),
            };
            ReplaceEntree(newE);
        }

        /// <summary>
        /// Replaces the current side based on a display name string.
        /// </summary>
        /// <param name="name">The display name of the side to create.</param>
        private void ReplaceSideByName(string name)
        {
            Side newS = name switch
            {
                "Cookies" => new Cookies(),
                "Side Salad" => new SideSalad(),
                "Apple" => new Apple(),
                _ => new Chips(),
            };
            ReplaceSide(newS);
        }

        /// <summary>
        /// Replaces the current drink based on a display name string.
        /// </summary>
        /// <param name="name">The display name of the drink to create.</param>
        private void ReplaceDrinkByName(string name)
        {
            Drink newD = name switch
            {
                "Iced Tea" => new IcedTea(),
                "Lemonade" => new Lemonade(),
                _ => new FountainDrink(),
            };
            ReplaceDrink(newD);
        }
    }
}
