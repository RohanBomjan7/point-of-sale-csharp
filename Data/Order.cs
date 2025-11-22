using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a customer order containing multiple menu items and
    /// supports WPF data binding via property and collection change events.
    /// </summary>
    public class Order : ICollection<IMenuItem>, INotifyPropertyChanged, INotifyCollectionChanged
    {
        /// <summary>
        /// The last order number that was assigned.
        /// Used to generate unique sequential order numbers.
        /// </summary>
        private static int _lastNumber = 0;

        /// <summary>
        /// The internal list of items in this order.
        /// </summary>
        private readonly List<IMenuItem> _items = new();

        /// <summary>
        /// Exposes a read-only view of the items in the order.
        /// </summary>
        public IReadOnlyList<IMenuItem> Items => _items;

        /// <summary>
        /// Gets the unique order number assigned to this order.
        /// </summary>
        public uint Number { get; }

        /// <summary>
        /// Gets the date and time when this order was created.
        /// </summary>
        public DateTime PlacedAt { get; }

        /// <summary>
        /// Backing field for the <see cref="TaxRate"/> property.
        /// Defaults to Manhattan, KS tax rate of 9.15%.
        /// </summary>
        private decimal _taxRate = 0.0915m;

        /// <summary>
        /// Gets or sets the sales tax rate applied to this order.
        /// Changing the tax rate will also notify that <see cref="Tax"/>
        /// and <see cref="Total"/> have changed.
        /// </summary>
        public decimal TaxRate
        {
            get => _taxRate;
            set
            {
                if (_taxRate == value) return;
                _taxRate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Tax));
                OnPropertyChanged(nameof(Total));
            }
        }

        /// <summary>
        /// Gets the sum of the prices of all items in the order.
        /// </summary>
        public decimal Subtotal
        {
            get
            {
                decimal sum = 0m;
                foreach (var item in _items)
                {
                    sum += item?.Price ?? 0m;
                }

                return sum;
            }
        }

        /// <summary>
        /// Gets the tax for this order, calculated as
        /// <c>Subtotal * TaxRate</c>, rounded to cents using
        /// <see cref="MidpointRounding.AwayFromZero"/>.
        /// </summary>
        public decimal Tax =>
            decimal.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Gets the total cost for this order, including tax.
        /// </summary>
        public decimal Total => Subtotal + Tax;

        /// <summary>
        /// Gets the number of items in the order.
        /// </summary>
        public int Count => _items.Count;

        /// <summary>
        /// Always false; this collection is mutable.
        /// </summary>
        public bool IsReadOnly => false;

        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <inheritdoc/>
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="Order"/> class
        /// with an automatically assigned order number.
        /// </summary>
        public Order() : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Order"/> class,
        /// optionally using a specified order number.
        /// </summary>
        /// <param name="number">
        /// The order number to use, or <c>null</c> to auto-assign the next number.
        /// </param>
        public Order(int? number)
        {
            Number = (uint)(number ?? Interlocked.Increment(ref _lastNumber));
            PlacedAt = DateTime.Now;
        }

        /// <summary>
        /// Handles <see cref="INotifyPropertyChanged.PropertyChanged"/> events
        /// from items inside the order so that Subtotal, Tax, and Total
        /// stay in sync when menu items are modified.
        /// </summary>
        /// <param name="sender">The item that changed.</param>
        /// <param name="e">The property change event args.</param>
        private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(IMenuItem.Price)
                or nameof(IMenuItem.Calories)
                or nameof(IMenuItem.PreparationInformation)
                || string.IsNullOrEmpty(e.PropertyName))
            {
                OnPropertyChanged(nameof(Subtotal));
                OnPropertyChanged(nameof(Tax));
                OnPropertyChanged(nameof(Total));
                OnPropertyChanged(nameof(Count));

                // Trigger a reset so any list controls redraw item text / details.
                CollectionChanged?.Invoke(
                    this,
                    new NotifyCollectionChangedEventArgs(
                        NotifyCollectionChangedAction.Reset));
            }
        }

        /// <summary>
        /// Adds a new item to the order and subscribes to its property changes
        /// if it supports <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        /// <param name="item">The menu item to add.</param>
        /// <exception cref="ArgumentNullException">
        /// Thrown if <paramref name="item"/> is <c>null</c>.
        /// </exception>
        public void Add(IMenuItem item)
        {
            if (item is null) throw new ArgumentNullException(nameof(item));

            if (item is INotifyPropertyChanged npc)
            {
                npc.PropertyChanged += Item_PropertyChanged;
            }

            _items.Add(item);

            CollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add, item, _items.Count - 1));

            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Count));
        }

        /// <summary>
        /// Removes the specified item from the order, if present, and
        /// unsubscribes from its property change notifications.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        /// <returns><c>true</c> if the item was removed; otherwise <c>false</c>.</returns>
        public bool Remove(IMenuItem item)
        {
            int index = _items.IndexOf(item);
            if (index < 0) return false;

            if (item is INotifyPropertyChanged npc)
            {
                npc.PropertyChanged -= Item_PropertyChanged;
            }

            _items.RemoveAt(index);

            CollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Remove, item, index));

            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Count));

            return true;
        }

        /// <summary>
        /// Removes all items from the order and unsubscribes from their events.
        /// </summary>
        public void Clear()
        {
            foreach (var it in _items.OfType<INotifyPropertyChanged>())
            {
                it.PropertyChanged -= Item_PropertyChanged;
            }

            _items.Clear();

            CollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Reset));

            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Count));
        }

        /// <summary>
        /// Determines whether the specified item is present in the order.
        /// </summary>
        /// <param name="item">The item to check for.</param>
        /// <returns>
        /// <c>true</c> if the item is in the order; otherwise <c>false</c>.
        /// </returns>
        public bool Contains(IMenuItem item) => _items.Contains(item);

        /// <summary>
        /// Copies the items in the order into the provided array.
        /// </summary>
        /// <param name="array">The target array.</param>
        /// <param name="arrayIndex">The starting index in the array.</param>
        public void CopyTo(IMenuItem[] array, int arrayIndex) =>
            _items.CopyTo(array, arrayIndex);

        /// <summary>
        /// Returns an enumerator that iterates through the items in the order.
        /// </summary>
        /// <returns>a</returns>
        public IEnumerator<IMenuItem> GetEnumerator() => _items.GetEnumerator();

        /// <summary>
        ///  Returns a non-generic enumerator for the items in the order.
        /// </summary>
        /// <returns>a</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">
        /// The name of the property that changed. Automatically supplied when omitted.
        /// </param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
