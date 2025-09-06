using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a California-style club sandwich in a wrap.
    /// </summary>
    public class CaliforniaClubWrap
    {
        /// <summary>
        /// The name of this item.
        /// </summary>
        public string Name { get; } = "California Club Wrap";

        /// <summary>
        /// A description of this item.
        /// </summary>
        public string Description => "A California-style club in a wrap";

        /// <summary>
        /// Whether the wrap includes turkey.
        /// Defaults to true.
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes bacon.
        /// Defaults to true.
        /// </summary>
        public bool Bacon { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes avocado.
        /// Defaults to true.
        /// </summary>
        public bool Avocado { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes Swiss cheese.
        /// Defaults to true.
        /// </summary>
        public bool SwissCheese { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes tomato.
        /// Defaults to true.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes sprouts.
        /// Defaults to true.
        /// </summary>
        public bool Sprouts { get; set; } = true;

        /// <summary>
        /// Whether the wrap includes mayonnaise.
        /// Defaults to true.
        /// </summary>
        public bool Mayo { get; set; } = true;

        /// <summary>
        /// The price of the wrap.
        /// Always $9.49 regardless of configuration.
        /// </summary>
        public decimal Price => 9.49m;

        /// <summary>
        /// The calories in the wrap.
        /// 695 for the default configuration; reduced when default ingredients are removed.
        /// </summary>
        public uint Calories
        {
            get
            {
                int calories = 695;
                if (!Turkey) calories -= 80;
                if (!Bacon) calories -= 100;
                if (!Avocado) calories -= 100;
                if (!SwissCheese) calories -= 80;
                if (!Tomato) calories -= 10;
                if (!Sprouts) calories -= 5;
                if (!Mayo) calories -= 100;
                return (uint)(calories < 0 ? 0 : calories);
            }
        }

        /// <summary>
        /// Preparation information for the wrap.
        /// Includes "Hold &lt;Ingredient&gt;" for any default ingredient that is excluded.
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();
                if (!Turkey) info.Add("Hold Turkey");
                if (!Bacon) info.Add("Hold Bacon");
                if (!Avocado) info.Add("Hold Avocado");
                if (!SwissCheese) info.Add("Hold Swiss Cheese");
                if (!Tomato) info.Add("Hold Tomato");
                if (!Sprouts) info.Add("Hold Sprouts");
                if (!Mayo) info.Add("Hold Mayo");
                return info;
            }
        }
    }
}



