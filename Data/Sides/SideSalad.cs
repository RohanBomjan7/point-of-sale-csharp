using System;
using System.Collections.Generic;
using System.Linq;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a customizable garden salad side item.
    /// Includes a variety of default and optional ingredients and updates
    /// dependent properties when ingredient selections change.
    /// </summary>
    public sealed class SideSalad : Side
    {
        /// <summary>
        /// Gets the full set of ingredients available in the salad,
        /// keyed by <see cref="IngredientType"/>.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>
        /// Gets the list of ingredient items ordered alphabetically by display name.
        /// Useful for UI displays such as checkbox lists.
        /// </summary>
        public IEnumerable<IngredientItem> PossibleIngredients =>
            Ingredients.Values.OrderBy(i => i.Name);

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Name => "Side Salad";

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Description => "Garden salad with lots of veggies";

        /// <summary>
        /// Calculates the price of the salad.
        /// Base price is $4.99 plus $1.00 if avocado is included.
        /// </summary>
        public override decimal Price
        {
            get
            {
                decimal basePrice = 4.99m;

                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) && avo.Included)
                    basePrice += 1.00m;

                return basePrice;
            }
        }

        /// <summary>
        /// Calculates the total calories of the salad.
        /// Includes:
        /// <list type="bullet">
        /// <item><description>20 calories for greens</description></item>
        /// <item><description>Dressing calories (if included)</description></item>
        /// <item><description>Avocado calories (if included)</description></item>
        /// <item><description>Double portion of calories for all other included ingredients</description></item>
        /// </list>
        /// </summary>
        public override uint Calories
        {
            get
            {
                int total = 20;

                if (Ingredients.TryGetValue(IngredientType.RanchDressing, out var ranch) && ranch.Included)
                    total += (int)ranch.Calories;

                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) && avo.Included)
                    total += (int)avo.Calories;

                foreach (var ing in Ingredients.Values.Where(i =>
                    i.Included &&
                    i.Ingredient != IngredientType.RanchDressing &&
                    i.Ingredient != IngredientType.Avocado))
                {
                    total += (int)ing.Calories * 2;
                }

                return (uint)total;
            }
        }

        /// <summary>
        /// Gets preparation instructions describing which default ingredients were removed
        /// and which optional ingredients were added.
        /// </summary>
        /// <remarks>
        /// Default ingredients:
        /// Tomato, Red Onion, Cucumber, Feta Cheese, Ranch Dressing.
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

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
                    if (Ingredients.TryGetValue(t, out var ing) && ing.Default && !ing.Included)
                        info.Add("Hold " + ing.Name);
                }

                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) &&
                    !avo.Default && avo.Included)
                {
                    info.Add("Add " + avo.Name);
                }

                return info;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SideSalad"/> class.
        /// Sets up all default and optional ingredients and subscribes
        /// to change notifications for live UI updates.
        /// </summary>
        public SideSalad()
        {
            Add(IngredientType.FetaCheese, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.RedOnion, def: true, on: true);
            Add(IngredientType.RanchDressing, def: true, on: true);

            Add(IngredientType.Avocado, def: false, on: false);
        }

        /// <summary>
        /// Gets or sets whether tomato is included.
        /// </summary>
        public bool Tomato
        {
            get => Ingredients[IngredientType.Tomato].Included;
            set => Ingredients[IngredientType.Tomato].Included = value;
        }

        /// <summary>
        /// Gets or sets whether red onion is included.
        /// </summary>
        public bool RedOnion
        {
            get => Ingredients[IngredientType.RedOnion].Included;
            set => Ingredients[IngredientType.RedOnion].Included = value;
        }

        /// <summary>
        /// Gets or sets whether avocado is included.
        /// </summary>
        public bool Avocado
        {
            get => Ingredients[IngredientType.Avocado].Included;
            set => Ingredients[IngredientType.Avocado].Included = value;
        }

        /// <summary>
        /// Gets or sets whether feta cheese is included.
        /// </summary>
        public bool FetaCheese
        {
            get => Ingredients[IngredientType.FetaCheese].Included;
            set => Ingredients[IngredientType.FetaCheese].Included = value;
        }

        /// <summary>
        /// Registers an ingredient and subscribes to its <see cref="INotifyPropertyChanged"/>
        /// events so price, calories, and preparation instructions update automatically.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="def">Whether the ingredient is included by default.</param>
        /// <param name="on">Whether the ingredient starts included.</param>
        private void Add(IngredientType t, bool def, bool on)
        {
            var item = new IngredientItem(t)
            {
                Default = def,
                Included = on
            };

            item.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(IngredientItem.Included))
                {
                    OnPropertyChanged(nameof(Price));
                    OnPropertyChanged(nameof(Calories));
                    OnPropertyChanged(nameof(PreparationInformation));
                }
            };

            Ingredients[t] = item;
        }
    }
}
