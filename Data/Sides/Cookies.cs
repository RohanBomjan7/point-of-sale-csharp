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
    /// <summary>
    /// Represents freshly baked cookies offered as a side item.
    /// Customers can choose a flavor and adjust the number of cookies (2–6).
    /// Supports data binding via INotifyPropertyChanged.
    /// </summary>
    public sealed class Cookies : Side, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>Available cookie flavors.</summary>
        public enum CookieFlavor { ChocolateChip, OatmealRaisin, Sugar, PeanutButter }

        public uint _count { get; set; } = 2;
        public CookieFlavor _flavor { get; set; } = CookieFlavor.ChocolateChip;
        // default 2 cookies

        /// <summary>Gets or sets the cookie flavor.</summary>
        public CookieFlavor Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;
                _flavor = value;
                OnPropertyChanged();                  // Flavor
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the number of cookies (valid range: 2–6).
        /// Notifies Price, Calories, and PreparationInformation.
        /// </summary>
        public uint Count
        {
            get => _count;
            set
            {
                if (value < 2 || value > 6 || _count == value) return;
                _count = value;
                OnPropertyChanged();                  // Count
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        // Optional alias if any XAML still binds to CookieCount:
        public uint CookieCount
        {
            get => Count;
            set => Count = value;
        }

        /// <inheritdoc/>
        public override string Name => "Cookies";

        /// <inheritdoc/>
        public override string Description => "Freshly baked cookies in a variety of flavors.";

        /// <summary>
        /// Two cookies = $3.00; each extra single = $1.75.
        /// (i.e., 2→$3.00, 3→$4.75, 4→$6.00, 5→$7.75, 6→$9.00)
        /// </summary>
        public override decimal Price
        {
            get
            {
                var pairs = Count / 2;
                var single = Count % 2;
                decimal basePrice = pairs * 3.00m + single * 1.75m;

                return basePrice;
            }
        }

        /// <summary>Total calories = Count × calories per cookie (by flavor).</summary>
        public override uint Calories => Count * (uint)PerCookie(Flavor);

        public override IEnumerable<string> PreparationInformation =>
            new[] { $"{Count} {FlavorToText(Flavor)} Cookies" };

        public Array FlavorOptions => Enum.GetValues(typeof(CookieFlavor));

        private static string FlavorToText(CookieFlavor f) => f switch
        {
            CookieFlavor.ChocolateChip => "Chocolate Chip",
            CookieFlavor.OatmealRaisin => "Oatmeal Raisin",
            CookieFlavor.Sugar => "Sugar",
            CookieFlavor.PeanutButter => "Peanut Butter",
            _ => f.ToString()
        };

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

