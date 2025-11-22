using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents a customizable iced tea drink.
    /// Supports size, sweetness, and ice options, and automatically updates
    /// price, calories, and preparation instructions through
    /// <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public sealed class IcedTea : Drink, INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when a drink property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event for a property.
        /// </summary>
        /// <param name="name">The name of the changed property.</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        /// <summary>
        /// Backing field for <see cref="DrinkSize"/> / <see cref="Size"/>.
        /// </summary>
        private SizeType _size = SizeType.Small;

        /// <summary>
        /// Backing field for <see cref="Ice"/>.
        /// </summary>
        private bool _ice = true;

        /// <summary>
        /// Backing field for <see cref="Sweet"/>.
        /// </summary>
        private bool _sweet = true;

        /// <summary>
        /// Gets or sets the size of the iced tea.
        /// Notifies size-dependent properties:
        /// <see cref="Size"/>, <see cref="Price"/>,
        /// <see cref="Calories"/>, and <see cref="PreparationInformation"/>.
        /// </summary>
        public SizeType DrinkSize
        {
            get => _size;
            set
            {
                _size = value;

                OnPropertyChanged(nameof(DrinkSize));
                OnPropertyChanged(nameof(Size));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the drink size.
        /// This is an alias to <see cref="DrinkSize"/> for compatibility.
        /// </summary>
        public SizeType Size
        {
            get => DrinkSize;
            set => DrinkSize = value;
        }

        /// <summary>
        /// Gets or sets whether the drink includes ice.
        /// Defaults to <c>true</c>.
        /// Changing this also updates <see cref="PreparationInformation"/>.
        /// </summary>
        public bool Ice
        {
            get => _ice;
            set
            {
                if (_ice == value) return;

                _ice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets whether the iced tea is sweetened.
        /// Defaults to <c>true</c>.
        /// Changing this updates <see cref="Calories"/>
        /// and <see cref="PreparationInformation"/>.
        /// </summary>
        public bool Sweet
        {
            get => _sweet;
            set
            {
                if (_sweet == value) return;

                _sweet = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets the display name of this drink.
        /// </summary>
        public override string Name => "Iced Tea";

        /// <summary>
        /// Gets a brief description of the iced tea.
        /// </summary>
        public override string Description =>
            "Freshly brewed iced tea with choice of sweetness.";

        /// <summary>
        /// Gets the price based on drink size.
        /// Small = $2.25, Medium = $2.50, Large = $3.00.
        /// </summary>
        public override decimal Price =>
            DrinkSize switch
            {
                SizeType.Small => 2.25m,
                SizeType.Medium => 2.50m,
                SizeType.Large => 3.00m,
                _ => 2.50m
            };

        /// <summary>
        /// Gets the total calorie count for the iced tea.
        /// Medium sweet = 180 calories, medium unsweet = 5 calories.
        /// Other sizes scale proportionally by fluid ounces.
        /// </summary>
        public override uint Calories
        {
            get
            {
                int mediumBase = Sweet ? 180 : 5;

                double scale = DrinkSize switch
                {
                    SizeType.Small => 16.0 / 20.0,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 32.0 / 20.0,
                    _ => 1.0
                };

                return (uint)Math.Round(mediumBase * scale);
            }
        }

        /// <summary>
        /// Gets a collection of preparation notes for this drink.
        /// Always lists the drink size, and may include:
        /// "Unsweetened" and/or "Hold Ice".
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var list = new List<string> { DrinkSize.ToString() };

                if (!Sweet)
                    list.Add("Unsweetened");

                if (!Ice)
                    list.Add("Hold Ice");

                return list;
            }
        }
    }
}
