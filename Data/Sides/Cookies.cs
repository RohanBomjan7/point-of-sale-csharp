using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents freshly baked cookies available in various flavors.
    /// Customers can select between 2 and 6 cookies.
    /// </summary>
    public class Cookies
    {
        /// <summary>
        /// Enumerates available cookie flavors.
        /// </summary>
        public enum CookieType
        {
            /// <summary>Chocolate chip cookies.</summary>
            ChocolateChip,
            /// <summary>Oatmeal raisin cookies.</summary>
            OatmealRaisin,
            /// <summary>Sugar cookies.</summary>
            Sugar,
            /// <summary>Peanut butter cookies.</summary>
            PeanutButter
        }

        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Cookies";

        /// <summary>
        /// A description of this menu item.
        /// </summary>
        public string Description => "Freshly baked cookies in a variety of flavors";

        /// <summary>
        /// Gets or sets the cookie flavor.
        /// Defaults to <see cref="CookieType.ChocolateChip"/>.
        /// </summary>
        public CookieType Flavor { get; set; } = CookieType.ChocolateChip;
        /// <summary>
        /// cooikie count
        /// </summary>
        private uint _cookieCount = 2;

        /// <summary>
        /// Gets or sets the number of cookies.
        /// Must be between 2 and 6 inclusive.
        /// Attempts to set values outside the range are ignored.
        /// </summary>
        public uint CookieCount
        {
            get => _cookieCount;
            set
            {
                if (value >= 2 && value <= 6)
                {
                    _cookieCount = value;
                }
            }
        }

        /// <summary>
        /// Gets the price of the cookies.
        /// $3.00 per pair (2 cookies), plus $1.75 for an extra unpaired cookie.
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal price = (CookieCount / 2) * 3.00m;
                if (CookieCount % 2 == 1)
                {
                    price += 1.75m;
                }
                return price;
            }
        }

        /// <summary>
        /// Gets the calorie count of the cookies,
        /// based on flavor and cookie count.
        /// <list type="bullet">
        /// <item><description>Chocolate Chip: 180 per cookie</description></item>
        /// <item><description>Oatmeal Raisin: 150 per cookie</description></item>
        /// <item><description>Sugar: 160 per cookie</description></item>
        /// <item><description>Peanut Butter: 190 per cookie</description></item>
        /// </list>
        /// </summary>
        public uint Calories
        {
            get
            {
                int perCookie = Flavor switch
                {
                    CookieType.ChocolateChip => 180,
                    CookieType.OatmealRaisin => 150,
                    CookieType.Sugar => 160,
                    CookieType.PeanutButter => 190,
                    _ => 180
                };

                return (uint)(perCookie * CookieCount);
            }
        }

        /// <summary>
        /// Gets the preparation information for the cookies.
        /// Format: "{CookieCount} {Flavor} Cookies".
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>
                {
                    $"{CookieCount} {FlavorDisplay(Flavor)} Cookies"
                };
                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="CookieType"/> into a display string.
        /// </summary>
        /// <param name="t">The cookie flavor.</param>
        /// <returns>A user-friendly display string.</returns>
        private static string FlavorDisplay(CookieType t) => t switch
        {
            CookieType.ChocolateChip => "Chocolate Chip",
            CookieType.OatmealRaisin => "Oatmeal Raisin",
            CookieType.Sugar => "Sugar",
            CookieType.PeanutButter => "Peanut Butter",
            _ => t.ToString()
        };
    }
}
