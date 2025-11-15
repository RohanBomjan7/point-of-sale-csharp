using System;
using System.Collections.Generic;
using System.Linq;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// A customizable garden side salad with veggies, cheese, and dressing.
    /// Notifies the UI when ingredients change so Price/Calories/PreparationInformation update live.
    /// </summary>
    public sealed class SideSalad : Side
    {
        /// <summary>
        /// All ingredients for this salad (keyed by type).
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>
        /// A bindable sequence of ingredients for the UI to list (e.g., CheckBoxes).
        /// </summary>
        public IEnumerable<IngredientItem> PossibleIngredients =>
            Ingredients.Values.OrderBy(i => i.Name);

        /// <summary>The display name.</summary>
        public override string Name => "Side Salad";

        /// <summary>Short description.</summary>
        public override string Description => "Garden salad with lots of veggies";

        /// <summary>
        /// Base price is $4.99, plus $1.00 when avocado is included.
        /// </summary>
        public override decimal Price
        {
            get
            {
                decimal basePrice = 4.99m;

                // Avocado is a paid add-on
                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) && avo.Included)
                    basePrice += 1.00m;

                return basePrice;
            }
        }

        /// <summary>
        /// Total calories:
        /// greens = 20, + dressing if included, + avocado if included,
        /// + double portion for other included ingredients.
        /// </summary>
        public override uint Calories
        {
            get
            {
                int total = 20; // greens baseline

                if (Ingredients.TryGetValue(IngredientType.RanchDressing, out var ranch) && ranch.Included)
                    total += (int)ranch.Calories;

                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) && avo.Included)
                    total += (int)avo.Calories;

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
        /// Preparation instructions:
        /// • “Hold …” for default ingredients that are removed
        /// • “Add …” for optional ingredients that are included
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                // default-order for readability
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

                // optional add: Avocado
                if (Ingredients.TryGetValue(IngredientType.Avocado, out var avo) && !avo.Default && avo.Included)
                    info.Add("Add " + avo.Name);

                return info;
            }
        }

        /// <summary>
        /// Build the salad with defaults and hook change events so the UI updates.
        /// </summary>
        public SideSalad()
        {
            // Default-included
            Add(IngredientType.FetaCheese, def: true, on: true);
            Add(IngredientType.Tomato, def: true, on: true);
            Add(IngredientType.Cucumber, def: true, on: true);
            Add(IngredientType.RedOnion, def: true, on: true);
            Add(IngredientType.RanchDressing, def: true, on: true);

            // Optional
            Add(IngredientType.Avocado, def: false, on: false);
        }

        // --- Convenience toggles for tests/bindings ---

        public bool Tomato
        {
            get => Ingredients[IngredientType.Tomato].Included;
            set => Ingredients[IngredientType.Tomato].Included = value;
        }

        public bool RedOnion
        {
            get => Ingredients[IngredientType.RedOnion].Included;
            set => Ingredients[IngredientType.RedOnion].Included = value;
        }

        public bool Avocado
        {
            get => Ingredients[IngredientType.Avocado].Included;
            set => Ingredients[IngredientType.Avocado].Included = value;
        }

        public bool FetaCheese
        {
            get => Ingredients[IngredientType.FetaCheese].Included;
            set => Ingredients[IngredientType.FetaCheese].Included = value;
        }

        // ---------- helpers ----------

        /// <summary>
        /// Register an ingredient and hook its PropertyChanged so we can forward updates.
        /// </summary>
        private void Add(IngredientType t, bool def, bool on)
        {
            var item = new IngredientItem(t) { Default = def, Included = on };
            // bubble up when a checkbox (Included) changes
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
