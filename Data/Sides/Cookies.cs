using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Sides;

namespace SubHero.Data.Sides
{
    public enum CookieType { ChocolateChip = 150, OatmealRaisin = 140, Sugar = 130 }
    /// <summary>
    /// Represents freshly baked cookies offered as a side item.
    /// Customers can choose a flavor and adjust the number of cookies (2–6).
    /// Supports data binding for automatic GUI updates.
    /// </summary>
    public sealed class Cookies : Side, INotifyPropertyChanged
    {
        /// <summary>
        ///  Raised when a property value changes (for data binding).
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Helper method to raise the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">The name of the property that changed (auto-filled).</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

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
        /// cookie type
        /// </summary>
        private CookieType _flavor = CookieType.ChocolateChip;
        /// <summary>
        /// default cookie count
        /// </summary>
        private uint _cookieCount = 2;

        /// <summary>
        /// Gets or sets the cookie flavor.
        /// Changing the flavor updates <see cref="Calories"/> and <see cref="PreparationInformation"/>.
        /// </summary>
        public CookieType Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;
                _flavor = value;
                OnPropertyChanged();  // Flavor
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the number of cookies (valid range: 2–6).
        /// Changing the count updates <see cref="Price"/>, <see cref="Calories"/>, and <see cref="PreparationInformation"/>.
        /// </summary>
        public uint CookieCount
        {
            get => _cookieCount;
            set
            {
                if (value < 2 || value > 6 || _cookieCount == value) return;
                _cookieCount = value;
                OnPropertyChanged(); // CookieCount
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Name => "Cookies";

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Description => "Freshly baked cookies in a variety of flavors.";

        /// <summary>
        /// Gets the total price.
        /// Two cookies = $3.00; each extra single = $1.75.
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
        /// Total calories = <c>CookieCount × PerCookie(Flavor)</c>.
        /// </summary>
        public override uint Calories => (uint)_cookieCount * (uint)_flavor;

        /// <summary>
        /// Preparation details shown in the order summary.
        /// Example: "3 Peanut Butter Cookies".
        /// </summary>
        public override IEnumerable<string> PreparationInformation =>
            new[] { $"{_cookieCount} {FlavorToText(_flavor)} Cookies" };

        private static string FlavorToText(CookieType f) => f switch
        {
            CookieType.ChocolateChip => "Chocolate Chip",
            CookieType.OatmealRaisin => "Oatmeal Raisin",
            CookieType.Sugar => "Sugar",
            CookieType.PeanutButter => "Peanut Butter",
            _ => f.ToString()
        };

        /// <summary>
        /// Returns calories per cookie for a given flavor.
        /// </summary>
        /// <param name="t">cookie flVOR</param>
        /// <returns>S</returns>
        private static int PerCookie(CookieType t) => t switch
        {
            CookieType.ChocolateChip => 180,
            CookieType.OatmealRaisin => 150,
            CookieType.Sugar => 160,
            CookieType.PeanutButter => 190,
            _ => 0
        };
        public Array FlavorOptions => Enum.GetValues(typeof(CookieType));
    }
}

