using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading;

namespace SubHero.Data
{
    /// <summary>
    /// Represents a customer order containing multiple menu items and
    /// supports WPF data binding via property/collection change events.
    /// </summary>
    public class Order : ICollection<IMenuItem>, INotifyPropertyChanged, INotifyCollectionChanged
    {
        /// <summary>
        /// starting point for unique order numbers
        /// </summary>
        private static int _lastNumber = 0; 
        /// <summary>
        /// Imenu
        /// </summary>
        private readonly List<IMenuItem> _items = new();

        /// <summary>Unique order number (set once in constructor).</summary>
        public int Number { get; }

        /// <summary>When the order was started (set once in constructor).</summary>
        public DateTime PlacedAt { get; }
        /// <summary>
        /// manhattan tx rate
        /// </summary>

        private decimal _taxRate = 0.0915m;

        /// <summary>Sales tax rate (default 9.15%).</summary>
        public decimal TaxRate
        {
            get => _taxRate;
            set
            {
                if (_taxRate == value) return;
                _taxRate = value;
                OnPropertyChanged(nameof(TaxRate));
                // Dependent values:
                OnPropertyChanged(nameof(Tax));
                OnPropertyChanged(nameof(Total));
            }
        }

        /// <summary>Sum of item prices.</summary>
        public decimal Subtotal
        {
            get
            {
                decimal sum = 0m;
                foreach (var i in _items) sum += i?.Price ?? 0m;
                return sum;
            }
        }

        /// <summary>Tax = Subtotal * TaxRate (rounded to cents).</summary>
        public decimal Tax => decimal.Round(Subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);

        /// <summary>Total = Subtotal + Tax.</summary>
        public decimal Total => Subtotal + Tax;

        /// <summary>How many items.</summary>
        public int Count => _items.Count;

        /// <summary>Not read-only.</summary>
        public bool IsReadOnly => false;

        public event PropertyChangedEventHandler? PropertyChanged;
        public event NotifyCollectionChangedEventHandler? CollectionChanged;

        public Order()
        {
            Number = Interlocked.Increment(ref _lastNumber);
            PlacedAt = DateTime.Now;
        }
        /// <summary>
        /// wpf
        /// </summary>
        /// <param name="item">i</param>
        /// <exception cref="ArgumentNullException">s</exception>
        public void Add(IMenuItem item)
        {
            if (item is null) throw new ArgumentNullException(nameof(item));

            _items.Add(item);
            int index = _items.Count - 1;

            CollectionChanged?.Invoke(
                this,
                new NotifyCollectionChangedEventArgs(
                    NotifyCollectionChangedAction.Add, item, index));

            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Count));
        }
        /// <summary>
        /// Find the position *before* removing
        /// </summary>
        /// <param name="item">pa</param>
        /// <returns>r</returns>
        public bool Remove(IMenuItem item)
        {
            int index = _items.IndexOf(item);
            if (index < 0) return false;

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
        /// clear
        /// </summary>
        public void Clear()
        {
            _items.Clear();
            CollectionChanged?.Invoke(this,
                new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Count));
        }
        /// <summary>
        /// contains
        /// </summary>
        /// <param name="item">i</param>
        /// <returns>s</returns>
        public bool Contains(IMenuItem item) => _items.Contains(item);
        /// <summary>
        /// copyto
        /// </summary>
        /// <param name="array">a</param>
        /// <param name="arrayIndex">s</param>
        public void CopyTo(IMenuItem[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);
        /// <summary>
        /// getenu
        /// </summary>
        /// <returns>a</returns>
        public IEnumerator<IMenuItem> GetEnumerator() => _items.GetEnumerator();
        /// <summary>
        /// getenu
        /// </summary>
        /// <returns>e</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        /// <summary>
        /// Helper to raise PropertyChanged.
        /// </summary>
        /// <param name="name">on</param>
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
