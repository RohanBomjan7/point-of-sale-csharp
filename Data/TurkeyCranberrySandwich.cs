using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Festive turkey sandwich with cranberry and cream cheese.
    /// </summary>
    public class TurkeyCranberrySandwich
        {
            /// <summary> The menu name. </summary>
            public string Name { get; } = "Turkey Cranberry Sandwich";

            /// <summary> The menu description. </summary>
            public string Description => "A festive sandwich with turkey, cranberry sauce, and cream cheese";

            /// <summary> Whether turkey is included (default true). </summary>
            public bool Turkey { get; set; } = true;

            /// <summary> Whether cranberry sauce is included (default true). </summary>
            public bool CranberrySauce { get; set; } = true;

            /// <summary> Whether cream cheese is included (default true). </summary>
            public bool CreamCheese { get; set; } = true;

            /// <summary> Whether red onion is included (default true). </summary>
            public bool RedOnion { get; set; } = true;

            /// <summary> Whether provolone cheese is included (default false / add-on). </summary>
            public bool ProvoloneCheese { get; set; } = false;

            /// <summary>
            /// Price: $8.49 + $1.00 if BOTH cheeses (cream + provolone) are included.
            /// </summary>
            public decimal Price
            {
                get
                {
                    decimal price = 8.49m;
                    if (CreamCheese && ProvoloneCheese) price += 1.00m;
                    return price;
                }
            }

            /// <summary>
            /// Calories: 605 for default; adjust for excluded defaults and added non-defaults.
            /// </summary>
            public uint Calories
            {
                get
                {
                    int calories = 605;

                    // Default ingredients: subtract if removed
                    if (!Turkey) calories -= 80;
                    if (!CranberrySauce) calories -= 120;
                    if (!CreamCheese) calories -= 150;
                    if (!RedOnion) calories -= 5;

                    // Non-default add-ons: add if included
                    if (ProvoloneCheese) calories += 80;

                    return (uint)(calories < 0 ? 0 : calories);
                }
            }

            /// <summary>
            /// Preparation info: "Hold &lt;Ingredient&gt;" for excluded defaults;
            /// "Add &lt;Ingredient&gt;" for non-defaults that are added.
            /// </summary>
            public IEnumerable<string> PreparationInformation
            {
                get
                {
                    var info = new List<string>();
                    if (!Turkey) info.Add("Hold Turkey");
                    if (!CranberrySauce) info.Add("Hold Cranberry Sauce");
                    if (!CreamCheese) info.Add("Hold Cream Cheese");
                    if (!RedOnion) info.Add("Hold Red Onion");
                    if (ProvoloneCheese) info.Add("Add Provolone Cheese");
                    return info;
                }
            }
        }
    }
