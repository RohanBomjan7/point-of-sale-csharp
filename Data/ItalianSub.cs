using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Represents an Italian-inspired sub with layers of savory meats and cheeses.
    /// </summary>
    public class ItalianSub
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Italian Sub";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "An Italian-inspired sub with layers of savory meats and cheeses";

        /// <summary>
        /// Whether the sub includes salami.
        /// Defaults to true.
        /// </summary>
        public bool Salami { get; set; } = true;

        /// <summary>
        /// Whether the sub includes pepperoni.
        /// Defaults to true.
        /// </summary>
        public bool Pepperoni { get; set; } = true;

        /// <summary>
        /// Whether the sub includes ham.
        /// Defaults to true.
        /// </summary>
        public bool Ham { get; set; } = true;

        /// <summary>
        /// Whether the sub includes provolone cheese.
        /// Defaults to true.
        /// </summary>
        public bool ProvoloneCheese { get; set; } = true;

        /// <summary>
        /// Whether the sub includes cheddar cheese.
        /// Defaults to true.
        /// </summary>
        public bool CheddarCheese { get; set; } = true;

        /// <summary>
        /// Whether the sub includes lettuce.
        /// Defaults to true.
        /// </summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>
        /// Whether the sub includes tomato.
        /// Defaults to true.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether the sub includes Italian dressing.
        /// Defaults to true.
        /// </summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>
        /// Whether the sub includes roasted red peppers.
        /// Defaults to true.
        /// </summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// The price of the Italian sub.
        /// Always $10.99 regardless of configuration.
        /// </summary>
        public decimal Price => 10.99m;

        /// <summary>
        /// The calories in the Italian sub.
        /// 840 for the default configuration; reduced when default ingredients are removed.
        /// </summary>
        public uint Calories
        {
            get
            {
                int calories = 840;
                if (!Salami) calories -= 120;
                if (!Pepperoni) calories -= 90;
                if (!Ham) calories -= 80;
                if (!ProvoloneCheese) calories -= 80;
                if (!CheddarCheese) calories -= 80;
                if (!Lettuce) calories -= 5;
                if (!Tomato) calories -= 10;
                if (!ItalianDressing) calories -= 70;
                if (!RoastedRedPeppers) calories -= 15;
                return (uint)(calories < 0 ? 0 : calories);
            }
        }

        /// <summary>
        /// Preparation information for the Italian sub.
        /// Includes "Hold &lt;Ingredient&gt;" for any default ingredient that is excluded.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!Salami) info.Add("Hold Salami");
                if (!Pepperoni) info.Add("Hold Pepperoni");
                if (!Ham) info.Add("Hold Ham");
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (!CheddarCheese) info.Add("Hold Cheddar Cheese");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");
                return info;
            }
        }
    }
}

