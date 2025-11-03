using System;
using System.Collections.Generic;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a classic club sub sandwich.
    /// <para>
    /// Defaults:
    /// <list type="bullet">
    ///   <item><description>Bread = <see cref="BreadType.Hoagie"/></description></item>
    ///   <item><description>Size = <see cref="SizeType.Medium"/> (enforced by <see cref="Entree"/>)</description></item>
    ///   <item><description>Default ingredients included: turkey, ham, bacon, cheddar cheese, chipotle mayo, lettuce, tomato, red onion</description></item>
    ///   <item><description>Optional adds (not included by default): Swiss cheese, avocado</description></item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class ClubSub : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClubSub"/> class
        /// with hoagie bread and default ingredients included.
        /// </summary>
        public ClubSub() : base(BreadType.Hoagie)
        {
            // Defaults: included = true, default = true
            Add(IngredientType.Turkey, def: true, on: true);
            Add(IngredientType.Ham, def: true, on: true);
            Add(IngredientType.Bacon, def: true, on: true);
            Add(IngredientType.CheddarCheese, def: true, on: true);
            Add(IngredientType.ChipotleMayo, def: true, on: true);
            Add(IngredientType.Lettuce, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.RedOnion, def: true, on: true);

            // Optional (non-default) adds: included = false, default = false
            Add(IngredientType.SwissCheese, def: false, on: false);
            Add(IngredientType.Avocado, def: false, on: false);
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Club Sub";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description => "Classic club sandwich stacked high";
        /// <summary>
        /// swisss
        /// </summary>
        public bool SwissCheese
        {
            get => Ingredients[IngredientType.SwissCheese].Included;
            set => Ingredients[IngredientType.SwissCheese].Included = value;
        }
        /// <summary>
        /// avocado
        /// </summary>
        public bool Avocado
        {
            get => Ingredients[IngredientType.Avocado].Included;
            set => Ingredients[IngredientType.Avocado].Included = value;
        }
        /// <summary>
        /// Gets the medium baseline price for this specialty item.
        /// <para>
        /// Price rules:
        /// <list type="bullet">
        ///   <item><description>Base = $8.99</description></item>
        ///   <item><description>+ $1.00 if both cheeses (cheddar and Swiss) are included</description></item>
        ///   <item><description>+ $1.00 if avocado is included</description></item>
        ///   <item><description>Size scaling applied by <see cref="Entree.Price"/></description></item>
        /// </list>
        /// </para>
        /// </summary>
        protected override decimal MediumBasePrice
        {
            get
            {
                decimal m = 8.99m;

                bool cheddar = Ingredients[IngredientType.CheddarCheese].Included;
                bool swiss = Ingredients[IngredientType.SwissCheese].Included;
                if (cheddar && swiss) m += 1.00m;

                if (Ingredients[IngredientType.Avocado].Included) m += 0.50m;

                return m;
            }
        }

        /// <summary>
        /// Registers an ingredient for this sandwich with default and current inclusion values.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def"><c>true</c> if this ingredient is part of the default recipe; otherwise <c>false</c>.</param>
        /// <param name="on"><c>true</c> if this ingredient is currently included; otherwise <c>false</c>.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
