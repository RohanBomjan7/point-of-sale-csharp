using System;
using System.Collections.Generic;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a fully customizable sandwich entrée that allows the user
    /// to select any combination of ingredients, bread type, and size.
    /// </summary>
    /// <remarks>
    /// <para><b>Defaults:</b></para>
    /// <list type="bullet">
    ///   <item><description>Bread = <see cref="BreadType.Wheat"/></description></item>
    ///   <item><description>Size = <see cref="SizeType.Medium"/></description></item>
    ///   <item><description>Default included ingredients: lettuce, tomato, cucumber, red onion</description></item>
    /// </list>
    /// </remarks>
    public sealed class CustomSandwich : Entree
    {
        /// <summary>
        /// Tracks the order in which ingredients were added by the user.
        /// This ensures that <see cref="PreparationInformation"/> outputs
        /// "Add ..." instructions in the correct selection order.
        /// </summary>
        private readonly List<IngredientType> _addOrder = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSandwich"/> class.
        /// Sets the default bread to wheat and initializes ingredients with
        /// appropriate default and inclusion values.
        /// </summary>
        public CustomSandwich() : base(BreadType.Wheat)
        {
            // Seed ALL ingredients so tests (e.g. SwissCheese) can always find them.
            // true  => default recipe (Included initially)
            // false => optional ingredient (Excluded initially)
            SetIngredients(new[]
            {
                // Default veg
                (IngredientType.Lettuce,    true),
                (IngredientType.Tomato,     true),
                (IngredientType.Cucumber,   true),
                (IngredientType.RedOnion,   true),

                // Meats
                (IngredientType.Turkey,         false),
                (IngredientType.Ham,            false),
                (IngredientType.Bacon,          false),
                (IngredientType.Salami,         false),
                (IngredientType.Pepperoni,      false),

                // Cheeses
                (IngredientType.CheddarCheese,  false),
                (IngredientType.SwissCheese,    false),
                (IngredientType.ProvoloneCheese,false),
                (IngredientType.CreamCheese,    false),
                (IngredientType.FetaCheese,     false),

                // Sauces / spreads / dressings
                (IngredientType.Mayo,           false),
                (IngredientType.ChipotleMayo,   false),
                (IngredientType.RanchDressing,  false),
                (IngredientType.ItalianDressing,false),
                (IngredientType.Hummus,         false),
                (IngredientType.CranberrySauce, false),

                // Extras / toppings
                (IngredientType.Avocado,        false),
                (IngredientType.KalamataOlives, false),
                (IngredientType.RoastedRedPeppers, false),
                (IngredientType.Sprouts,        false)
            });
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Custom Sandwich";

        /// <summary>
        /// Gets a short user-friendly description of this sandwich.
        /// </summary>
        public override string Description =>
            "Create your own sandwich with custom bread and toppings";

        /// <summary>
        /// Gets the unscaled medium base price for a custom sandwich.
        /// </summary>
        /// <remarks>
        /// Final price = 
        /// <c>5.99 + Σ(IngredientItem.UnitCost)</c>,  
        /// then scaled according to <see cref="Size"/>.
        /// </remarks>
        protected override decimal MediumBasePrice => 5.99m;

        /// <summary>
        /// Ensures that an ingredient exists in the <see cref="Ingredients"/> dictionary.
        /// If missing, it is added using the base <see cref="Entree.AddIngredient"/>
        /// helper so that change notifications are correctly wired.
        /// </summary>
        /// <param name="type">The ingredient to confirm or add.</param>
        private void EnsureIngredientExists(IngredientType type)
        {
            if (!Ingredients.ContainsKey(type))
            {
                // Use base.AddIngredient so PropertyChanged is hooked up.
                base.AddIngredient(type, isDefault: false, included: false);
            }
        }

        /// <summary>
        /// Adds or removes a specified ingredient from the sandwich.
        /// If added, the ingredient is recorded in the internal add-order list.
        /// </summary>
        /// <param name="type">The ingredient to adjust.</param>
        /// <param name="include">Whether the ingredient should be included.</param>
        public void AddIngredient(IngredientType type, bool include = true)
        {
            EnsureIngredientExists(type);

            bool wasIncluded = Ingredients[type].Included;
            Ingredients[type].Included = include;

            if (include && !wasIncluded)
            {
                _addOrder.Remove(type);
                _addOrder.Add(type);
            }
            else if (!include && wasIncluded)
            {
                _addOrder.Remove(type);
            }
        }

        /// <summary>
        /// Provides a breakdown of calories for debugging purposes.
        /// </summary>
        /// <returns>
        /// The sum of unscaled bread calories and calories of all included ingredients.
        /// </returns>
        public int DebugCaloriesBreakdown()
        {
            int bread = BreadBaseCalories;
            int sumIngredients = 0;

            foreach (var ing in Ingredients.Values)
            {
                if (ing.Included)
                    sumIngredients += (int)ing.Calories;
            }

            return bread + sumIngredients;
        }

        /// <summary>
        /// Gets the preparation instructions describing how to make this sandwich.
        /// </summary>
        /// <remarks>
        /// Instructions include:
        /// <list type="number">
        ///   <item><description>Bread choice (if different from default)</description></item>
        ///   <item><description>Size (if not a wrap)</description></item>
        ///   <item><description>"Add ..." lines for each selected ingredient, in the order added</description></item>
        /// </list>
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != DefaultBread)
                    info.Add("Use " + BreadDisplay(Bread));

                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                foreach (var type in _addOrder)
                {
                    if (Ingredients[type].Included)
                        info.Add("Add " + Ingredients[type].Name);
                }

                return info;
            }
        }
    }
}
