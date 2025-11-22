using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents freshly baked cookies offered as a side item.
    /// Customers may choose from multiple flavors and select a quantity
    /// between 2 and 6 cookies. Supports data binding via
    /// <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public sealed class Cookies : Side, INotifyPropertyChanged
    {
        /// <summary>
        /// inheritdoc
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// property changed
        /// </summary>
        /// <param name="name">s</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Available cookie flavors offered by SubHero.
        /// </summary>
        public enum CookieFlavor
        {
            /// <summary>Classic chocolate chip cookie.</summary>
            ChocolateChip,

            /// <summary>Oatmeal raisin cookie.</summary>
            OatmealRaisin,

            /// <summary>Traditional sugar cookie.</summary>
            Sugar,

            /// <summary>Peanut butter cookie.</summary>
            PeanutButter
        }
        /// <summary>
        /// priav
        /// </summary>
        private uint _count = 2;
        /// <summary>
        /// cookie
        /// </summary>
        private CookieFlavor _flavor = CookieFlavor.ChocolateChip;

        /// <summary>
        /// Gets or sets the selected cookie flavor.
        /// </summary>
        public CookieFlavor Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;
                _flavor = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the number of cookies.
        /// Allowed values are 2 through 6.
        /// </summary>
        public uint Count
        {
            get => _count;
            set
            {
                if (value < 2 || value > 6 || _count == value) return;
                _count = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Optional property alias for XAML bindings that expect a name
        /// like <c>CookieCount</c>.
        /// </summary>
        public uint CookieCount
        {
            get => Count;
            set => Count = value;
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Name => "Cookies";

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Description =>
            "Freshly baked cookies available in multiple flavors.";

        /// <summary>
        /// Gets the total price for the selected number of cookies.
        /// Pricing rules:
        /// <list type="bullet">
        /// <item><description>Two cookies: $3.00</description></item>
        /// <item><description>Each additional cookie: $1.75</description></item>
        /// </list>
        /// </summary>
        public override decimal Price
        {
            get
            {
                var pairs = Count / 2;
                var single = Count % 2;
                return pairs * 3.00m + single * 1.75m;
            }
        }

        /// <summary>
        /// Gets the total calories for the selected cookie count.
        /// Each cookie’s calories vary by flavor.
        /// </summary>
        public override uint Calories =>
            Count * (uint)PerCookie(Flavor);

        /// <summary>
        /// Gets preparation instructions indicating flavor and quantity.
        /// </summary>
        public override IEnumerable<string> PreparationInformation =>
            new[] { $"{Count} {FlavorToText(Flavor)} Cookies" };

        /// <summary>
        /// Gets all available cookie flavor options for binding.
        /// </summary>
        public Array FlavorOptions => Enum.GetValues(typeof(CookieFlavor));
        /// <summary>
        /// Converts a <see cref="CookieFlavor"/> value to a readable string.
        /// </summary>
        /// <param name="f">pa</param>
        /// <returns>r</returns>
        private static string FlavorToText(CookieFlavor f) => f switch
        {
            CookieFlavor.ChocolateChip => "Chocolate Chip",
            CookieFlavor.OatmealRaisin => "Oatmeal Raisin",
            CookieFlavor.Sugar => "Sugar",
            CookieFlavor.PeanutButter => "Peanut Butter",
            _ => f.ToString()
        };

        /// <summary>
        /// Returns the number of calories per cookie for a given flavor.
        /// </summary>
        /// <param name="t">pa</param>
        /// <returns>a</returns>
        private static int PerCookie(CookieFlavor t) => t switch
        {
            CookieFlavor.ChocolateChip => 180,
            CookieFlavor.OatmealRaisin => 150,
            CookieFlavor.Sugar => 160,
            CookieFlavor.PeanutButter => 190,
            _ => 0
        };
    }
}
