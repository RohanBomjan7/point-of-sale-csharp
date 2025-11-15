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
    /// together at 20% off the sum of their prices.
    /// </summary>
    public sealed class Combo : IMenuItem, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void BubbleAll()
        {
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }

        // Backing fields
        private Entree _sandwichChoice = new CustomSandwich();
        private Drink _drinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
        private Side _sideChoice = new Chips();

        // Public children (always go through these so hooks stay correct)
        public Entree SandwichChoice
        {
            get => _sandwichChoice;
            set => ReplaceEntree(value);
        }

        public Side SideChoice
        {
            get => _sideChoice;
            set => ReplaceSide(value);
        }

        public Drink DrinkChoice
        {
            get => _drinkChoice;
            set => ReplaceDrink(value);
        }

        public string Name => "Combo";
        public string Description => "A sandwich plus your choice of side and drink (20% off)";

        /// <summary>Discounted price = 80% of (entrée + side + drink).</summary>
        public decimal Price =>
            Math.Round(0.80m * ((_sandwichChoice?.Price ?? 0m) +
                                (_sideChoice?.Price ?? 0m) +
                                (_drinkChoice?.Price ?? 0m)),
                       2, MidpointRounding.AwayFromZero);

        /// <summary>Total calories = entrée + side + drink.</summary>
        public uint Calories =>
            (uint)((_sandwichChoice?.Calories ?? 0) +
                   (_sideChoice?.Calories ?? 0) +
                   (_drinkChoice?.Calories ?? 0));

        /// <summary>Prep lines include the names and each child’s prep info.</summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>
                {
                    $"Sandwich: {_sandwichChoice.Name}"
                };
                foreach (var s in _sandwichChoice.PreparationInformation) info.Add("\t" + s);

                info.Add($"Side: {_sideChoice.Name}");
                foreach (var s in _sideChoice.PreparationInformation) info.Add("\t" + s);

                info.Add($"Drink: {_drinkChoice.Name}");
                foreach (var s in _drinkChoice.PreparationInformation) info.Add("\t" + s);

                return info;
            }
        }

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


        public override string ToString() => Name;

        // Constructors
        public Combo()
        {
            // Use properties to attach hooks
            SandwichChoice = new CustomSandwich();
            DrinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
            SideChoice = new Chips();

            _sandwichChoiceName = "Custom Sandwich";
            _sideChoiceName = "Chips";
            _drinkChoiceName = "Fountain Drink";
        }

        public Combo(Entree entree, Side side, Drink drink) : this()
        {
            SandwichChoice = entree;
            SideChoice = side;
            DrinkChoice = drink;
        }

        public Combo(Entree existingEntree) : this()
        {
            SandwichChoice = existingEntree;
        }

        // Hooking/unhooking children
        private void HookChild(object child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged += OnChildPropertyChanged;
        }

        private void UnhookChild(object? child)
        {
            if (child is INotifyPropertyChanged npc)
                npc.PropertyChanged -= OnChildPropertyChanged;
        }

        private void OnChildPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Any child change can affect totals/instructions
            BubbleAll();
        }

        private void ReplaceEntree(Entree newEntree)
        {
            if (newEntree is null || ReferenceEquals(newEntree, _sandwichChoice)) return;
            UnhookChild(_sandwichChoice);
            _sandwichChoice = newEntree;
            HookChild(_sandwichChoice);
            OnPropertyChanged(nameof(SandwichChoice));
            BubbleAll();
        }

        private void ReplaceSide(Side newSide)
        {
            if (newSide is null || ReferenceEquals(newSide, _sideChoice)) return;
            UnhookChild(_sideChoice);
            _sideChoice = newSide;
            HookChild(_sideChoice);
            OnPropertyChanged(nameof(SideChoice));
            BubbleAll();
        }

        private void ReplaceDrink(Drink newDrink)
        {
            if (newDrink is null || ReferenceEquals(newDrink, _drinkChoice)) return;
            UnhookChild(_drinkChoice);
            _drinkChoice = newDrink;
            HookChild(_drinkChoice);
            OnPropertyChanged(nameof(DrinkChoice));
            BubbleAll();
        }

        // Name lists for dropdowns
        public static string[] AllEntreeNames { get; } =
        {
            "Custom Sandwich", "California Club Wrap", "Club Sub",
            "Italian Sub", "Mediterranean Wrap", "Turkey Cranberry Sandwich",
            "Veggie Sandwich"
        };

        public static string[] AllSideNames { get; } =
        {
            "Chips", "Cookies", "Side Salad", "Apple"
        };

        public static string[] AllDrinkNames { get; } =
        {
            "Fountain Drink", "Iced Tea", "Lemonade"
        };

        // Bindable selector properties
        private string _sandwichChoiceName = "Custom Sandwich";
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

        private string _sideChoiceName = "Chips";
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

        private string _drinkChoiceName = "Fountain Drink";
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

        // Factory switching by name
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
