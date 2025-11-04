using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    /// <summary>
    /// A discounted combo meal that bundles an entrée, side, and drink
    /// together at 20% off the sum of their prices.
    /// </summary>
    public sealed class Combo : IMenuItem, INotifyPropertyChanged
    {
        /// <summary>
        /// Raised when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Notifies listeners that a property value has changed.
        /// </summary>
        /// <param name="name">The name of the changed property. Supplied automatically.</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Raises change notifications for all values derived from child items:
        /// <see cref="Price"/>, <see cref="Calories"/>, and <see cref="PreparationInformation"/>.
        /// </summary>
        private void BubbleAll()
        {
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }

        // ---------- Backing fields ----------
        private Entree _sandwichChoice = new CustomSandwich();
        private Drink _drinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
        private Side _sideChoice = new Chips();

        // ---------- Public child properties (always route via Replace* helpers) ----------

        /// <summary>
        /// The entrée component of the combo.
        /// Setting this replaces the current entrée and rehooks change notifications.
        /// </summary>
        public Entree SandwichChoice
        {
            get => _sandwichChoice;
            set => ReplaceEntree(value);
        }

        /// <summary>
        /// The side component of the combo.
        /// Setting this replaces the current side and rehooks change notifications.
        /// </summary>
        public Side SideChoice
        {
            get => _sideChoice;
            set => ReplaceSide(value);
        }

        /// <summary>
        /// The drink component of the combo.
        /// Setting this replaces the current drink and rehooks change notifications.
        /// </summary>
        public Drink DrinkChoice
        {
            get => _drinkChoice;
            set => ReplaceDrink(value);
        }

        // ---------- Identity ----------

        /// <summary>
        /// The display name for the combo.
        /// </summary>
        public string Name => "Combo";

        /// <summary>
        /// A short description of what the combo includes.
        /// </summary>
        public string Description => "A sandwich plus your choice of side and drink (20% off)";

        // ---------- Price / Calories / Instructions ----------

        /// <summary>
        /// The discounted price (80% of entrée + drink + side), rounded to two decimals
        /// using <see cref="MidpointRounding.AwayFromZero"/>.
        /// </summary>
        public decimal Price
        {
            get
            {
                var sum = _sandwichChoice.Price + _drinkChoice.Price + _sideChoice.Price;
                return decimal.Round(sum * 0.80m, 2, MidpointRounding.AwayFromZero);
            }
        }

        /// <summary>
        /// The total calories of the combo: entrée + drink + side.
        /// </summary>
        public uint Calories => _sandwichChoice.Calories + _drinkChoice.Calories + _sideChoice.Calories;

        /// <summary>
        /// Preparation/instruction lines combining entrée, side, and drink details.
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
        /// Returns <see cref="Name"/> for display.
        /// </summary>
        public override string ToString() => Name;

        // ---------- Constructors ----------

        /// <summary>
        /// Creates a default combo (custom sandwich, medium fountain drink, chips).
        /// Initializes name selectors to match default choices.
        /// </summary>
        public Combo()
        {
            // Initialize through properties to ensure hooks are attached
            SandwichChoice = new CustomSandwich();
            DrinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
            SideChoice = new Chips();

            // Initialize the selector strings to match current choices
            _sandwichChoiceName = "Custom Sandwich";
            _sideChoiceName = "Chips";
            _drinkChoiceName = "Fountain Drink";
        }

        /// <summary>
        /// Creates a combo from explicit entrée, side, and drink choices.
        /// </summary>
        /// <param name="entree">The entrée.</param>
        /// <param name="side">The side.</param>
        /// <param name="drink">The drink.</param>
        public Combo(Entree entree, Side side, Drink drink) : this()
        {
            SandwichChoice = entree;
            SideChoice = side;
            DrinkChoice = drink;
        }

        /// <summary>
        /// Creates a combo that starts with an existing entrée (for “Make it a Combo” flows).
        /// </summary>
        /// <param name="existingEntree">The entrée instance to include in the combo.</param>
        public Combo(Entree existingEntree) : this()
        {
            SandwichChoice = existingEntree;
        }

        // ---------- Hooking / Unhooking children so changes bubble up ----------

        /// <summary>
        /// Subscribes to <see cref="INotifyPropertyChanged.PropertyChanged"/> on a child item.
        /// </summary>
        /// <param name="child">The child to hook (if it supports notifications).</param>
        private void HookChild(object child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged += OnChildPropertyChanged;
        }

        /// <summary>
        /// Unsubscribes from <see cref="INotifyPropertyChanged.PropertyChanged"/> on a child item.
        /// </summary>
        /// <param name="child">The child to unhook.</param>
        private void UnhookChild(object? child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged -= OnChildPropertyChanged;
        }

        /// <summary>
        /// Bubbles up child property changes to update combo totals and instructions.
        /// </summary>
        private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Any change in a child that could affect price/calories/instructions should bubble up.
            BubbleAll();
        }

        /// <summary>
        /// Replaces the current entrée with <paramref name="newEntree"/> and rehooks change notifications.
        /// </summary>
        /// <param name="newEntree">The new entrée instance.</param>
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
        /// Replaces the current side with <paramref name="newSide"/> and rehooks change notifications.
        /// </summary>
        /// <param name="newSide">The new side instance.</param>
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
        /// Replaces the current drink with <paramref name="newDrink"/> and rehooks change notifications.
        /// </summary>
        /// <param name="newDrink">The new drink instance.</param>
        private void ReplaceDrink(Drink newDrink)
        {
            if (newDrink is null || ReferenceEquals(newDrink, _drinkChoice)) return;

            UnhookChild(_drinkChoice);
            _drinkChoice = newDrink;
            HookChild(_drinkChoice);

            OnPropertyChanged(nameof(DrinkChoice));
            BubbleAll();
        }

        // ---------- Name lists for ComboBox selections ----------

        /// <summary>
        /// Display names for all available entrées (used by UI selectors).
        /// </summary>
        public static string[] AllEntreeNames { get; } = new[]
        {
            "Custom Sandwich", "California Club Wrap", "Club Sub",
            "Italian Sub", "Mediterranean Wrap", "Turkey Cranberry Sandwich",
            "Veggie Sandwich"
        };

        /// <summary>
        /// Display names for all available sides (used by UI selectors).
        /// </summary>
        public static string[] AllSideNames { get; } = new[]
        {
            "Chips", "Cookies", "Side Salad", "Apple"
        };

        /// <summary>
        /// Display names for all available drinks (used by UI selectors).
        /// </summary>
        public static string[] AllDrinkNames { get; } = new[]
        {
            "Fountain Drink", "Iced Tea", "Lemonade"
        };

        // ---------- Bindable selector properties (used by ComboControl dropdowns) ----------

        private string _sandwichChoiceName = "Custom Sandwich";
        /// <summary>
        /// The selected entrée name shown in UI. Changing this swaps the underlying <see cref="SandwichChoice"/>.
        /// </summary>
        public string SandwichChoiceName
        {
            get => _sandwichChoiceName;
            set
            {
                if (_sandwichChoiceName == value) return;
                _sandwichChoiceName = value;
                ReplaceEntreeByName(value);
                OnPropertyChanged();                       // SandwichChoiceName
                OnPropertyChanged(nameof(SandwichChoice));
                OnPropertyChanged(nameof(PreparationInformation));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
            }
        }

        private string _sideChoiceName = "Chips";
        /// <summary>
        /// The selected side name shown in UI. Changing this swaps the underlying <see cref="SideChoice"/>.
        /// </summary>
        public string SideChoiceName
        {
            get => _sideChoiceName;
            set
            {
                if (_sideChoiceName == value) return;
                _sideChoiceName = value;
                ReplaceSideByName(value);
                OnPropertyChanged();                    // SideChoiceName
                OnPropertyChanged(nameof(SideChoice));
                OnPropertyChanged(nameof(PreparationInformation));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
            }
        }

        private string _drinkChoiceName = "Fountain Drink";
        /// <summary>
        /// The selected drink name shown in UI. Changing this swaps the underlying <see cref="DrinkChoice"/>.
        /// </summary>
        public string DrinkChoiceName
        {
            get => _drinkChoiceName;
            set
            {
                if (_drinkChoiceName == value) return;
                _drinkChoiceName = value;
                ReplaceDrinkByName(value);
                OnPropertyChanged();                     // DrinkChoiceName
                OnPropertyChanged(nameof(DrinkChoice));
                OnPropertyChanged(nameof(PreparationInformation));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
            }
        }

        // ---------- Factory switching by name ----------

        /// <summary>
        /// Replaces the entrée by a known display name and emits change notifications.
        /// </summary>
        /// <param name="name">The entrée display name (see <see cref="AllEntreeNames"/>).</param>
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
        /// Replaces the side by a known display name and emits change notifications.
        /// </summary>
        /// <param name="name">The side display name (see <see cref="AllSideNames"/>).</param>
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
        /// Replaces the drink by a known display name and emits change notifications.
        /// </summary>
        /// <param name="name">The drink display name (see <see cref="AllDrinkNames"/>).</param>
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
