using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a vegetarian sandwich piled high with crisp veggies and two cheeses.
    /// </summary>
    public class VeggieSandwich
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Veggie Sandwich";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "A vegetarian sandwich piled high with crisp veggies and two cheeses";

        /// <summary>
        /// Whether the sandwich includes provolone cheese.
        /// Defaults to true.
        /// </summary>
        public bool ProvoloneCheese { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes cream cheese.
        /// Defaults to true.
        /// </summary>
        public bool CreamCheese { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes avocado.
        /// Defaults to true.
        /// </summary>
        public bool Avocado { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes lettuce.
        /// Defaults to true.
        /// </summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes tomato.
        /// Defaults to true.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes cucumber.
        /// Defaults to true.
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// Whether the sandwich includes chipotle mayonnaise.
        /// Defaults to true.
        /// </summary>
        public bool ChipotleMayo { get; set; } = true;

        /// <summary>
        /// The price of the veggie sandwich.
        /// Always $7.99 regardless of configuration.
        /// </summary>
        public decimal Price => 7.99m;

        /// <summary>
        /// The calories in the veggie sandwich.
        /// 700 for the default configuration; reduced when default ingredients are removed.
        /// </summary>
        public uint Calories
        {
            get
            {
                int calories = 700;
                if (!ProvoloneCheese) calories -= 80;
                if (!CreamCheese) calories -= 150;
                if (!Avocado) calories -= 100;
                if (!Lettuce) calories -= 5;
                if (!Tomato) calories -= 10;
                if (!Cucumber) calories -= 5;
                if (!ChipotleMayo) calories -= 100;
                return (uint)(calories < 0 ? 0 : calories);
            }
        }

        /// <summary>
        /// Preparation information for the veggie sandwich.
        /// Includes "Hold &lt;Ingredient&gt;" for any default ingredient that is excluded.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (!CreamCheese) info.Add("Hold Cream Cheese");
                if (!Avocado) info.Add("Hold Avocado");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!ChipotleMayo) info.Add("Hold Chipotle Mayo");
                return info;
            }
        }
    }
}

