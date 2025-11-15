using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents an iced tea drink option.
    /// Supports customization of sweetness and ice,
    /// and calculates price and calories based on size and options.
    /// </summary>
    public sealed class IcedTea : Drink, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private SizeType _size = SizeType.Small;   // start at Small so every InlineData hits a change
        private bool _ice = true;
        private bool _sweet = true;

        /// <summary>
        /// Gets or sets the drink size.
        /// </summary>
        /// <remarks>
        /// Changing this notifies <see cref="Size"/>, <see cref="Price"/>,
        /// <see cref="Calories"/>, and <see cref="PreparationInformation"/>.
        /// </remarks>
        public SizeType Size
        {
            get => _size;
            set
            {
                // IMPORTANT: no "if (_size == value) return;" here
                _size = value;
                OnPropertyChanged();                     // "Size"
                OnPropertyChanged(nameof(Price));        // Price depends on size
                OnPropertyChanged(nameof(Calories));     // Calories depend on size
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }
        /// <summary>
        /// Alias used by some tests/tutorials.
        /// Setting this simply redirects to <see cref="Size"/>.
        /// </summary>
        public SizeType DrinkSize
        {
            get => Size;
            set => Size = value;
        }

        /// <summary>
        /// Gets or sets whether ice is included (default true).
        /// </summary>
        public bool Ice
        {
            get => _ice;
            set
            {
                if (_ice == value) return;
                _ice = value;
                OnPropertyChanged(); // "Ice"
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets whether the tea is sweetened (default true).
        /// </summary>
        public bool Sweet
        {
            get => _sweet;
            set
            {
                if (_sweet == value) return;
                _sweet = value;
                OnPropertyChanged(); // "Sweet"
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        public override string Name => "Iced Tea";

        public override string Description =>
            "Freshly brewed iced tea with choice of sweetness";

        /// <summary>
        /// Price by size: Small = 2.25, Medium = 2.50, Large = 3.00.
        /// </summary>
        public override decimal Price =>
            Size switch
            {
                SizeType.Small => 2.25m,
                SizeType.Medium => 2.50m,
                SizeType.Large => 3.00m,
                _ => 2.50m
            };

        /// <summary>
        /// Calories based on size and sweetness.
        /// Medium sweet = 180, medium unsweet = 5; others scale by ounces.
        /// </summary>
        public override uint Calories
        {
            get
            {
                int medium = Sweet ? 180 : 5;
                double factor = Size switch
                {
                    SizeType.Small => 16.0 / 20.0,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 32.0 / 20.0,
                    _ => 1.0
                };
                return (uint)Math.Round(medium * factor);
            }
        }

        /// <summary>
        /// Preparation info: size, plus "Unsweetened" and/or "Hold Ice".
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string> { Size.ToString() };
                if (!Sweet) info.Add("Unsweetened");
                if (!Ice) info.Add("Hold Ice");
                return info;
            }
        }
    }
}
