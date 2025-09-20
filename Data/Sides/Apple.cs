using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a honeycrisp apple side item.
    /// Can be served whole or sliced, with pricing adjusted accordingly.
    /// </summary>
    public sealed class Apple : Side
    {
        /// <summary>
        /// Gets or sets a value indicating whether the apple is sliced.
        /// Defaults to <c>false</c> (whole apple).
        /// </summary>
        public bool Sliced { get; set; } = false;

        /// <summary>
        /// The display name of this side item.
        /// </summary>
        public override string Name => "Apple";

        /// <summary>
        /// A short description of this side item.
        /// </summary>
        public override string Description => "Honeycrisp apple";

        /// <summary>
        /// The price of the apple.
        /// Whole = $1.25; Sliced = $1.75.
        /// </summary>
        public override decimal Price => Sliced ? 1.75m : 1.25m;

        /// <summary>
        /// The calorie count for this side item.
        /// Always 100 calories regardless of preparation.
        /// </summary>
        public override uint Calories => 100u;

        /// <summary>
        /// Preparation instructions for this side.
        /// Includes "Sliced" if the <see cref="Sliced"/> property is true.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (Sliced) info.Add("Sliced");
                return info;
            }
        }
    }
}
