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
    /// Represents a fully customizable sandwich entree.
    /// <para>
    /// Defaults:
    /// <list type="bullet">
    ///   <item><description>Bread = <see cref="BreadType.Wheat"/></description></item>
    ///   <item><description>Size = <see cref="SizeType.Medium"/> (enforced by <see cref="Entree"/>)</description></item>
    ///   <item><description>All ingredients start excluded by default</description></item>
    /// </list>
    /// </para>
    /// </summary>
    public sealed class CustomSandwich : Entree
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CustomSandwich"/> class.
        /// Sets default bread to wheat and prepares all <see cref="IngredientType"/> values
        /// with <c>Default = false</c> and <c>Included = false</c>.
        /// </summary>
        public CustomSandwich() : base(BreadType.Wheat)
        {
            foreach (IngredientType t in Enum.GetValues(typeof(IngredientType)))
                Ingredients[t] = new IngredientItem(t) { Default = false, Included = false };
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
        /// <para>
        /// Price rules:
        /// <list type="bullet">
        ///   <item><description>Base = $5.99</description></item>
        ///   <item><description>+ UnitCost for each included ingredient</description></item>
        ///   <item><description>Size scaling applied by <see cref="Entree.Price"/></description></item>
        /// </list>
        /// </para>
        /// </summary>
        protected override decimal MediumBasePrice =>
            5.99m + Ingredients.Values.Where(i => i.Included).Sum(i => i.UnitCost);
    }
}


