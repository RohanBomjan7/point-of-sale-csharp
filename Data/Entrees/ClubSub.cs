using System;
using System.Collections.Generic;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents the Club Sub entrée, a classic deli-style sandwich
    /// served on hoagie bread and loaded with premium meats, cheese,
    /// vegetables, and sauces. Includes default and optional ingredients
    /// and supports customization through the base <see cref="Entree"/> class.
    /// <para>
    /// <b>Defaults:</b>
    /// <list type="bullet">
    ///   <item><description>Bread: <see cref="BreadType.Hoagie"/></description></item>
    ///   <item><description>Size: <see cref="SizeType.Medium"/></description></item>
    ///   <item><description>Included ingredients: turkey, ham, bacon, cheddar cheese, chipotle mayo, lettuce, tomato, red onion</description></item>
    ///   <item><description>Optional ingredients (not included): Swiss cheese, avocado</description></item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class ClubSub : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClubSub"/> class.
        /// Sets bread to <see cref="BreadType.Hoagie"/> and populates
        /// default and optional ingredients.
        /// </summary>
        public ClubSub() : base(BreadType.Hoagie)
        {
            // Defaults (included)
            AddIngredient(IngredientType.Turkey, isDefault: true, included: true);
            AddIngredient(IngredientType.Ham, isDefault: true, included: true);
            AddIngredient(IngredientType.Bacon, isDefault: true, included: true);
            AddIngredient(IngredientType.CheddarCheese, isDefault: true, included: true);
            AddIngredient(IngredientType.ChipotleMayo, isDefault: true, included: true);
            AddIngredient(IngredientType.Lettuce, isDefault: true, included: true);
            AddIngredient(IngredientType.Tomato, isDefault: true, included: true);
            AddIngredient(IngredientType.RedOnion, isDefault: true, included: true);

            // Optional add-ons (not included)
            AddIngredient(IngredientType.SwissCheese, isDefault: false, included: false);
            AddIngredient(IngredientType.Avocado, isDefault: false, included: false);
        }

        /// <summary>
        /// Gets the display name for this entrée.
        /// </summary>
        public override string Name => "Club Sub";

        /// <summary>
        /// Gets a short marketing description for menu display.
        /// </summary>
        public override string Description =>
            "Classic club sandwich stacked high";

        /// <summary>
        /// Gets or sets whether Swiss cheese is included on the Club Sub.
        /// A convenience wrapper around the ingredient dictionary.
        /// </summary>
        public bool SwissCheese
        {
            get => Ingredients[IngredientType.SwissCheese].Included;
            set => Ingredients[IngredientType.SwissCheese].Included = value;
        }

        /// <summary>
        /// Gets or sets whether avocado is included on the Club Sub.
        /// A convenience wrapper around the ingredient dictionary.
        /// </summary>
        public bool Avocado
        {
            get => Ingredients[IngredientType.Avocado].Included;
            set => Ingredients[IngredientType.Avocado].Included = value;
        }

        /// <summary>
        /// Gets the medium-size base price for the Club Sub before size scaling.
        /// Additional charges are applied for certain ingredient combinations.
        /// <para>
        /// <b>Price rules:</b>
        /// <list type="bullet">
        ///   <item><description>Base (medium): $8.49</description></item>
        ///   <item><description>+ $0.50 when both cheddar and Swiss are included</description></item>
        ///   <item><description>+ $0.50 when avocado is included</description></item>
        ///   <item><description>Size scaling applied by <see cref="Entree.Price"/></description></item>
        /// </list>
        /// </para>
        /// </summary>
        protected override decimal MediumBasePrice
        {
            get
            {
                decimal m = 8.49m;

                bool cheddar = Ingredients[IngredientType.CheddarCheese].Included;
                bool swiss = Ingredients[IngredientType.SwissCheese].Included;

                if (cheddar && swiss)
                    m += 0.50m;

                if (Ingredients[IngredientType.Avocado].Included)
                    m += 0.50m;

                return m;
            }
        }

        /// <summary>
        /// Helper method used during initialization to populate the ingredient list.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def">Whether this ingredient is a default option.</param>
        /// <param name="on">Whether this ingredient is initially included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
