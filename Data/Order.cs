using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a customer order containing multiple menu items.
    /// Implements <see cref="ICollection{IMenuItem}"/> so it can be treated like a collection.
    /// </summary>
    public class Order : ICollection<IMenuItem>
    {
        /// <summary>
        /// interference
        /// </summary>
        private readonly List<IMenuItem> _items = new();

        /// <summary>
        /// Gets the subtotal, which is the sum of all item prices in the order.
        /// </summary>
        public decimal Subtotal
        {
            get
            {
                decimal sum = 0m;
                foreach (var i in _items) sum += i?.Price ?? 0m;
                return sum;
            }
        }

        /// <summary>
        /// Gets or sets the sales tax rate applied to the order.
        /// Defaults to 9.15% (0.0915).
        /// </summary>
        public decimal TaxRate { get; set; } = 0.0915m;

        /// <summary>
        /// Gets the tax amount for the order (Subtotal * TaxRate).
        /// Rounded to two decimals using <see cref="MidpointRounding.AwayFromZero"/>.
        /// </summary>
        public decimal Tax => decimal.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Gets the total cost of the order (Subtotal + Tax).
        /// </summary>
        public decimal Total => Subtotal + Tax;

        //---ICollection<IMenuItem> implementation ----------

        /// <summary>
        /// Gets the number of items in the order.
        /// </summary>
        public int Count => _items.Count;

        /// <summary>
        /// Gets a value indicating whether the collection is read-only.
        /// Always returns false.
        /// </summary>
        public bool IsReadOnly => false;

        /// <summary>
        /// Adds a menu item to the order.
        /// </summary>
        /// <param name="item">The <see cref="IMenuItem"/> to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="item"/> is null.</exception>
        public void Add(IMenuItem item)
        {
            if (item is null) throw new ArgumentNullException(nameof(item));
            _items.Add(item);
        }

        /// <summary>
        /// Removes all items from the order.
        /// </summary>
        public void Clear() => _items.Clear();

        /// <summary>
        /// Determines whether the order contains a specific item.
        /// </summary>
        /// <param name="item">The <see cref="IMenuItem"/> to locate.</param>
        /// <returns><c>true</c> if the item is found; otherwise, <c>false</c>.</returns>
        public bool Contains(IMenuItem item) => _items.Contains(item);

        /// <summary>
        /// Copies the elements of the order to an array, starting at the specified array index.
        /// </summary>
        /// <param name="array">The destination array.</param>
        /// <param name="arrayIndex">The zero-based index in <paramref name="array"/> at which copying begins.</param>
        public void CopyTo(IMenuItem[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

        /// <summary>
        /// Removes the first occurrence of a specific item from the order.
        /// </summary>
        /// <param name="item">The <see cref="IMenuItem"/> to remove.</param>
        /// <returns><c>true</c> if the item was removed successfully; otherwise, <c>false</c>.</returns>
        public bool Remove(IMenuItem item) => _items.Remove(item);

        /// <summary>
        /// Returns an enumerator that iterates through the order's items.
        /// </summary>
        /// <returns>An enumerator for the collection.</returns>
        public IEnumerator<IMenuItem> GetEnumerator() => _items.GetEnumerator();

        /// <summary>
        /// Returns an enumerator that iterates through the order's items.
        /// </summary>
        /// <returns>An enumerator for the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
