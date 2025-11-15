using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Ingredients
{
    /// <summary>
    /// Represents a single ingredient option for a menu item, including its
    /// name, calories, unit cost, and default/included states.
    /// </summary>
    public sealed class IngredientItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
        void OnPC(string n) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        /// <summary>
        /// Create a new ingredient item for the given <paramref name="ingredient"/>.
        /// Use <paramref name="isDefault"/> to mark it as part of the recipe by default.
        /// </summary>
        public IngredientItem(IngredientType ingredient, bool isDefault = false)
        {
            Ingredient = ingredient;
            Name = DisplayName(ingredient);
            Calories = CaloriesFor(ingredient);
            UnitCost = UnitCostFor(ingredient);
            Default = isDefault;
            _included = isDefault;                   // <- matches the recipe by default
        }

        public IngredientType Ingredient { get; }
        public string Name { get; }
        public uint Calories { get; }
        public decimal UnitCost { get; }

        private bool _included;
        /// <summary>
        /// Whether this ingredient is currently included in the item.
        /// Defaults to the recipe value (<see cref="Default"/>).
        /// </summary>
        public bool Included
        {
            get => _included;
            set
            {
                if (_included == value) return;
                _included = value;
                OnPropertyChanged();   // nameof(Included)
            }
        }


        /// <summary>
        /// True if this ingredient is part of the item's default recipe.
        /// </summary>
        public bool Default { get; init; }

        public override string ToString() => Name;
        private static string DisplayName(IngredientType t) => t switch
        {
            IngredientType.CheddarCheese => "Cheddar Cheese",
            IngredientType.SwissCheese => "Swiss Cheese",
            IngredientType.ChipotleMayo => "Chipotle Mayo",
            IngredientType.RedOnion => "Red Onion",
            IngredientType.CranberrySauce => "Cranberry Sauce",
            IngredientType.CreamCheese => "Cream Cheese",
            IngredientType.ProvoloneCheese => "Provolone Cheese",
            IngredientType.KalamataOlives => "Kalamata Olives",
            IngredientType.RoastedRedPeppers => "Roasted Red Peppers",
            IngredientType.ItalianDressing => "Italian Dressing",
            IngredientType.RanchDressing => "Ranch Dressing",
            _ => SplitCamel(t.ToString())
        };

        private static string SplitCamel(string s)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var c in s)
            {
                if (char.IsUpper(c) && sb.Length > 0) sb.Append(' ');
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static uint CaloriesFor(IngredientType t) => t switch
        {
            // 80-calorie group (meats/cheeses)
            IngredientType.Bacon or IngredientType.Turkey or IngredientType.Ham
                or IngredientType.CheddarCheese or IngredientType.SwissCheese
                or IngredientType.ProvoloneCheese => 80u,

            // 100-calorie group (premium add-ons)
            IngredientType.Avocado
                or IngredientType.Mayo or IngredientType.ChipotleMayo => 100u,

            // 5-calorie group (light veggies)
            IngredientType.Lettuce or IngredientType.RedOnion
                or IngredientType.Cucumber or IngredientType.Sprouts => 5u,

            // 10-calorie group (medium veggies)
            IngredientType.Tomato => 10u,

            // 120-calorie group (heavy spreads)
            IngredientType.CranberrySauce or IngredientType.Salami
                or IngredientType.Hummus => 120u,

            // 150-calorie group
            IngredientType.CreamCheese => 150u,

            // 70-calorie group
            IngredientType.FetaCheese or IngredientType.ItalianDressing => 70u,

            // 15-calorie group
            IngredientType.KalamataOlives or IngredientType.RoastedRedPeppers => 15u,

            // 90-calorie group
            IngredientType.Pepperoni => 90u,

            // 200-calorie group
            IngredientType.RanchDressing => 200u,

            _ => 0u
        };


        private static decimal UnitCostFor(IngredientType t) => t switch
        {
            // $0.50 cheeses
            IngredientType.CheddarCheese
                or IngredientType.SwissCheese
                or IngredientType.ProvoloneCheese
                => 0.50m,

            // $1.00 meats / big extras
            IngredientType.Turkey
                or IngredientType.Ham
                or IngredientType.Bacon
                or IngredientType.Avocado
                => 1.00m,

            // $0.25 “small” extras
            IngredientType.RanchDressing
                or IngredientType.KalamataOlives
                => 0.25m,

            // everything else is free
            _ => 0.00m
        };

    }
}
