using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a freshly brewed iced tea menu item with optional sweetness and ice.
    /// </summary>
    public class IcedTea
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Iced Tea";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "Freshly brewed iced tea with choice of sweetness";

        /// <summary>
        /// Whether the iced tea includes ice.
        /// Defaults to true.
        /// </summary>
        public bool Ice { get; set; } = true;

        /// <summary>
        /// Whether the iced tea is sweetened.
        /// True for sweet tea (default), false for unsweetened.
        /// </summary>
        public bool Sweet { get; set; } = true;

        /// <summary>
        /// The price of the iced tea.
        /// Always $2.50 regardless of configuration.
        /// </summary>
        public decimal Price => 2.50m;

        /// <summary>
        /// The calories in the iced tea.
        /// 180 calories if sweetened, 5 calories if unsweetened.
        /// </summary>
        public uint Calories => (uint)(Sweet ? 180 : 5);

        /// <summary>
        /// Preparation information for the iced tea.
        /// Includes "Hold Ice" if ice is excluded,
        /// and "Unsweetened" if the tea is not sweetened.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!Ice) info.Add("Hold Ice");
                if (!Sweet) info.Add("Unsweetened");
                return info;
            }
        }
    }
}
