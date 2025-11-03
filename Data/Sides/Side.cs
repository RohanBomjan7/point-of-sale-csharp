using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data;

namespace SubHero.Data.Sides
{

    /// <summary>
    /// Abstract base class representing a menu side item (e.g., chips, cookies, salad).
    /// Implements the <see cref="IMenuItem"/> interface to provide
    /// a consistent contract across all sides.
    /// </summary>
    public abstract class Side : IMenuItem, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// <summary>Raises PropertyChanged (call from derived classes too).</summary>
        /// </summary>
        /// <param name="name">n</param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Gets the display name of the side item (e.g., "Chips", "Cookies").
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Gets a short description of the side item.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Gets the price of the side item in USD.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract decimal Price { get; }

        /// <summary>
        /// Gets the total calorie count of the side item.
        /// Must be implemented by derived classes.
        /// </summary>
        public abstract uint Calories { get; }

        /// <summary>
        /// Gets preparation details for the side item, such as flavor,
        /// portion size, or other distinguishing instructions.
        /// Defaults to an empty sequence if not overridden.
        /// </summary>
        public abstract IEnumerable<string> PreparationInformation { get;}

        protected void RaiseComputed()
        {
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }


        /// <summary>
        /// Returns the display name of this menu item for the GUI lists
        /// </summary>
        /// <returns>s</returns>
        public override string ToString() => Name;

    }
}


