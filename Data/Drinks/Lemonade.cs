using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Represents a freshly squeezed lemonade drink available in either
    /// classic or strawberry flavor. Supports customizable size and ice options,
    /// with automatic property change notifications for UI updates.
    /// </summary>
    public sealed class Lemonade : Drink, INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises a <see cref="PropertyChanged"/> event for the given property.
        /// </summary>
        /// <param name="n">The name of the property that changed.</param>
        private void OnPC([CallerMemberName] string? n = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        /// <summary>
        /// Defines the available lemonade flavor options.
        /// </summary>
        public enum LemonadeFlavor
        {
            /// <summary>Freshly squeezed classic lemonade.</summary>
            Classic,

            /// <summary>Strawberry-flavored lemonade.</summary>
            Strawberry
        }

        /// <summary>
        /// Backing field for <see cref="DrinkSize"/> and <see cref="Size"/>.
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Backing field for <see cref="Ice"/>.
        /// </summary>
        private bool _ice = true;

        /// <summary>
        /// Backing field for <see cref="Flavor"/>.
        /// </summary>
        private LemonadeFlavor _flavor = LemonadeFlavor.Classic;

        /// <summary>
        /// Gets or sets the selected size of the lemonade.
        /// Updating this also notifies <see cref="Size"/>,
        /// <see cref="Price"/>, <see cref="Calories"/>, and
        /// <see cref="PreparationInformation"/>.
        /// </summary>
        public SizeType DrinkSize
        {
            get => _size;
            set
            {
                _size = value;
                OnPC(nameof(DrinkSize));
                OnPC(nameof(Size));
                OnPC(nameof(Price));
                OnPC(nameof(Calories));
                OnPC(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the lemonade size.
        /// Alias for <see cref="DrinkSize"/> to support UI bindings.
        /// </summary>
        public SizeType Size
        {
            get => DrinkSize;
            set => DrinkSize = value;
        }

        /// <summary>
        /// Gets or sets whether the lemonade includes ice.
        /// Notifies <see cref="PreparationInformation"/> when changed.
        /// </summary>
        public bool Ice
        {
            get => _ice;
            set
            {
                if (_ice == value) return;

                _ice = value;
                OnPC();
                OnPC(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets the lemonade flavor.
        /// Changing this updates <see cref="Strawberry"/>,
        /// <see cref="Price"/>, <see cref="Calories"/>, and
        /// <see cref="PreparationInformation"/>.
        /// </summary>
        public LemonadeFlavor Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;

                _flavor = value;
                OnPC();
                OnPC(nameof(Strawberry));
                OnPC(nameof(Price));
                OnPC(nameof(Calories));
                OnPC(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets or sets whether the lemonade is strawberry flavored.
        /// This acts as a simple UI-friendly boolean bound to <see cref="Flavor"/>.
        /// </summary>
        public bool Strawberry
        {
            get => _flavor == LemonadeFlavor.Strawberry;
            set
            {
                var newFlavor = value ? LemonadeFlavor.Strawberry : LemonadeFlavor.Classic;

                if (_flavor == newFlavor) return;

                _flavor = newFlavor;
                OnPC();
                OnPC(nameof(Flavor));
                OnPC(nameof(Price));
                OnPC(nameof(Calories));
                OnPC(nameof(PreparationInformation));
            }
        }

        /// <inheritdoc/>
        public override string Name => "Lemonade";

        /// <inheritdoc/>
        public override string Description =>
            "Freshly squeezed lemonade available in classic or strawberry flavors.";

        /// <summary>
        /// Gets the price of the lemonade based on size and flavor.
        /// <para>Classic Medium = $3.00</para>
        /// <para>Strawberry Medium = $3.50</para>
        /// Small subtracts $0.25, Large adds $0.50.
        /// </summary>
        public override decimal Price
        {
            get
            {
                decimal medium = Strawberry ? 3.50m : 3.00m;

                return DrinkSize switch
                {
                    SizeType.Small => medium - 0.25m,
                    SizeType.Medium => medium,
                    SizeType.Large => medium + 0.50m,
                    _ => medium
                };
            }
        }

        /// <summary>
        /// Gets the calorie count of the lemonade based on size and flavor.
        /// <para>Classic Medium = 160 calories</para>
        /// <para>Strawberry Medium = 200 calories</para>
        /// Other sizes scale proportionally (16/20/32 oz).
        /// </summary>
        public override uint Calories
        {
            get
            {
                int medium = Strawberry ? 200 : 160;

                double factor = DrinkSize switch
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
        /// Gets the preparation instructions for the lemonade.
        /// Always includes size, and conditionally includes:
        /// <list type="bullet">
        /// <item><description>"Hold Ice" if ice is removed</description></item>
        /// <item><description>"Add Strawberry" if strawberry flavor is selected</description></item>
        /// </list>
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                yield return DrinkSize.ToString();

                if (!Ice)
                    yield return "Hold Ice";

                if (Strawberry)
                    yield return "Add Strawberry";
            }
        }

        /// <summary>
        /// Gets all <see cref="SizeType"/> values for UI elements such as ComboBoxes.
        /// </summary>
        public Array SizeOptions => Enum.GetValues(typeof(SizeType));
    }
}
