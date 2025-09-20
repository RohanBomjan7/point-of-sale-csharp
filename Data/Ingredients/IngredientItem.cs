using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Ingredients
{
    /// <summary>
    /// Represents a single ingredient option for a menu item, including its
    /// name, calorie value, unit cost, and default/included states.
    /// </summary>
    public class IngredientItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IngredientItem"/> class
        /// for the specified <paramref name="ingredient"/>. 
        /// Automatically assigns display name, calorie value, and unit cost.
        /// </summary>
        /// <param name="ingredient">The type of ingredient.</param>
        public IngredientItem(IngredientType ingredient)
        {
            Ingredient = ingredient;
            Name = DisplayName(ingredient);
            Calories = CaloriesFor(ingredient);
            UnitCost = UnitCostFor(ingredient);
        }

        /// <summary>
        /// Gets the <see cref="IngredientType"/> represented by this item.
        /// </summary>
        public IngredientType Ingredient { get; }

        /// <summary>
        /// Gets the user-friendly display name of the ingredient (e.g., "Red Onion").
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the calorie value for this ingredient.
        /// </summary>
        public uint Calories { get; }

        /// <summary>
        /// Gets the unit cost for this ingredient when added to a custom sandwich.
        /// </summary>
        public decimal UnitCost { get; }

        /// <summary>
        /// Gets or sets a value indicating whether this ingredient
        /// is currently included in its menu item.
        /// Defaults to <c>false</c>.
        /// </summary>
        public bool Included { get; set; } = false;

        /// <summary>
        /// Gets a value indicating whether this ingredient is part of the
        /// default recipe of its menu item.
        /// Defaults to <c>false</c>.
        /// </summary>
        public bool Default { get; init; } = false;

        /// <summary>
        /// Returns a display string for the given ingredient type.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <returns>A user-friendly display name.</returns>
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
        /// Splits a camel-case enum name into a spaced string.
        /// </summary>
        /// <param name="s">The input string (camel-case).</param>
        /// <returns>A string with spaces inserted before capital letters.</returns>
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

        /// <summary>
        /// Returns the default calorie value for a given ingredient type.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <returns>The calories for that ingredient.</returns>
        private static uint CaloriesFor(IngredientType t) => t switch
        {
            // 80-calorie group
            IngredientType.Turkey or IngredientType.Ham or IngredientType.CheddarCheese
                or IngredientType.SwissCheese or IngredientType.ProvoloneCheese => 80u,

            // 100-calorie group
            IngredientType.Bacon or IngredientType.Avocado or IngredientType.Mayo
                or IngredientType.ChipotleMayo => 100u,

            // 5-calorie group
            IngredientType.Lettuce or IngredientType.RedOnion or IngredientType.Cucumber
                or IngredientType.Sprouts => 5u,

            // 10-calorie group
            IngredientType.Tomato => 10u,

            // 120-calorie group
            IngredientType.CranberrySauce or IngredientType.Salami or IngredientType.Hummus => 120u,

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

        /// <summary>
        /// Returns the default unit cost for a given ingredient type.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <returns>The cost of that ingredient when added.</returns>
        private static decimal UnitCostFor(IngredientType t) => t switch
        {
            // $1.00 group
            IngredientType.Turkey or IngredientType.Ham or IngredientType.Bacon
                or IngredientType.Salami or IngredientType.Pepperoni or IngredientType.Avocado
                or IngredientType.CheddarCheese or IngredientType.SwissCheese
                or IngredientType.ProvoloneCheese or IngredientType.CranberrySauce
                or IngredientType.CreamCheese or IngredientType.Hummus => 1.00m,

            // $0.50 group
            IngredientType.RoastedRedPeppers or IngredientType.KalamataOlives => 0.50m,

            // $0.00 group
            _ => 0.00m
        };
    }
}


