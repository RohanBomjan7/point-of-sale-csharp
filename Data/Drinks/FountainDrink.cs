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
    /// Includes customizable options for <see cref="Size"/>, <see cref="Flavor"/>, and <see cref="Ice"/>.
    /// Inherits common functionality from <see cref="Drink"/>.
    /// </summary>
    public sealed class FountainDrink : Drink
    {
        /// <summary>
        /// Enumerates the available soda flavor options for a fountain drink.
        /// </summary>
        public enum SodaType
        {
            /// <summary>Coca-Cola flavor.</summary>
            Coke,
            /// <summary>Coca-Cola Zero flavor (0 calories).</summary>
            CokeZero,
            /// <summary>Orange Fanta flavor.</summary>
            OrangeFanta,
            /// <summary>Mountain Dew flavor.</summary>
            MountainDew,
            /// <summary>Dr. Pepper flavor.</summary>
            DrPepper
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FountainDrink"/> class.
        /// Default values: <see cref="SizeType.Medium"/> size, <see cref="SodaType.Coke"/> flavor, and <see cref="Ice"/> = <c>true</c>.
        /// </summary>
        public FountainDrink()
        {
            Size = SizeType.Medium;
            Flavor = SodaType.Coke;
            Ice = true;
        }

        /// <summary>
        /// Gets the display name of this menu item.
        /// </summary>
        public override string Name => "Fountain Drink";

        /// <summary>
        /// Gets a short description of this menu item.
        /// </summary>
        public override string Description => "Standard soda from the fountain";

        /// <summary>
        /// Gets or sets the soda flavor.
        /// Defaults to <see cref="SodaType.Coke"/>.
        /// </summary>
        public SodaType Flavor { get; set; }

        /// <summary>
        /// Gets or sets whether the drink includes ice.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; }

        /// <summary>
        /// Gets the price of the fountain drink.
        /// <list type="bullet">
        ///   <item><description>Small = $1.75</description></item>
        ///   <item><description>Medium = $2.00</description></item>
        ///   <item><description>Large = $2.50</description></item>
        /// </list>
        /// </summary>
        public override decimal Price => Size switch
        {
            SizeType.Small => 1.75m,
            SizeType.Medium => 2.00m,
            SizeType.Large => 2.50m,
            _ => 2.00m
        };

        /// <summary>
        /// Gets the calorie count of the fountain drink.
        /// <para>Calories are calculated as: <c>Ounces × CaloriesPerOunce</c>.</para>
        /// <list type="bullet">
        ///   <item><description>Coke = 12 per oz</description></item>
        ///   <item><description>Coke Zero = 0 per oz</description></item>
        ///   <item><description>Dr. Pepper = 13 per oz</description></item>
        ///   <item><description>Orange Fanta = 13 per oz</description></item>
        ///   <item><description>Mountain Dew = 14 per oz</description></item>
        /// </list>
        /// </summary>
        public override uint Calories
        {
            get
            {
                int perOz = Flavor switch
                {
                    SodaType.Coke => 12,
                    SodaType.CokeZero => 0,
                    SodaType.DrPepper => 13,
                    SodaType.OrangeFanta => 13,
                    SodaType.MountainDew => 14,
                    _ => 12
                };
                return (uint)(Ounces * perOz);
            }
        }

        /// <summary>
        /// Gets preparation information for the fountain drink.
        /// Always includes the <see cref="Size"/> and <see cref="Flavor"/>.
        /// Adds "Hold Ice" if <see cref="Ice"/> is <c>false</c>.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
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
        /// <param name="t">The soda flavor value.</param>
        /// <returns>A human-readable display string for the given flavor.</returns>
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
