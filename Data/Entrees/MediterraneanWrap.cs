using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            // Default-included ingredients
            Add(IngredientType.Hummus, def: true, on: true);
            Add(IngredientType.FetaCheese, def: true, on: true);
            Add(IngredientType.KalamataOlives, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.ItalianDressing, def: true, on: true);
            Add(IngredientType.RoastedRedPeppers, def: true, on: true);

            // Optional ingredient (not included by default)
            Add(IngredientType.Avocado, def: false, on: false);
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
        /// short discripyion
        /// </summary>
        public bool Hummus
        {
            get => Ingredients[IngredientType.Hummus].Included;
            set => Ingredients[IngredientType.Hummus].Included = value;
        }
        /// <summary>
        /// italian
        /// </summary>
        public bool ItalianDressing
        {
            get => Ingredients[IngredientType.ItalianDressing].Included;
            set => Ingredients[IngredientType.ItalianDressing].Included = value;
        }

        /// <summary>
        /// Gets the medium baseline price for this specialty wrap.
        /// Adds <c>$1.00</c> if avocado is included.
        /// Size scaling (Small −$3, Medium base, Large +$2)
        /// is handled by <see cref="Entree.Price"/>.
        /// </summary>
        protected override decimal MediumBasePrice
        {
            get
            {
                decimal m = 7.99m;
                if (Ingredients[IngredientType.Avocado].Included) m += 1.00m;
                return m;
            }
        }

        /// <summary>
        /// Helper method to register an ingredient with its default and included state.
        /// </summary>
        /// <param name="t">The type of ingredient.</param>
        /// <param name="def"><c>true</c> if the ingredient is part of the default recipe.</param>
        /// <param name="on"><c>true</c> if the ingredient should initially be included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}

