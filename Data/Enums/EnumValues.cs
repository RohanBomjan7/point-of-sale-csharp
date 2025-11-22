using System;
using SubHero.Data.Enums;
using SubHero.Data.Drinks;
using SubHero.Data.Sides;

namespace SubHero.Data.Enums
{
    /// <summary>
    /// Provides convenient access to the available values of commonly used
    /// enumeration types throughout the SubHero application.
    /// </summary>
    /// <remarks>
    /// These arrays are primarily used for UI binding scenarios where a list of
    /// enum values must be displayed, such as selection controls for size,
    /// bread type, soda flavors, or cookie flavors.
    /// </remarks>
    public static class EnumValues
    {
        /// <summary>
        /// Gets all available <see cref="SizeType"/> values.
        /// </summary>
        public static Array Sizes => Enum.GetValues(typeof(SizeType));

        /// <summary>
        /// Gets all available <see cref="BreadType"/> values.
        /// </summary>
        public static Array Breads => Enum.GetValues(typeof(BreadType));

        /// <summary>
        /// Gets all available soda flavor values for <see cref="FountainDrink"/>.
        /// </summary>
        public static Array SodaTypes => Enum.GetValues(typeof(FountainDrink.SodaType));

        /// <summary>
        /// Gets all available cookie flavor types.
        /// </summary>
        public static Array CookieTypes => Enum.GetValues(typeof(CookieFlavor));
    }
}
