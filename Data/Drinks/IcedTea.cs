using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents freshly brewed iced tea with customizable options
    /// for size, sweetness, and ice.
    /// </summary>
    public class IcedTea
    {
        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Iced Tea";

        /// <summary>
        /// A description of this menu item.
        /// </summary>
        public string Description => "Freshly brewed iced tea with choice of sweetness";

        /// <summary>
        /// Gets or sets a value indicating whether the tea includes ice.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the tea is sweetened.
        /// Defaults to <c>true</c> (sweetened). If <c>false</c>, the tea is unsweetened.
        /// </summary>
        public bool Sweet { get; set; } = true;

        /// <summary>
        /// Gets or sets the size of the iced tea.
        /// Defaults to <see cref="SizeType.Medium"/>.
        /// </summary>
        public SizeType Size { get; set; } = SizeType.Medium;

        /// <summary>
        /// Gets the price of the iced tea.
        /// <list type="bullet">
        /// <item><description>Small: $2.25</description></item>
        /// <item><description>Medium: $2.50</description></item>
        /// <item><description>Large: $3.00</description></item>
        /// </list>
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal medium = 2.50m;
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
        /// Gets the number of calories in the iced tea.
        /// Based on sweetness and scaled by size:
        /// <list type="bullet">
        /// <item><description>Medium baseline: 180 calories (sweet), 5 calories (unsweetened)</description></item>
        /// <item><description>Small: scaled to 16 oz (out of 20)</description></item>
        /// <item><description>Large: scaled to 32 oz (out of 20)</description></item>
        /// </list>
        /// </summary>
        public uint Calories
        {
            get
            {
                int medium = Sweet ? 180 : 5;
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
        /// Gets the preparation information for the iced tea.
        /// Always includes:
        /// <list type="number">
        /// <item><description>The size ("Small", "Medium", or "Large")</description></item>
        /// </list>
        /// Adds:
        /// <list type="bullet">
        /// <item><description>"Unsweetened" if <see cref="Sweet"/> is <c>false</c></description></item>
        /// <item><description>"Hold Ice" if <see cref="Ice"/> is <c>false</c></description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string> { Size.ToString() };
                if (!Sweet) info.Add("Unsweetened");
                if (!Ice) info.Add("Hold Ice");
                return info;
            }
        }
    }
}
