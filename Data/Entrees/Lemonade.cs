using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a freshly squeezed lemonade menu item,
    /// available in classic or strawberry flavor.
    /// </summary>
    public class Lemonade
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Lemonade";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "Freshly squeezed lemonade in classic or strawberry flavors";

        /// <summary>
        /// Whether the lemonade includes ice.
        /// Defaults to true.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Whether the lemonade is strawberry flavored.
        /// Defaults to false (classic lemonade).
        /// </summary>
        public bool Strawberry { get; set; } = false;

        /// <summary>
        /// The price of the lemonade.
        /// $3.00 for regular, $3.50 for strawberry.
        /// </summary>
        public decimal Price => Strawberry ? 3.50m : 3.00m;

        /// <summary>
        /// The calories in the lemonade.
        /// 160 for regular, 200 for strawberry.
        /// </summary>
        public uint Calories => (uint)(Strawberry ? 200 : 160);

        /// <summary>
        /// Preparation information for the lemonade.
        /// Includes "Hold Ice" if ice is excluded,
        /// and "Add Strawberry" if strawberry flavor is selected.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!Ice) info.Add("Hold Ice");
                if (Strawberry) info.Add("Add Strawberry");
                return info;
            }
        }
    }
}

