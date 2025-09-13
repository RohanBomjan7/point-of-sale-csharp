using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a Honeycrisp apple menu item.
    /// </summary>
    public class Apple
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Apple";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "Honeycrisp apple";

        /// <summary>
        /// Whether the apple is sliced.
        /// Defaults to false (unsliced).
        /// </summary>
        public bool Sliced { get; set; } = false;

        /// <summary>
        /// The price of the apple.
        /// $1.25 if unsliced, $1.75 if sliced.
        /// </summary>
        public decimal Price => Sliced ? 1.75m : 1.25m;

        /// <summary>
        /// The calories in the apple.
        /// Always 100 regardless of slicing.
        /// </summary>
        public uint Calories => 100u;

        /// <summary>
        /// Preparation information for the apple.
        /// Includes "Sliced" if the apple is sliced.
        /// </summary>
        public IEnumerable<string> PreparationInformation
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
