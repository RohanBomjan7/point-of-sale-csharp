using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a discounted combo meal that bundles an entree, side, and drink
    /// together at 20% off the total price.
    /// </summary>
    public sealed class Combo : IMenuItem
    {
        /// <summary>
        /// Creates a new <see cref="Combo"/> with default items:
        /// <list type="bullet">
        ///   <item><description>A <see cref="Entrees.CustomSandwich"/> (wheat bread, medium size)</description></item>
        ///   <item><description>A <see cref="FountainDrink"/> (medium, Coke, with ice)</description></item>
        ///   <item><description>A <see cref="Chips"/> side (Lay's)</description></item>
        /// </list>
        /// </summary>
        public Combo()
        {
            SandwichChoice = new Entrees.CustomSandwich();
            DrinkChoice = new FountainDrink { Size = Enums.SizeType.Medium };
            SideChoice = new Chips();
        }

        /// <summary>
        /// Gets or sets the entree included in this combo.
        /// Defaults to a <see cref="Entrees.CustomSandwich"/>.
        /// </summary>
        public Entree SandwichChoice { get; set; }

        /// <summary>
        /// Gets or sets the drink included in this combo.
        /// Defaults to a <see cref="FountainDrink"/> (medium Coke with ice).
        /// </summary>
        public Drink DrinkChoice { get; set; }

        /// <summary>
        /// Gets or sets the side included in this combo.
        /// Defaults to <see cref="Chips"/> (Lay's).
        /// </summary>
        public Side SideChoice { get; set; }

        /// <summary>
        /// The display name of this combo item.
        /// Always returns <c>"Combo"</c>.
        /// </summary>
        public string Name => "Combo";

        /// <summary>
        /// A short description of this combo item.
        /// </summary>
        public string Description => "A sandwich plus your choice of side and drink";

        /// <summary>
        /// Gets the discounted price for the combo.
        /// Equal to 80% of the total price of the entree, drink, and side.
        /// Rounded to two decimal places.
        /// </summary>
        public decimal Price
        {
            get
            {
                var sum = SandwichChoice.Price + DrinkChoice.Price + SideChoice.Price;
                return decimal.Round(sum * 0.80m, 2);
            }
        }

        /// <summary>
        /// Gets the total calorie count of the combo,
        /// equal to the sum of the entree, drink, and side calories.
        /// </summary>
        public uint Calories => SandwichChoice.Calories + DrinkChoice.Calories + SideChoice.Calories;

        /// <summary>
        /// Gets preparation instructions for the combo.
        /// Includes:
        /// <list type="bullet">
        ///   <item><description>The sandwich name followed by its preparation details (tab-indented)</description></item>
        ///   <item><description>The side name followed by its preparation details (tab-indented)</description></item>
        ///   <item><description>The drink name followed by its preparation details (tab-indented)</description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string> { $"Sandwich: {SandwichChoice.Name}" };
                foreach (var s in SandwichChoice.PreparationInformation)
                    info.Add("\t" + s);

                info.Add($"Side: {SideChoice.Name}");
                foreach (var s in SideChoice.PreparationInformation)
                    info.Add("\t" + s);

                info.Add($"Drink: {DrinkChoice.Name}");
                foreach (var s in DrinkChoice.PreparationInformation)
                    info.Add("\t" + s);

                return info;
            }
        }

        /// <summary>
        /// Returns the display name of this menu item for the GUI lists
        /// </summary>
        /// <returns>s</returns>
        public override string ToString() => Name;
    }
}


