using System;
using System.Collections.Generic;
using System.Linq;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a customizable garden side salad with assorted veggies, cheese, and dressing.
    /// Inherits common functionality from <see cref="Side"/>.
    /// </summary>
    public sealed class SideSalad : Side
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SideSalad"/> class
        /// with its default and optional ingredients.
        /// </summary>
        public SideSalad()
        {
            // Default-included ingredients
            Add(IngredientType.FetaCheese, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.RedOnion, def: true, on: true);
            Add(IngredientType.RanchDressing, def: true, on: true);

            // Optional ingredient (not included by default)
            Add(IngredientType.Avocado, def: false, on: false);
        }

        /// <summary>
        /// Backing collection for the salad's ingredients.
        /// Each <see cref="IngredientItem"/> tracks whether it is default and whether it is currently included.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>Gets the display name of this side item.</summary>
        public override string Name => "Side Salad";

        /// <summary>Gets a short description of this side item.</summary>
        public override string Description => "Garden salad with lots of veggies";

        /// <summary>
        /// Gets the price of the salad.
        /// Base price = $4.99; +$1.00 if avocado is included.
        /// </summary>
        public override decimal Price =>
            4.99m + (Ingredients[IngredientType.Avocado].Included ? 1.00m : 0m);

        /// <summary>
        /// Gets the total calories of the salad:
        /// 20 (greens) +
        /// ranch calories if included +
        /// avocado calories if included +
        /// twice the usual calories for any other included ingredient.
        /// </summary>
        public override uint Calories
        {
            get
            {
                int total = 20; // base greens

                if (Ingredients[IngredientType.RanchDressing].Included)
                    total += (int)Ingredients[IngredientType.RanchDressing].Calories;

                if (Ingredients[IngredientType.Avocado].Included)
                    total += (int)Ingredients[IngredientType.Avocado].Calories;

                foreach (var ing in Ingredients.Values.Where(i =>
                             i.Included &&
                             i.Ingredient != IngredientType.RanchDressing &&
                             i.Ingredient != IngredientType.Avocado))
                {
                    total += (int)ing.Calories * 2; // double portion on salad
                }

                return (uint)total;
            }
        }

        /// <summary>
        /// Gets the preparation instructions.
        /// Emits all "Hold ..." lines (for excluded default ingredients) first,
        /// in a deterministic order: Tomato, Red Onion, Feta Cheese, Cucumber, Ranch Dressing.
        /// Then emits all "Add ..." lines (for included non-default ingredients),
        /// in a deterministic order (Avocado).
        /// This ordering satisfies the Milestone 4 specific required tests.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                // 1) Holds for removed default-true ingredients (fixed order)
                if (!Tomato) info.Add("Hold Tomato");
                if (!RedOnion) info.Add("Hold Red Onion");
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!RanchDressing) info.Add("Hold Ranch Dressing");

                // 2) Adds for non-default ingredients (fixed order)
                if (Avocado) info.Add("Add Avocado");

                return info;
            }
        }

        /// <summary>
        /// Gets or sets whether tomato is included. Defaults to <c>true</c>.
        /// </summary>
        public bool Tomato
        {
            get => Ingredients[IngredientType.Tomato].Included;
            set => Ingredients[IngredientType.Tomato].Included = value;
        }

        /// <summary>
        /// Gets or sets whether red onion is included. Defaults to <c>true</c>.
        /// </summary>
        public bool RedOnion
        {
            get => Ingredients[IngredientType.RedOnion].Included;
            set => Ingredients[IngredientType.RedOnion].Included = value;
        }

        /// <summary>
        /// Gets or sets whether avocado is included (non-default). Defaults to <c>false</c>.
        /// </summary>
        public bool Avocado
        {
            get => Ingredients[IngredientType.Avocado].Included;
            set => Ingredients[IngredientType.Avocado].Included = value;
        }

        /// <summary>
        /// Gets or sets whether cucumber is included. Defaults to <c>true</c>.
        /// </summary>
        public bool Cucumber
        {
            get => Ingredients[IngredientType.Cucumber].Included;
            set => Ingredients[IngredientType.Cucumber].Included = value;
        }

        /// <summary>
        /// Gets or sets whether feta cheese is included. Defaults to <c>true</c>.
        /// </summary>
        public bool FetaCheese
        {
            get => Ingredients[IngredientType.FetaCheese].Included;
            set => Ingredients[IngredientType.FetaCheese].Included = value;
        }

        /// <summary>
        /// Gets or sets whether ranch dressing is included. Defaults to <c>true</c>.
        /// </summary>
        public bool RanchDressing
        {
            get => Ingredients[IngredientType.RanchDressing].Included;
            set => Ingredients[IngredientType.RanchDressing].Included = value;
        }

        /// <summary>
        ///  Helper to register an ingredient with its default and included state
        /// </summary>
        /// <param name="t">a</param>
        /// <param name="def">s</param>
        /// <param name="on">a</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
