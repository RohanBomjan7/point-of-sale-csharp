using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using SubHero.Data;
using Xunit;

namespace SubHero.DataTests
{
    /// <summary>
    /// Simple fake of <see cref="IMenuItem"/> for exercising <see cref="Order"/>
    /// logic without depending on real menu item classes.
    /// </summary>
    internal class MockMenuItem : IMenuItem
    {
        /// <summary>
        /// inheritdoc
        /// </summary>
        public string Name { get; set; } = "Mock";

        /// <summary>
        /// dea
        /// </summary>
        public string Description { get; set; } = "Mock Item";

        /// <summary>
        /// price
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// calories
        /// </summary>
        public uint Calories { get; set; }

        /// <summary>
        /// prepare
        /// </summary>
        public IEnumerable<string> PreparationInformation { get; set; } = Array.Empty<string>();
    }

    /// <summary>
    /// Unit tests for <see cref="Order"/> covering collection behavior,
    /// totals math, change notifications, and identity properties.
    /// </summary>
    public class OrderUnitTests
    {
        /// <summary>
        /// A new order contains no items and all money fields are zero.
        /// </summary>
        [Fact]
        public void NewOrderShouldBeEmpty()
        {
            var order = new Order();
            Assert.Equal(0, order.Count);
            Assert.Equal(0m, order.Subtotal);
            Assert.Equal(0m, order.Tax);
            Assert.Equal(0m, order.Total);
        }

        /// <summary>
        /// Subtotal equals the sum of all item prices.
        /// </summary>
        [Fact]
        public void SubtotalShouldReflectItemPrices()
        {
            var o = new Order();
            o.Add(new MockMenuItem { Price = 1.00m });
            o.Add(new MockMenuItem { Price = 2.50m });
            o.Add(new MockMenuItem { Price = 3.00m });
            Assert.Equal(6.50m, o.Subtotal);
        }

        /// <summary>
        /// Tax and Total use the configured TaxRate with currency rounding.
        /// </summary>
        [Fact]
        public void TaxAndTotalShouldUseTaxRate()
        {
            var o = new Order { TaxRate = 0.0915m };
            o.Add(new MockMenuItem { Price = 10.00m }); // tax 0.92, total 10.92
            Assert.Equal(10.00m, o.Subtotal);
            Assert.Equal(0.92m, o.Tax);
            Assert.Equal(10.92m, o.Total);
        }

        /// <summary>
        /// The order behaves as an <see cref="ICollection{T}"/>.
        /// </summary>
        [Fact]
        public void ImplementsICollection()
        {
            ICollection<IMenuItem> c = new Order();
            c.Add(new MockMenuItem { Price = 1m });
            Assert.Single(c);
        }

        /// <summary>
        /// Order implements <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void ShouldImplementINotifyPropertyChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(order);
        }

        /// <summary>
        /// Order implements <see cref="INotifyCollectionChanged"/>.
        /// </summary>
        [Fact]
        public void ShouldImplementINotifyCollectionChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyCollectionChanged>(order);
        }

        /// <summary>
        /// Changing TaxRate raises PropertyChanged for TaxRate, Tax, and Total.
        /// </summary>
        [Fact]
        public void ChangingTaxRateShouldNotifyOfPropertyChange()
        {
            var order = new Order();

            // Each assertion sets a different value so the setter actually changes.
            Assert.PropertyChanged(order, nameof(Order.TaxRate), () => order.TaxRate = 0.12m);
            Assert.PropertyChanged(order, nameof(Order.Tax), () => order.TaxRate = 0.13m);
            Assert.PropertyChanged(order, nameof(Order.Total), () => order.TaxRate = 0.14m);
        }

        /// <summary>
        /// Adding an item raises CollectionChanged with Action=Add.
        /// </summary>
        [Fact]
        public void AddingItemShouldInvokeCollectionChanged()
        {
            var order = new Order();

            bool invoked = false;
            NotifyCollectionChangedAction? action = null;
            order.CollectionChanged += (s, e) => { invoked = true; action = e.Action; };

            order.Add(new MockMenuItem { Price = 1.23m });

            Assert.True(invoked);
            Assert.Equal(NotifyCollectionChangedAction.Add, action);
        }

        /// <summary>
        /// Removing an item raises CollectionChanged with Action=Remove.
        /// </summary>
        [Fact]
        public void RemovingItemShouldInvokeCollectionChanged()
        {
            var order = new Order();
            var item = new MockMenuItem { Price = 2.00m };
            order.Add(item);

            bool invoked = false;
            NotifyCollectionChangedAction? action = null;
            order.CollectionChanged += (s, e) => { invoked = true; action = e.Action; };

            order.Remove(item);

            Assert.True(invoked);
            Assert.Equal(NotifyCollectionChangedAction.Remove, action);
        }

        /// <summary>
        /// Each Order instance receives a unique Number.
        /// </summary>
        [Fact]
        public void EachOrderShouldHaveUniqueNumber()
        {
            var o1 = new Order();
            var o2 = new Order();
            Assert.NotEqual(o1.Number, o2.Number);
        }

        /// <summary>
        /// PlacedAt is set once at construction and never changes.
        /// </summary>
        [Fact]
        public void PlacedAtShouldNotChange()
        {
            var order = new Order();
            var first = order.PlacedAt;
            var second = order.PlacedAt;
            Assert.Equal(first, second);
        }
    }
}
