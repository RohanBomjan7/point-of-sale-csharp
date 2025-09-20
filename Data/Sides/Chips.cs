using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a bag of chips offered as a side item.
    /// Customers can choose from several chip flavors.
    /// Inherits from <see cref="Side"/>.
    /// </summary>
    public sealed class Chips : Side
    {
        /// <summary>
        /// Enumerates the available chip flavors.
        /// </summary>
        public enum ChipType
        {
            /// <summary>Lay's Classic.</summary>
            Lays,
            /// <summary>Doritos.</summary>
            Doritos,
            /// <summary>Cheetos.</summary>
            Cheetos,
            /// <summary>Sun Chips.</summary>
            SunChips,
            /// <summary>Pretzels.</summary>
            Pretzels
        }

        /// <summary>
        /// Gets or sets the chip flavor.
        /// Defaults to <see cref="ChipType.Lays"/>.
        /// </summary>
        public ChipType Flavor { get; set; } = ChipType.Lays;

        /// <summary>The display name of this side item.</summary>
        public override string Name => "Chips";

        /// <summary>A short description of this side item.</summary>
        public override string Description => "Your favorite bags of crunchy deliciousness";

        /// <summary>
        /// Gets the fixed price of chips.
        /// Always $1.95 regardless of flavor.
        /// </summary>
        public override decimal Price => 1.95m;

        /// <summary>
        /// Gets the calorie count for the chips based on the flavor selected.
        /// <list type="bullet">
        ///   <item><description>Lay's: 240</description></item>
        ///   <item><description>Doritos: 250</description></item>
        ///   <item><description>Cheetos: 260</description></item>
        ///   <item><description>Sun Chips: 210</description></item>
        ///   <item><description>Pretzels: 180</description></item>
        /// </list>
        /// </summary>
        public override uint Calories => Flavor switch
        {
            ChipType.Lays => 240u,
            ChipType.Doritos => 250u,
            ChipType.Cheetos => 260u,
            ChipType.SunChips => 210u,
            ChipType.Pretzels => 180u,
            _ => 0u
        };

        /// <summary>
        /// Gets the preparation information for the chips.
        /// Returns the flavor name as a string.
        /// Special case: "Sun Chips" (with space) instead of "SunChips".
        /// </summary>
        public override IEnumerable<string> PreparationInformation =>
            new[] { Flavor == ChipType.SunChips ? "Sun Chips" : Flavor.ToString() };
    }
}

