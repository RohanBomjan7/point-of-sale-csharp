using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents freshly baked cookies offered as a side item.
    /// Customers can choose a flavor and set the number of cookies (2–6).
    /// Inherits from <see cref="Side"/>.
    /// </summary>
    public sealed class Cookies : Side
    {
        /// <summary>
        /// Enumerates available cookie flavor options.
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
        /// Gets or sets the cookie flavor.
        /// Defaults to <see cref="CookieType.ChocolateChip"/>.
        /// </summary>
        public CookieType Flavor { get; set; } = CookieType.ChocolateChip;
        /// <summary>
        /// pr
        /// </summary>
        private uint _cookieCount = 2;

        /// <summary>
        /// Gets or sets the number of cookies.
        /// Valid range: 2–6. Invalid values are ignored.
        /// Defaults to <c>2</c>.
        /// </summary>
        public uint CookieCount
        {
            get => _cookieCount;
            set
            {
                if (value >= 2 && value <= 6)
                    _cookieCount = value;
            }
        }

        /// <summary>The display name of this side item.</summary>
        public override string Name => "Cookies";

        /// <summary>A short description of this side item.</summary>
        public override string Description => "Freshly baked cookies in a variety of flavors";

        /// <summary>
        /// Gets the price of the cookies.
        /// <list type="bullet">
        ///   <item><description>Each pair of cookies costs $3.00.</description></item>
        ///   <item><description>If the count is odd, the extra single cookie costs $1.75.</description></item>
        /// </list>
        /// Example: 2 cookies = $3.00, 3 cookies = $4.75, 4 cookies = $6.00.
        /// </summary>
        public override decimal Price
        {
            get
            {
                var pairs = _cookieCount / 2;
                var extra = _cookieCount % 2;
                return pairs * 3.00m + extra * 1.75m;
            }
        }

        /// <summary>
        /// Gets the total calories of the cookies.
        /// Computed as <c>CookieCount × PerCookie(Flavor)</c>.
        /// </summary>
        public override uint Calories => (uint)(_cookieCount * PerCookie(Flavor));

        /// <summary>
        /// Gets preparation information for the cookies.
        /// Always includes the count and flavor in a string like "3 Chocolate Chip Cookies".
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                string flavor = Flavor switch
                {
                    CookieType.ChocolateChip => "Chocolate Chip",
                    CookieType.OatmealRaisin => "Oatmeal Raisin",
                    CookieType.PeanutButter => "Peanut Butter",
                    _ => "Sugar"
                };
                return new[] { $"{_cookieCount} {flavor} Cookies" };
            }
        }

        /// <summary>
        /// Gets the per-cookie calorie value for the given flavor.
        /// </summary>
        /// <param name="t">The cookie flavor.</param>
        /// <returns>The calories for a single cookie of that flavor.</returns>
        private static int PerCookie(CookieType t) => t switch
        {
            CookieType.ChocolateChip => 180,
            CookieType.OatmealRaisin => 150,
            CookieType.Sugar => 160,
            CookieType.PeanutButter => 190,
            _ => 0
        };
    }
}
