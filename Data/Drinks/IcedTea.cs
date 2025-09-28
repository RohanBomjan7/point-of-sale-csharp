using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents an iced tea drink option.
    /// Supports customization of sweetness and ice,
    /// and calculates price and calories based on size and options.
    /// </summary>
    public sealed class IcedTea : Drink
    {
        /// <summary>
        /// Gets or sets whether ice is included in the drink.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Gets or sets whether the tea is sweetened.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Sweet { get; set; } = true;

        /// <summary>
        /// Gets the name of the drink.
        /// </summary>
        public override string Name => "Iced Tea";

        /// <summary>
        /// Gets a description of the drink.
        /// </summary>
        public override string Description => "Freshly brewed iced tea with choice of sweetness";

        /// <summary>
        /// Gets the price of the iced tea based on its <see cref="Drink.Size"/>.
        /// </summary>
        /// <value>
        /// Small = $2.25, Medium = $2.50, Large = $3.00.
        /// Defaults to $2.50 if size is invalid.
        /// </value>
        public override decimal Price =>
            Size switch
            {
                SizeType.Small => 2.25m,   // 25¢ less than medium
                SizeType.Medium => 2.50m,
                SizeType.Large => 3.00m,   // 50¢ more than medium
                _ => 2.50m
            };

        /// <summary>
        /// Gets the calorie count of the iced tea based on its size and sweetness.
        /// </summary>
        /// <value>
        /// Sweetened medium = 180 calories, unsweetened medium = 5 calories.
        /// Small and large sizes scale calories proportionally.
        /// </value>
        public override uint Calories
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
        /// Gets the preparation information for the iced tea,
        /// including size, sweetness, and ice preference.
        /// </summary>
        /// <returns>
        /// A sequence of preparation instructions such as size, 
        /// "Unsweetened", or "Hold Ice".
        /// </returns>
        public override IEnumerable<string> PreparationInformation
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
