using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents a standard soda from the fountain.
    /// Includes customizable options for size, flavor, and ice.
    /// </summary>
    public class FountainDrink
    {
        /// <summary>
        /// Enumerates the available soda flavor options.
        /// </summary>
        public enum SodaType
        {
            /// <summary>Coke flavor.</summary>
            Coke,
            /// <summary>Coke Zero flavor.</summary>
            CokeZero,
            /// <summary>Orange Fanta flavor.</summary>
            OrangeFanta,
            /// <summary>Mountain Dew flavor.</summary>
            MountainDew,
            /// <summary>Dr. Pepper flavor.</summary>
            DrPepper
        }

        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Fountain Drink";

        /// <summary>
        /// A description of this menu item.
        /// </summary>
        public string Description => "Standard soda from the fountain";

        /// <summary>
        /// Gets or sets the soda flavor.
        /// Defaults to <see cref="SodaType.Coke"/>.
        /// </summary>
        public SodaType Flavor { get; set; } = SodaType.Coke;

        /// <summary>
        /// Gets or sets the size of the fountain drink.
        /// Defaults to <see cref="SizeType.Medium"/>.
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// Gets or sets a value indicating whether the drink includes ice.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Gets the price of the fountain drink.
        /// Small = $1.75, Medium = $2.00, Large = $2.50.
        /// </summary>
        public decimal Price => Size switch
        {
            SizeType.Small => 1.75m,
            SizeType.Medium => 2.00m,
            SizeType.Large => 2.50m,
            _ => 2.00m
        };

        /// <summary>
        /// Gets the calorie count for the fountain drink.
        /// <list type="bullet">
        /// <item><description>Small = 16 oz</description></item>
        /// <item><description>Medium = 20 oz</description></item>
        /// <item><description>Large = 32 oz</description></item>
        /// </list>
        /// Calories per ounce by flavor:
        /// <list type="bullet">
        /// <item><description>Coke: 12</description></item>
        /// <item><description>Coke Zero: 0</description></item>
        /// <item><description>Dr. Pepper: 13</description></item>
        /// <item><description>Orange Fanta: 13</description></item>
        /// <item><description>Mountain Dew: 14</description></item>
        /// </list>
        /// </summary>
        public uint Calories
        {
            get
            {
                int ounces = Size switch
                {
                    SizeType.Small => 16,
                    SizeType.Medium => 20,
                    SizeType.Large => 32,
                    _ => 20
                };

                int perOz = Flavor switch
                {
                    SodaType.Coke => 12,
                    SodaType.CokeZero => 0,
                    SodaType.DrPepper => 13,
                    SodaType.OrangeFanta => 13,
                    SodaType.MountainDew => 14,
                    _ => 12
                };

                return (uint)(ounces * perOz);
            }
        }

        /// <summary>
        /// Gets the preparation information for this drink.
        /// Always includes:
        /// <list type="number">
        /// <item><description>The size ("Small", "Medium", or "Large").</description></item>
        /// <item><description>The soda flavor.</description></item>
        /// </list>
        /// If <see cref="Ice"/> is <c>false</c>, also includes "Hold Ice".
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>
                {
                    Size.ToString(),
                    FlavorDisplay(Flavor)
                };
                if (!Ice) info.Add("Hold Ice");
                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="SodaType"/> value into its display string.
        /// </summary>
        /// <param name="t">The soda flavor enumeration value.</param>
        /// <returns>A display string matching the soda flavor.</returns>
        private static string FlavorDisplay(SodaType t) => t switch
        {
            SodaType.Coke => "Coke",
            SodaType.CokeZero => "Coke Zero",
            SodaType.OrangeFanta => "Orange Fanta",
            SodaType.MountainDew => "Mountain Dew",
            SodaType.DrPepper => "Dr. Pepper",
            _ => t.ToString()
        };
    }
}
