using System;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a vegetarian sandwich with crisp vegetables and two cheeses.
    /// Defaults to sourdough bread and medium size; bread/size rules are enforced by <see cref="Entree"/>.
    /// </summary>
    public sealed class VeggieSandwich : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VeggieSandwich"/> class
        /// on sourdough bread with its default vegetarian ingredients.
        /// </summary>
        public VeggieSandwich() : base(BreadType.Sourdough)
        {
            // Default-included ingredients (included = true, default = true)
            Add(IngredientType.ProvoloneCheese, def: true, on: true);
            Add(IngredientType.CreamCheese, def: true, on: true);
            Add(IngredientType.Avocado, def: true, on: true);
            Add(IngredientType.Lettuce, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.ChipotleMayo, def: true, on: true);

            // Optional / non-default ingredients (needed for tests)
            Add(IngredientType.Bacon, def: false, on: false);
            Add(IngredientType.SwissCheese, def: false, on: false);
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Veggie Sandwich";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description =>
            "A vegetarian sandwich piled high with crisp veggies and two cheeses";

        /// <summary>
        /// Gets the medium baseline price for this sandwich.
        /// Size scaling (Small −$3, Medium base, Large +$2) is applied by <see cref="Entree.Price"/>.
        /// Ingredient surcharges are handled by <see cref="Entree.AddedIngredientsCost"/>.
        /// </summary>
        protected override decimal MediumBasePrice => 7.99m;

        /// <summary>
        /// Helper method to register an ingredient with its default and included state,
        /// using the base <see cref="Entree.AddIngredient"/> so that PropertyChanged
        /// events are correctly wired.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def"><c>true</c> if the ingredient is part of the default recipe.</param>
        /// <param name="on"><c>true</c> if the ingredient should initially be included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            base.AddIngredient(t, def, on);
    }
}
