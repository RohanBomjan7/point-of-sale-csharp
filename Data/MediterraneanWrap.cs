using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a vegetarian Mediterranean-style wrap.
    /// </summary>
    public class MediterraneanWrap
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "Mediterranean Wrap";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "A vegetarian Mediterranean-style wrap";

        /// <summary>
        /// Whether the wrap includes hummus.
        /// Defaults to true.
        /// </summary>
        public bool Hummus { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes feta cheese.
        /// Defaults to true.
        /// </summary>
        public bool FetaCheese { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes kalamata olives.
        /// Defaults to true.
        /// </summary>
        public bool KalamataOlives { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes cucumber.
        /// Defaults to true.
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes tomato.
        /// Defaults to true.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes Italian dressing.
        /// Defaults to true.
        /// </summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes roasted red peppers.
        /// Defaults to true.
        /// </summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes avocado.
        /// Defaults to false (non-default add-on).
        /// </summary>
        public bool Avocado { get; set; } = false;

        /// <summary>
        /// The price of the wrap.
        /// $7.99 by default, plus $1.00 if avocado is included.
        /// </summary>
        public decimal Price => 7.99m + (Avocado ? 1.00m : 0m);

        /// <summary>
        /// The calories in the wrap.
        /// 525 for the default configuration; adjusted for excluded defaults or added avocado.
        /// </summary>
        public uint Calories
        {
            get
            {
                int calories = 525;
                if (!Hummus) calories -= 120;
                if (!FetaCheese) calories -= 70;
                if (!KalamataOlives) calories -= 15;
                if (!Cucumber) calories -= 5;
                if (!Tomato) calories -= 10;
                if (!ItalianDressing) calories -= 70;
                if (!RoastedRedPeppers) calories -= 15;
                if (Avocado) calories += 100;
                return (uint)(calories < 0 ? 0 : calories);
            }
        }

        /// <summary>
        /// Preparation information for the wrap.
        /// Includes "Hold &lt;Ingredient&gt;" for excluded defaults,
        /// and "Add Avocado" if avocado is included.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!Hummus) info.Add("Hold Hummus");
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!KalamataOlives) info.Add("Hold Kalamata Olives");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");
                if (Avocado) info.Add("Add Avocado");
                return info;
            }
        }
    }
}
