using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents a customizable soda dispensed from a fountain.
    /// </summary>
    /// <remarks>
    /// Bindable properties (<see cref="Size"/>, <see cref="Flavor"/>, <see cref="Ice"/>) raise
    /// <see cref="PropertyChanged"/> notifications and also notify dependent computed
    /// members such as <see cref="Price"/>, <see cref="Calories"/>, and
    /// <see cref="PreparationInformation"/> when appropriate.
    /// </remarks>
    public sealed class FountainDrink : Drink, INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when a bindable property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises <see cref="PropertyChanged"/> for the given property.
        /// </summary>
        /// <param name="name">b</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// defaulr
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Gets or sets the cup size of the drink.
        /// </summary>
        /// <remarks>
        /// Changing <see cref="Size"/> also raises notifications for
        /// <see cref="Price"/>, <see cref="Calories"/>, and <see cref="PreparationInformation"/>.
        /// </remarks>
        public SizeType Size
        {
            get => _size;
            set
            {
                if (_size == value) return;
                _size = value;
                OnPropertyChanged(); // Size
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Available soda flavors for a <see cref="FountainDrink"/>.
        /// </summary>
        public enum SodaType
        {
            /// <summary>Coca-Cola.</summary>
            Coke,
            /// <summary>Coca-Cola Zero Sugar (0 calories).</summary>
            CokeZero,
            /// <summary>Orange Fanta.</summary>
            OrangeFanta,
            /// <summary>Mountain Dew.</summary>
            MountainDew,
            /// <summary>Dr Pepper.</summary>
            DrPepper
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FountainDrink"/> class
        /// with defaults of <see cref="SizeType.Medium"/>, <see cref="SodaType.Coke"/>,
        /// and <see cref="Ice"/> = <see langword="true"/>.
        /// </summary>
        public FountainDrink()
        {
            Size = SizeType.Medium;
            _flavor = SodaType.Coke;
            _ice = true;
        }

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Name => "Fountain Drink";

        /// <summary>
        /// inheritdoc
        /// </summary>
        public override string Description => "Standard soda from the fountain";
        /// <summary>
        /// Backing field for Flavor
        /// </summary>
        private SodaType _flavor = SodaType.Coke;

        /// <summary>
        /// Gets or sets the selected soda flavor.
        /// </summary>
        /// <remarks>
        /// Changing <see cref="Flavor"/> raises notifications for
        /// <see cref="Calories"/> and <see cref="PreparationInformation"/>.
        /// </remarks>
        public SodaType Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;
                _flavor = value;
                OnPropertyChanged(); // Flavor
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        ///Backing field for Ice
        /// </summary>
        private bool _ice = true;

        /// <summary>
        /// Gets or sets whether the drink includes ice.
        /// </summary>
        /// <remarks>
        /// Changing <see cref="Ice"/> raises a notification for
        /// <see cref="PreparationInformation"/>.
        /// </remarks>
        public bool Ice
        {
            get => _ice;
            set
            {
                if (_ice == value) return;
                _ice = value;
                OnPropertyChanged(); // Ice
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets the price based on <see cref="Size"/>.
        /// </summary>
        /// <value>
        /// Small = $1.75; Medium = $2.00; Large = $2.50.
        /// </value>
        public override decimal Price => Size switch
        {
            SizeType.Small => 1.75m,
            SizeType.Medium => 2.00m,
            SizeType.Large => 2.50m,
            _ => 2.00m
        };
        /// <summary>
        /// Gets the fluid ounces corresponding to the current <see cref="Size"
        /// </summary>
        public uint Ounces => Size switch
        {
            SizeType.Small => 12u,
            SizeType.Medium => 16u,
            SizeType.Large => 20u,
            _ => 16u
        };

        /// <summary>
        /// Gets the total calories for the drink.
        /// </summary>
        /// <remarks>
        /// Computed as <c>Ounces × calories-per-ounce</c>, where the per-ounce values are:
        /// Coke = 12, Coke Zero = 0, Dr Pepper = 13, Orange Fanta = 13, Mountain Dew = 14.
        /// </remarks>
        public override uint Calories
        {
            get
            {
                int perOz = Flavor switch
                {
                    SodaType.Coke => 12,
                    SodaType.CokeZero => 0,
                    SodaType.DrPepper => 13,
                    SodaType.OrangeFanta => 13,
                    SodaType.MountainDew => 14,
                    _ => 12
                };
                return (uint)(Ounces * perOz);
            }
        }

        /// <summary>
        /// Gets a sequence of human-readable preparation steps for the order ticket.
        /// </summary>
        /// <remarks>
        /// Includes the <see cref="Size"/> and the friendly flavor name. Adds
        /// <c>"Hold Ice"</c> when <see cref="Ice"/> is <see langword="false"/>.
        /// </remarks>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                var list = new List<string>
                {
                    Size.ToString(),
                    Flavor switch
                    {
                        SodaType.Coke => "Coke",
                        SodaType.CokeZero => "Coke Zero",
                        SodaType.OrangeFanta => "Orange Fanta",
                        SodaType.MountainDew => "Mountain Dew",
                        SodaType.DrPepper => "Dr. Pepper",
                        _ => Flavor.ToString()
                    }
                };

                if (!Ice) list.Add("Hold Ice");
                return list;
            }
        }

        /// <summary>
        /// Converts a <see cref="SodaType"/> value to a user-facing display string.
        /// </summary>
        /// <param name="t">The soda flavor.</param>
        /// <returns>The friendly display text for the given flavor.</returns>
        private static string FlavorDisplay(SodaType t) => t switch
        {
            SodaType.Coke => "Coke",
            SodaType.CokeZero => "Coke Zero",
            SodaType.OrangeFanta => "Orange Fanta",
            SodaType.MountainDew => "Mountain Dew",
            SodaType.DrPepper => "Dr. Pepper",
            _ => t.ToString()
        };
        public Array SizeOptions => Enum.GetValues(typeof(SizeType));
        public Array BreadOptions => Enum.GetValues(typeof(BreadType));
    }
}
