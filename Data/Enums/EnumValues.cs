using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;
using SubHero.Data.Drinks;
using SubHero.Data.Sides;

namespace SubHero.Data.Enums
{
    public static class EnumValues
    {
        public static Array Sizes => Enum.GetValues(typeof(SizeType));
        public static Array Breads => Enum.GetValues(typeof(BreadType));
        public static Array SodaTypes => Enum.GetValues(typeof(FountainDrink.SodaType));
        public static Array CookieTypes => Enum.GetValues(typeof(Cookies.CookieType));
    }
}

