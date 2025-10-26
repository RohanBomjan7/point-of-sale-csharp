using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SubHero.Data.Sides
{
    /// <summary>
    /// Represents a fresh apple side. Can be served whole or sliced.
    /// </summary>
    public sealed class Apple : Side, INotifyPropertyChanged
    {
        /// <summary>
        /// as
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// as
        /// </summary>
        /// <param name="name">ak</param>
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Gets the display name of this side item.
        /// </summary>
        public override string Name => "Apple";

        /// <summary>
        /// A short description of this side item.
        /// </summary>
        public override string Description => "Fresh apple — whole or sliced";
        /// <summary>
        /// sliced
        /// </summary>
        private bool _sliced;
        /// <summary>
        /// Gets or sets whether the apple is sliced.
        /// </summary>
        public bool Sliced
        {
            get => _sliced;
            set
            {
                if (_sliced == value) return;
                _sliced = value;
                OnPropertyChanged();                    
                OnPropertyChanged(nameof(Price));        
                OnPropertyChanged(nameof(PreparationInformation)); 
            }
        }

        /// <summary>
        /// Gets the base price of the apple.
        /// Adds $0.25 when sliced.
        /// </summary>
        public override decimal Price => _sliced ? 1.75m : 1.25m;

        /// <summary>
        /// Gets the total calories for the apple.
        /// </summary>
        public override uint Calories => 95;

        /// <summary>
        /// Gets the preparation information for the apple.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                if (_sliced)
                    return new[] { "Sliced" };
                return Array.Empty<string>();
            }
        }
    }
}
