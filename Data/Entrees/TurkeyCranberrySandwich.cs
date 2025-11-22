using System;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a festive sandwich with turkey, cranberry sauce, and cream cheese.
    /// Defaults to wheat bread and medium size; enforces bread/size rules via <see cref="Entree"/>.
    /// </summary>
    public sealed class TurkeyCranberrySandwich : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TurkeyCranberrySandwich"/> class
        /// on wheat bread with its default and optional ingredients.
        /// </summary>
        public TurkeyCranberrySandwich() : base(BreadType.Wheat)
        {
            SetIngredients(new[]
            {
                (IngredientType.CranberrySauce,  true),
                (IngredientType.CreamCheese,     true),
                (IngredientType.ProvoloneCheese, false), // optional extra, not default
                (IngredientType.RedOnion,        true),
                (IngredientType.Turkey,          true),
                (IngredientType.Bacon,           false),
                (IngredientType.Avocado,         false),
                (IngredientType.SwissCheese,     false)  // needed for unit tests
            });
        }

        /// <summary>
        /// Convenience property to toggle provolone cheese.
        /// </summary>
        public bool ProvoloneCheese
        {
            get => Ingredients[IngredientType.ProvoloneCheese].Included;
            set => Ingredients[IngredientType.ProvoloneCheese].Included = value;
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Turkey Cranberry Sandwich";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description =>
            "A festive sandwich with turkey, cranberry sauce, and cream cheese";

        /// <summary>
        /// Gets the medium baseline price with sandwich-specific adjustments.
        /// Adds <c>$0.50</c> if both cheeses (cream + provolone) are included.
        /// Size scaling (Small −$3, Medium base, Large +$2) is applied by <see cref="Entree.Price"/>.
        /// </summary>
        protected override decimal MediumBasePrice
        {
            get
            {
                decimal m = 8.49m;

                bool cream = Ingredients[IngredientType.CreamCheese].Included;
                bool prov = Ingredients[IngredientType.ProvoloneCheese].Included;

                if (cream && prov) m += 0.50m;

                return m;
            }
        }

        /// <summary>
        /// Helper method to register an ingredient with its default and included state
        /// using the base <see cref="Entree.AddIngredient"/> so that
        /// PropertyChanged events are correctly wired.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def"><c>true</c> if the ingredient is part of the default recipe.</param>
        /// <param name="on"><c>true</c> if the ingredient should initially be included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            base.AddIngredient(t, def, on);
    }
}
