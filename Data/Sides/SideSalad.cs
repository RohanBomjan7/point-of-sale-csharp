using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        /// tomato
        /// </summary>
        public bool Tomato
        {
            get => Ingredients[IngredientType.Tomato].Included;
            set => Ingredients[IngredientType.Tomato].Included = value;
        }
        /// <summary>
        /// red
        /// </summary>
        public bool RedOnion
        {
            get => Ingredients[IngredientType.RedOnion].Included;
            set => Ingredients[IngredientType.RedOnion].Included = value;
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
        /// Gets the ingredient collection for this side salad.
        /// Each <see cref="IngredientItem"/> tracks whether it is included by default and currently included.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>The display name of this side item.</summary>
        public override string Name => "Side Salad";

        /// <summary>A short description of this side item.</summary>
        public override string Description => "Garden salad with lots of veggies";

        /// <summary>
        /// Gets the price of the salad.
        /// Base price = $4.99; +$1.00 if avocado is included.
        /// </summary>
        public override decimal Price =>
            4.99m + (Ingredients[IngredientType.Avocado].Included ? 1.00m : 0m);

        /// <summary>
        /// Gets the total calories of the salad.
        /// <list type="bullet">
        ///   <item><description>Base greens = 20 calories</description></item>
        ///   <item><description>Ranch dressing adds its calories if included</description></item>
        ///   <item><description>Avocado adds its calories if included</description></item>
        ///   <item><description>All other included ingredients contribute double their normal calories (larger portion size)</description></item>
        /// </list>
        /// </summary>
        public override uint Calories
        {
            get
            {
                int total = 20; // greens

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
        /// Gets the preparation instructions for this side salad.
        /// Includes:
        /// <list type="bullet">
        ///   <item><description>"Hold ..." for default ingredients that are excluded</description></item>
        ///   <item><description>"Add ..." for optional ingredients that are included</description></item>
        /// </list>
        /// Instructions are ordered alphabetically by ingredient name.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                // fixed order for default items
                var defaultOrder = new[]
                {
            IngredientType.Tomato,
            IngredientType.RedOnion,
            IngredientType.Cucumber,
            IngredientType.FetaCheese,
            IngredientType.RanchDressing
        };

                foreach (var t in defaultOrder)
                {
                    var ing = Ingredients[t];
                    if (ing.Default && !ing.Included)
                        info.Add("Hold " + ing.Name);
                }

                // non-default adds (only Avocado for salad)
                var avocado = Ingredients[IngredientType.Avocado];
                if (!avocado.Default && avocado.Included)
                    info.Add("Add " + avocado.Name);

                return info;
            }
        }


        /// <summary>
        /// Helper to register an ingredient with its default and included state.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def">Whether this ingredient is included by default.</param>
        /// <param name="on">Whether this ingredient is currently included.</param>
        private void Add(IngredientType t, bool def, bool on) =>
            Ingredients[t] = new IngredientItem(t) { Default = def, Included = on };
    }
}
