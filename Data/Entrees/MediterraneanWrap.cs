using System;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a vegetarian Mediterranean-style wrap.
    /// Defaults to wrap bread and medium size; bread/size rules enforced by <see cref="Entree"/>.
    /// </summary>
    public sealed class MediterraneanWrap : Entree
    {
        /// <summary>
        /// Creates a new <see cref="MediterraneanWrap"/> on wrap bread
        /// with its default ingredient configuration.
        /// </summary>
        public MediterraneanWrap() : base(BreadType.Wrap)
        {
            // Default-included ingredients (included = true, default = true)
            Add(IngredientType.Hummus, def: true, on: true);
            Add(IngredientType.FetaCheese, def: true, on: true);
            Add(IngredientType.KalamataOlives, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.ItalianDressing, def: true, on: true);
            Add(IngredientType.RoastedRedPeppers, def: true, on: true);

            // Optional ingredients (not included by default, default = false)
            Add(IngredientType.Avocado, def: false, on: false);
            Add(IngredientType.Bacon, def: false, on: false);
            Add(IngredientType.SwissCheese, def: false, on: false);
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Mediterranean Wrap";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description => "A vegetarian Mediterranean-style wrap";

        /// <summary>
        /// Convenience property for toggling hummus.
        /// </summary>
        public bool Hummus
        {
            get => Ingredients[IngredientType.Hummus].Included;
            set => Ingredients[IngredientType.Hummus].Included = value;
        }

        /// <summary>
        /// Convenience property for toggling Italian dressing.
        /// </summary>
        public bool ItalianDressing
        {
            get => Ingredients[IngredientType.ItalianDressing].Included;
            set => Ingredients[IngredientType.ItalianDressing].Included = value;
        }

        /// <summary>
        /// Gets the medium baseline price for this specialty wrap.
        /// Size scaling (Small −$3, Medium base, Large +$2)
        /// is handled by <see cref="Entree.Price"/>.
        /// Additional ingredient costs are handled by
        /// <see cref="Entree.AddedIngredientsCost"/>.
        /// </summary>
        protected override decimal MediumBasePrice => 7.99m;

        /// <summary>
        /// Helper method to register an ingredient with its default and included state,
        /// using the base <see cref="Entree.AddIngredient"/> so that PropertyChanged
        /// events are correctly wired.
        /// </summary>
        /// <param name="t">The type of ingredient.</param>
        /// <param name="def"><c>true</c> if the ingredient is part of the default recipe.</param>
        /// <param name="on"><c>true</c> if the ingredient should initially be included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            base.AddIngredient(t, def, on);
    }
}
