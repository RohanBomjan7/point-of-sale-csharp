using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents freshly squeezed lemonade available in classic or strawberry flavors,
    /// with configurable size and ice.
    /// </summary>
    public class Lemonade
    {
        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Lemonade";

        /// <summary>
        /// A description of this menu item.
        /// </summary>
        public string Description => "Freshly squeezed lemonade in classic or strawberry flavors";

        /// <summary>
        /// Gets or sets a value indicating whether the drink includes ice.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the lemonade is strawberry flavored.
        /// Defaults to <c>false</c> (classic flavor).
        /// </summary>
        public bool Strawberry { get; set; } = false;

        /// <summary>
        /// Gets or sets the size of the lemonade.
        /// Defaults to <see cref="SizeType.Medium"/>.
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// Gets the price of the lemonade.
        /// The medium price is the Milestone 1 baseline (classic: $3.00, strawberry: $3.50).
        /// Size adjustments apply relative to the medium price.
        /// <list type="bullet">
        /// <item><description>Small: -$0.25</description></item>
        /// <item><description>Medium: baseline (classic $3.00 / strawberry $3.50)</description></item>
        /// <item><description>Large: +$0.50</description></item>
        /// </list>
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal medium = Strawberry ? 3.50m : 3.00m;
                return Size switch
                {
                    SizeType.Small => medium - 0.25m,
                    SizeType.Medium => medium,
                    SizeType.Large => medium + 0.50m,
                    _ => medium
                };
            }
        }

        /// <summary>
        /// Gets the calorie count of the lemonade based on flavor and size.
        /// Medium baseline calories (20 oz): classic = 160, strawberry = 200.
        /// Sizes scale linearly by ounces (Small=16 oz, Medium=20 oz, Large=32 oz).
        /// </summary>
        public uint Calories
        {
            get
            {
                int medium = Strawberry ? 200 : 160;
                double factor = Size switch
                {
                    SizeType.Small => 16.0 / 20.0,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 32.0 / 20.0,
                    _ => 1.0
                };
                return (uint)Math.Round(medium * factor);
            }
        }

        /// <summary>
        /// Gets the preparation information for the lemonade.
        /// Always includes the size as the first item.
        /// Adds "Add Strawberry" if <see cref="Strawberry"/> is <c>true</c>,
        /// and "Hold Ice" if <see cref="Ice"/> is <c>false</c>.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string> { Size.ToString() };
                if (Strawberry) info.Add("Add Strawberry");
                if (!Ice) info.Add("Hold Ice");
                return info;
            }
        }
    }
}


