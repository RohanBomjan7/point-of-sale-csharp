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
    /// Represents a single ingredient option for a menu item.
    /// Stores nutritional data, pricing, default status, and whether
    /// the ingredient is currently included on the item.
    /// Supports <see cref="INotifyPropertyChanged"/> to update UI elements
    /// when an ingredient is toggled on or off.
    /// </summary>
    public class IngredientItem : INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when an ingredient property changes, such as when
        /// <see cref="Included"/> is toggled.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">The name of the changed property.</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        /// <summary>
        /// Initializes a new <see cref="IngredientItem"/> based on the given
        /// <see cref="IngredientType"/>. Automatically populates its display name,
        /// calorie value, and cost, and sets default inclusion if specified.
        /// </summary>
        /// <param name="ingredient">The type of ingredient.</param>
        /// <param name="isDefault">
        /// Whether this ingredient is part of the default configuration
        /// for an entrée or salad.
        /// </param>
        public IngredientItem(IngredientType ingredient, bool isDefault = false)
        {
            Ingredient = ingredient;
            Name = DisplayName(ingredient);
            Calories = CaloriesFor(ingredient);
            UnitCost = UnitCostFor(ingredient);
            Default = isDefault;
            _included = isDefault;
        }

        /// <summary>
        /// Gets the underlying ingredient type this item represents.
        /// </summary>
        public IngredientType Ingredient { get; }

        /// <summary>
        /// Gets the human-readable display name of the ingredient.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the calorie value of one unit of this ingredient.
        /// </summary>
        public uint Calories { get; }

        /// <summary>
        /// Gets the additional price added when this ingredient is included.
        /// </summary>
        public decimal UnitCost { get; }

        /// <summary>
        /// Backing field for <see cref="Included"/>.
        /// </summary>
        private bool _included;

        /// <summary>
        /// Gets or sets whether the ingredient is currently included.
        /// Triggers UI updates via <see cref="PropertyChanged"/>.
        /// </summary>
        public bool Included
        {
            get => _included;
            set
            {
                if (_included == value) return;
                _included = value;
                OnPropertyChanged(); // "Included"
            }
        }

        /// <summary>
        /// Gets a value indicating whether this ingredient was included by default.
        /// Default ingredients generally start included, whereas optional ingredients do not.
        /// </summary>
        public bool Default { get; init; }

        /// <summary>
        /// Returns the ingredient's display name as its string representation.
        /// </summary>
        /// <returns>ingredients</returns>
        public override string ToString() => Name;

        /// <summary>
        /// display name
        /// </summary>
        /// <param name="t">e</param>
        /// <returns>r</returns>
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

        /// <summary>
        /// Splits a PascalCase or camelCase identifier into separate words
        /// </summary>
        /// <param name="s">s</param>
        /// <returns>r</returns>
        private static string SplitCamel(string s)
        {
            var sb = new StringBuilder();
            foreach (var c in s)
            {
                if (char.IsUpper(c) && sb.Length > 0)
                    sb.Append(' ');
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>
        /// Returns the estimated calorie count for a given ingredient type.
        /// </summary>
        /// <param name="t">a</param>
        /// <returns>r</returns>
        private static uint CaloriesFor(IngredientType t) => t switch
        {
            IngredientType.Bacon
                or IngredientType.Turkey
                or IngredientType.Ham
                or IngredientType.CheddarCheese
                or IngredientType.SwissCheese
                or IngredientType.ProvoloneCheese
                    => 80u,

            IngredientType.Avocado
                or IngredientType.Mayo
                or IngredientType.ChipotleMayo
                    => 100u,

            IngredientType.Lettuce
                or IngredientType.RedOnion
                or IngredientType.Cucumber
                or IngredientType.Sprouts
                    => 5u,

            IngredientType.Tomato => 10u,

            IngredientType.CranberrySauce
                or IngredientType.Salami
                or IngredientType.Hummus
                    => 120u,

            IngredientType.CreamCheese => 150u,

            IngredientType.FetaCheese
                or IngredientType.ItalianDressing
                    => 70u,

            IngredientType.KalamataOlives
                or IngredientType.RoastedRedPeppers
                    => 15u,

            IngredientType.Pepperoni => 90u,

            IngredientType.RanchDressing => 200u,

            _ => 0u
        };

        /// <summary>
        /// Used to populate the <see cref="UnitCost"/> property.
        /// </summary>
        /// <param name="t">h</param>
        /// <returns>Returns the additional price charged when the Ingredient is included.</returns>
        private static decimal UnitCostFor(IngredientType t) => t switch
        {
            IngredientType.CheddarCheese
                or IngredientType.SwissCheese
                or IngredientType.ProvoloneCheese
                    => 0.50m,

            IngredientType.Turkey
                or IngredientType.Ham
                or IngredientType.Bacon
                or IngredientType.Avocado
                    => 1.00m,

            IngredientType.RanchDressing
                or IngredientType.KalamataOlives
                    => 0.25m,

            _ => 0.00m
        };
    }
}
