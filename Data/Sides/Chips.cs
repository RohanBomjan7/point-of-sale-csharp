using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a bag of chips as a side item.
    /// Flavor can be customized.
    /// </summary>
    public class Chips
    {
        /// <summary>
        /// Enumerates available chip flavors.
        /// </summary>
        public enum ChipType
        {
            /// <summary>Lays chips.</summary>
            Lays,
            /// <summary>Doritos chips.</summary>
            Doritos,
            /// <summary>Cheetos chips.</summary>
            Cheetos,
            /// <summary>Sun Chips.</summary>
            SunChips,
            /// <summary>Pretzels.</summary>
            Pretzels
        }

        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Chips";

        /// <summary>
        /// A description of this menu item.
        /// </summary>
        public string Description => "Your favorite bags of crunchy deliciousness";

        /// <summary>
        /// Gets or sets the flavor of the chips.
        /// Defaults to <see cref="ChipType.Lays"/>.
        /// </summary>
        public ChipType Flavor { get; set; } = ChipType.Lays;

        /// <summary>
        /// Gets the price of the chips.
        /// Always $1.95.
        /// </summary>
        public decimal Price => 1.95m;

        /// <summary>
        /// Gets the number of calories in the chips,
        /// depending on the selected <see cref="Flavor"/>.
        /// </summary>
        public uint Calories => Flavor switch
        {
            ChipType.Lays => 240u,
            ChipType.Doritos => 250u,
            ChipType.Cheetos => 260u,
            ChipType.SunChips => 210u,
            ChipType.Pretzels => 180u,
            _ => 240u
        };

        /// <summary>
        /// Gets the preparation information for the chips.
        /// Contains the name of the selected flavor.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>
                {
                    FlavorDisplay(Flavor)
                };
                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="ChipType"/> into a display string.
        /// </summary>
        /// <param name="t">The chip flavor.</param>
        /// <returns>A user-friendly display string.</returns>
        private static string FlavorDisplay(ChipType t) => t switch
        {
            ChipType.Lays => "Lays",
            ChipType.Doritos => "Doritos",
            ChipType.Cheetos => "Cheetos",
            ChipType.SunChips => "Sun Chips",
            ChipType.Pretzels => "Pretzels",
            _ => t.ToString()
        };
    }
}
