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
    /// Represents a fully customizable sandwich entree that allows the user
    /// to select any combination of ingredients, bread, and size.
    /// </summary>
    /// <remarks>
    /// <para><b>Defaults:</b></para>
    /// <list type="bullet">
    ///   <item><description>Bread = <see cref="BreadType.Wheat"/></description></item>
    ///   <item><description>Size = <see cref="SizeType.Medium"/></description></item>
    ///   <item><description>All ingredients start excluded by default</description></item>
    /// </list>
    /// </remarks>
    public sealed class CustomSandwich : Entree
    {
        /// <summary>
        /// Tracks the order in which ingredients were added by the user.
        /// Used to ensure that <see cref="PreparationInformation"/> outputs
        /// the "Add ..." instructions in the same order ingredients were selected.
        /// </summary>
        private readonly List<IngredientType> _addOrder = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSandwich"/> class.
        /// Sets the default bread to wheat and initializes all <see cref="IngredientType"/> values
        /// as excluded (<c>Included = false</c>) and non-default (<c>Default = false</c>).
        /// </summary>
        public CustomSandwich() : base(BreadType.Wheat)
        {
            foreach (IngredientType t in Enum.GetValues(typeof(IngredientType)))
            {
                // pick your defaults; below is an example
                bool def = t is IngredientType.Lettuce or IngredientType.Tomato or IngredientType.RedOnion;
                AddIngredient(t, def, def);
            }
        }


        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Custom Sandwich";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description => "Create your own sandwich with custom bread and toppings";

        /// <summary>
        /// Gets the medium baseline price for a custom sandwich.
        /// </summary>
        /// <remarks>
        /// The base price is $5.99 plus the sum of <see cref="IngredientItem.UnitCost"/> 
        /// for all included ingredients. The total is then scaled based on size by
        /// the inherited <see cref="Entree.Price"/> property.
        /// </remarks>
        protected override decimal MediumBasePrice =>
            5.99m + Ingredients.Values.Where(i => i.Included).Sum(i => i.UnitCost);

        /// <summary>
        /// Ensures that the specified ingredient exists in the <see cref="Ingredients"/> dictionary.
        /// If it does not, it is added with default settings.
        /// </summary>
        /// <param name="type">The <see cref="IngredientType"/> to verify or add.</param>
        private void EnsureIngredientExists(IngredientType type)
        {
            if (!Ingredients.ContainsKey(type))
            {
                Ingredients[type] = new IngredientItem(type)
                {
                    Default = false,
                    Included = false
                };
            }
        }

        /// <summary>
        /// Adds or removes an ingredient from the sandwich.
        /// When an ingredient is added, it is tracked in <see cref="_addOrder"/>
        /// so that the preparation information lists additions in the order they were made.
        /// </summary>
        /// <param name="type">The <see cref="IngredientType"/> to modify.</param>
        /// <param name="include">
        /// <c>true</c> to include the ingredient in the sandwich;
        /// <c>false</c> to remove it.
        /// </param>
        public void AddIngredient(IngredientType type, bool include = true)
        {
            EnsureIngredientExists(type);

            bool wasIncluded = Ingredients[type].Included;
            Ingredients[type].Included = include;

            if (include && !wasIncluded)
            {
                // Move to end if already present, else add
                _addOrder.Remove(type);
                _addOrder.Add(type);
            }
            else if (!include && wasIncluded)
            {
                _addOrder.Remove(type);
            }
        }

        /// <summary>
        /// Gets the preparation instructions for this custom sandwich.
        /// </summary>
        /// <remarks>
        /// The preparation instructions follow this order:
        /// <list type="number">
        ///   <item><description>
        ///   Include "Use &lt;Bread&gt;" if the bread type differs from the default.
        ///   </description></item>
        ///   <item><description>
        ///   Include the sandwich size ("Small", "Medium", "Large") if the bread is not a wrap.
        ///   </description></item>
        ///   <item><description>
        ///   Include "Add ..." instructions for each selected ingredient,
        ///   in the order they were added by the user.
        ///   </description></item>
        /// </list>
        /// Since a custom sandwich starts with no default ingredients, there are no "Hold ..." lines.
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                // 1) Bread override first
                if (Bread != DefaultBread)
                    info.Add("Use " + BreadDisplay(Bread));

                // 2) Size second
                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                // 3) Add each included ingredient in the order added by the user
                foreach (var type in _addOrder)
                {
                    if (Ingredients[type].Included)
                        info.Add("Add " + Ingredients[type].Name);
                }

                return info;
            }
        }
    }
}




