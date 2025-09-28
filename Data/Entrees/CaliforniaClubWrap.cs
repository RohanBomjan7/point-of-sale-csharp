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
    /// Represents a California-style club sandwich served in a wrap.
    /// <para>
    /// Defaults:
    /// <list type="bullet">
    ///   <item><description>Bread = <see cref="BreadType.Wrap"/></description></item>
    ///   <item><description>Size = <see cref="SizeType.Medium"/></description></item>
    ///   <item><description>Includes turkey, bacon, avocado, Swiss cheese, tomato, sprouts, and mayo</description></item>
    /// </list>
    /// Bread and size rules are enforced by <see cref="Entree"/>.
    /// </para>
    /// </summary>
    public sealed class CaliforniaClubWrap : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CaliforniaClubWrap"/> class
        /// with wrap bread, medium size, and its default ingredients.
        /// </summary>
        public CaliforniaClubWrap() : base(BreadType.Wrap)
        {
            // Default ingredients included for this wrap
            Add(IngredientType.Turkey, def: true, on: true);
            Add(IngredientType.Bacon, def: true, on: true);
            Add(IngredientType.Avocado, def: true, on: true);
            Add(IngredientType.SwissCheese, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.Sprouts, def: true, on: true);
            Add(IngredientType.Mayo, def: true, on: true);
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "California Club Wrap";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description => "A California-style club in a wrap";

        /// <summary>
        /// Gets the medium baseline price for this specialty item.
        /// <para>
        /// Price adjustments (applied automatically in <see cref="Entree.Price"/>):
        /// <list type="bullet">
        ///   <item><description>Small: −$3.00 from medium price</description></item>
        ///   <item><description>Medium: baseline ($9.49)</description></item>
        ///   <item><description>Large: +$2.00 from medium price</description></item>
        /// </list>
        /// </para>
        /// </summary>
        protected override decimal MediumBasePrice => 9.49m;

        /// <summary>
        /// Adds an ingredient to the wrap with its default and current inclusion values.
        /// </summary>
        /// <param name="t">The <see cref="IngredientType"/> being added.</param>
        /// <param name="def"><c>true</c> if this ingredient is part of the default recipe; otherwise <c>false</c>.</param>
        /// <param name="on"><c>true</c> if this ingredient is currently included; otherwise <c>false</c>.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
