using System;
using System.Collections.Generic;
using System.Linq;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a Mediterranean-style vegetarian wrap entrée.
    /// Default bread is <see cref="BreadType.Wrap"/>.
    /// </summary>
    public sealed class MediterraneanWrap : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MediterraneanWrap"/> class
        /// with default-included ingredients appropriate to a Mediterranean wrap.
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

            // Optional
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

        // Convenience properties that proxy the Ingredients map (so tests like wrap.Hummus = false work)

        /// <summary>Gets or sets whether hummus is included.</summary>
        public bool Hummus { get => Ingredients[IngredientType.Hummus].Included; set => Ingredients[IngredientType.Hummus].Included = value; }

        /// <summary>Gets or sets whether feta cheese is included.</summary>
        public bool FetaCheese { get => Ingredients[IngredientType.FetaCheese].Included; set => Ingredients[IngredientType.FetaCheese].Included = value; }

        /// <summary>Gets or sets whether Kalamata olives are included.</summary>
        public bool KalamataOlives { get => Ingredients[IngredientType.KalamataOlives].Included; set => Ingredients[IngredientType.KalamataOlives].Included = value; }

        /// <summary>Gets or sets whether cucumber is included.</summary>
        public bool Cucumber { get => Ingredients[IngredientType.Cucumber].Included; set => Ingredients[IngredientType.Cucumber].Included = value; }

        /// <summary>Gets or sets whether tomato is included.</summary>
        public bool Tomato { get => Ingredients[IngredientType.Tomato].Included; set => Ingredients[IngredientType.Tomato].Included = value; }

        /// <summary>Gets or sets whether Italian dressing is included.</summary>
        public bool ItalianDressing { get => Ingredients[IngredientType.ItalianDressing].Included; set => Ingredients[IngredientType.ItalianDressing].Included = value; }

        /// <summary>Gets or sets whether roasted red peppers are included.</summary>
        public bool RoastedRedPeppers { get => Ingredients[IngredientType.RoastedRedPeppers].Included; set => Ingredients[IngredientType.RoastedRedPeppers].Included = value; }

        /// <summary>Gets or sets whether avocado is included (optional add).</summary>
        public bool Avocado { get => Ingredients[IngredientType.Avocado].Included; set => Ingredients[IngredientType.Avocado].Included = value; }

        /// <summary>
        /// Gets the medium base price for this entrée.
        /// </summary>
        /// <value>
        /// $7.99 plus $1.00 if avocado is included. Size scaling is applied by <see cref="Entree.Price"/>.
        /// </value>
        protected override decimal MediumBasePrice =>
            7.99m + (Ingredients[IngredientType.Avocado].Included ? 1.00m : 0m);

        /// <summary>
        /// Gets the total calories based on bread, included ingredients, and size scaling.
        /// </summary>
        /// <value>
        /// Bread calories depend on <see cref="Entree.Bread"/>; ingredient calories sum over included items.
        /// Size scaling: Small ×0.5, Medium ×1.0, Large ×1.5.
        /// </value>
        public override uint Calories
        {
            get
            {
                int baseBread = Bread switch
                {
                    BreadType.Wrap => 220,
                    BreadType.Wheat => 250,
                    BreadType.Sourdough => 250,
                    BreadType.Hoagie => 290,
                    _ => 220
                };

                int total = baseBread;

                // Sum only included ingredients, using IngredientItem.Calories
                foreach (var ing in Ingredients.Values.Where(i => i.Included))
                    total += (int)ing.Calories;

                double scale = Size switch
                {
                    SizeType.Small => 0.5,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 1.5,
                    _ => 1.0
                };

                return (uint)(total * scale);
            }
        }

        /// <summary>
        /// Gets preparation information in the following order:
        /// 1) If bread is not <see cref="BreadType.Wrap"/>, include size then <c>"Use &lt;Bread&gt;"</c>;
        /// 2) Holds for removed default ingredients (in fixed order);
        /// 3) Adds for optional ingredients (in fixed order).
        /// </summary>
        /// <returns>
        /// A sequence of preparation steps reflecting bread/size overrides and ingredient holds/adds.
        /// </returns>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (Bread != BreadType.Wrap) info.Add(Size.ToString());
                if (Bread != BreadType.Wrap) info.Add("Use " + BreadDisplay(Bread));

                // Holds first (fixed order to satisfy SpecificRequiredTests)
                if (!Hummus) info.Add("Hold Hummus");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!KalamataOlives) info.Add("Hold Kalamata Olives");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!Tomato) info.Add("Hold Tomato");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");

                // Adds next (fixed order)
                if (Avocado) info.Add("Add Avocado");

                return info;
            }
        }

        /// <summary>
        /// Registers an ingredient for this wrap with default and current inclusion values.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def"><c>true</c> if the ingredient is part of the default recipe.</param>
        /// <param name="on"><c>true</c> if the ingredient is currently included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
