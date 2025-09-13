using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a garden side salad menu item with various veggies and an optional avocado add-on.
    /// </summary>
    public class SideSalad
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Side Salad";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "Garden salad with lots of veggies";

        /// <summary>
        /// Whether the salad includes feta cheese.
        /// Defaults to true.
        /// </summary>
        public bool FetaCheese { get; set; } = true;

        /// <summary>
        /// Whether the salad includes tomato.
        /// Defaults to true.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether the salad includes cucumber.
        /// Defaults to true.
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// Whether the salad includes red onion.
        /// Defaults to true.
        /// </summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>
        /// Whether the salad includes ranch dressing.
        /// Defaults to true.
        /// </summary>
        public bool RanchDressing { get; set; } = true;

        /// <summary>
        /// Whether the salad includes avocado.
        /// Defaults to false (non-default add-on).
        /// </summary>
        public bool Avocado { get; set; } = false;

        /// <summary>
        /// The price of the side salad.
        /// $4.99 by default, plus $1.00 if avocado is included.
        /// </summary>
        public decimal Price => 4.99m + (Avocado ? 1.00m : 0m);

        /// <summary>
        /// The calories in the side salad.
        /// 400 for the default configuration; adjusted for excluded defaults or added avocado.
        /// </summary>
        public uint Calories
        {
            get
            {
                int calories = 400;
                if (!FetaCheese) calories -= 140;
                if (!Tomato) calories -= 20;
                if (!Cucumber) calories -= 10;
                if (!RedOnion) calories -= 10;
                if (!RanchDressing) calories -= 200;
                if (Avocado) calories += 100;
                return (uint)(calories < 0 ? 0 : calories);
            }
        }

        /// <summary>
        /// Preparation information for the side salad.
        /// Includes "Hold &lt;Ingredient&gt;" for excluded defaults,
        /// and "Add Avocado" if avocado is included.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!Tomato) info.Add("Hold Tomato");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!RedOnion) info.Add("Hold Red Onion");
                if (!RanchDressing) info.Add("Hold Ranch Dressing");
                if (Avocado) info.Add("Add Avocado");
                return info;
            }
        }
    }
}

