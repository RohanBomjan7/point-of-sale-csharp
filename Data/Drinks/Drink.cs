using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Abstract base class for all drink menu items.
    /// Provides common functionality for sizing and ounces,
    /// and enforces implementation of menu item properties
    /// defined by <see cref="IMenuItem"/>.
    /// </summary>
    public abstract class Drink : IMenuItem, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// <summary>Raises PropertyChanged (call from derived classes too).</summary>
        /// </summary>
        /// <param name="name">n</param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// private
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Gets or sets the size of the drink.
        /// Defaults to <see cref="SizeType.Medium"/>.
        /// </summary>
        public virtual SizeType Size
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
        /// Gets the number of ounces corresponding to the current <see cref="Size"/>.
        /// <list type="bullet">
        ///   <item><description>Small = 16 oz</description></item>
        ///   <item><description>Medium = 20 oz</description></item>
        ///   <item><description>Large = 32 oz</description></item>
        /// </list>
        /// </summary>
        protected int Ounces => Size switch
        {
            SizeType.Small => 16,
            SizeType.Medium => 20,
            SizeType.Large => 32,
            _ => 20
        };

        /// <summary>
        /// Gets the display name of the drink.
        /// Must be overridden in derived classes.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Gets a short description of the drink.
        /// Must be overridden in derived classes.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Gets the price of the drink.
        /// Must be overridden in derived classes.
        /// </summary>
        public abstract decimal Price { get; }

        /// <summary>
        /// Gets the total calories in the drink.
        /// Must be overridden in derived classes.
        /// </summary>
        public abstract uint Calories { get; }

        /// <summary>
        /// Gets preparation information for the drink.
        /// Defaults to including only the <see cref="Size"/>.
        /// Derived classes may override this property to add
        /// more details (e.g., ice, flavor, sweetness).
        /// </summary>
        public abstract IEnumerable<string> PreparationInformation{ get;}
        /// <summary>
        /// Returns the display name of this menu item for the GUI lists
        /// </summary>
        /// <returns>s</returns>
        public override string ToString()=> Name;
    }
}
