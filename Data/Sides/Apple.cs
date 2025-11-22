using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a fresh apple side item. 
    /// The apple can be served either whole or sliced for convenience.
    /// Supports <see cref="INotifyPropertyChanged"/> for UI updates.
    /// </summary>
    public sealed class Apple : Side, INotifyPropertyChanged
    {
        /// <summary>
        /// Occurs when a property value changes, such as
        /// when <see cref="Sliced"/> is toggled.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">The name of the changed property.</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Gets the display name of this side item.
        /// </summary>
        public override string Name => "Apple";

        /// <summary>
        /// Gets a short description of this side item.
        /// </summary>
        public override string Description => "Fresh apple — whole or sliced";

        /// <summary>
        /// Backing field for <see cref="Sliced"/>.
        /// </summary>
        private bool _sliced;

        /// <summary>
        /// Gets or sets a value indicating whether the apple is sliced.
        /// Changing this value also updates <see cref="PreparationInformation"/>.
        /// </summary>
        public bool Sliced
        {
            get => _sliced;
            set
            {
                if (_sliced == value) return;
                _sliced = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Gets the total price of the apple side.
        /// Whole = $1.25  
        /// Sliced = $1.75  
        /// </summary>
        public override decimal Price => _sliced ? 1.75m : 1.25m;

        /// <summary>
        /// Gets the calorie count of the apple side.
        /// Always 100 calories regardless of preparation.
        /// </summary>
        public override uint Calories => 100u;

        /// <summary>
        /// Gets preparation notes for the apple.
        /// Returns "Sliced" when sliced; otherwise an empty list.
        /// </summary>
        public override IEnumerable<string> PreparationInformation =>
            _sliced ? new[] { "Sliced" } : Array.Empty<string>();
    }
}
