using System;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents an Italian-inspired sub with savory meats, cheeses, and vegetables.
    /// Inherits common behavior from <see cref="Entree"/>.
    /// </summary>
    public sealed class ItalianSub : Entree
    {
        /// <summary>
        /// Creates a new <see cref="ItalianSub"/> on hoagie bread with default ingredients included.
        /// </summary>
        public ItalianSub() : base(BreadType.Hoagie)
        {
            // Default ingredients: included = true, default = true
            Add(IngredientType.Salami, def: true, on: true);
            Add(IngredientType.Pepperoni, def: true, on: true);
            Add(IngredientType.Ham, def: true, on: true);
            Add(IngredientType.ProvoloneCheese, def: true, on: true);
            Add(IngredientType.CheddarCheese, def: true, on: true);
            Add(IngredientType.Lettuce, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.ItalianDressing, def: true, on: true);
            Add(IngredientType.RoastedRedPeppers, def: true, on: true);

            // Optional / non-default ingredients: included = false, default = false
            // These are needed for the Milestone 9 tests:
            Add(IngredientType.Bacon, def: false, on: false);
            Add(IngredientType.SwissCheese, def: false, on: false);
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Italian Sub";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description =>
            "An Italian-inspired sub with layers of savory meats and cheeses";

        /// <summary>
        /// Gets the medium baseline price for this specialty sub.
        /// Size scaling (Small −$3, Medium base, Large +$2)
        /// is handled by <see cref="Entree.Price"/>.
        /// </summary>
        protected override decimal MediumBasePrice => 10.99m;

        /// <summary>
        /// Helper method to add an ingredient to the entrée using the
        /// base <see cref="Entree.AddIngredient"/> so that PropertyChanged
        /// events are wired correctly.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def">
        /// <c>true</c> if this ingredient is part of the default recipe; otherwise <c>false</c>.
        /// </param>
        /// <param name="on">
        /// <c>true</c> if the ingredient is included by default; otherwise <c>false</c>.
        /// </param>
        private void Add(IngredientType t, bool def, bool on) =>
            base.AddIngredient(t, def, on);
    }
}
