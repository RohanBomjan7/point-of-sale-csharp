using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents a freshly squeezed lemonade menu item,
    /// available in classic or strawberry flavor.
    /// Inherits common drink behavior from <see cref="Drink"/>.
    /// </summary>
    public sealed class Lemonade : Drink
    {
        /// <summary>
        /// Creates a new Lemonade with size Medium and ice included by default.
        /// </summary>
        public Lemonade()
        {
            Size = SizeType.Medium;
            Ice = true;
            Strawberry = false; // classic by default
        }

        /// <summary>The display name.</summary>
        public override string Name => "Lemonade";

        /// <summary>A short description.</summary>
        public override string Description => "Freshly squeezed lemonade in classic or strawberry flavors";

        /// <summary>
        /// Whether the lemonade is strawberry flavored.
        /// Defaults to <c>false</c> (classic).
        /// </summary>
        public bool Strawberry { get; set; }

        /// <summary>
        /// Whether the drink includes ice.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Ice { get; set; }

        /// <summary>
        /// Price with size scaling.
        /// Medium base price: $3.00 (classic), $3.50 (strawberry).
        /// Small = −$0.25, Medium = base, Large = +$0.50.
        /// </summary>
        public override decimal Price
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
        /// Calories scaled by ounces (Small=16, Medium=20, Large=32).
        /// Medium baseline: 160 (classic), 200 (strawberry).
        /// </summary>
        public override uint Calories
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
        /// Preparation info includes size, "Add Strawberry" if flavored,
        /// and "Hold Ice" if excluded.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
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


