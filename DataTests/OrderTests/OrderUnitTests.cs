using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Threading.Tasks;
using SubHero.Data;
using Xunit;
using SubHero.DataTests.Helpers;
using TestFactories = SubHero.DataTests.Helpers.Factories;

namespace SubHero.DataTests.OrderTests
{
    /// <summary>
    /// Minimal fake implementation of <see cref="IMenuItem"/> used to test
    /// <see cref="Order"/> behavior without requiring real menu item classes.
    /// </summary>
    public class MockMenuItem : IMenuItem
    {
        /// <summary>
        /// order property changed
        /// </summary>
        [Fact]
        public void OrderShouldImplementINotifyPropertyChanged()
        {
            var ord = new Order();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(ord);
        }
        /// <summary>
        /// Gets or sets the display name of the mock item.
        /// </summary>
        public string Name { get; set; } = "Mock";

        /// <summary>
        /// Gets or sets the description of the mock item.
        /// </summary>
        public string Description { get; set; } = "Mock Item";

        /// <summary>
        /// Gets or sets the price of the mock item.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Gets or sets the calories for the mock item.
        /// </summary>
        public uint Calories { get; set; }

        /// <summary>
        /// Gets or sets the preparation information for the mock item.
        /// </summary>
        public IEnumerable<string> PreparationInformation { get; set; } = Array.Empty<string>();
    }

    /// <summary>
    /// Unit tests that verify the behavior of the <see cref="Order"/> class,
    /// including totals, notifications, and collection semantics.
    /// </summary>
    public class OrderUnitTests
    {
        /// <summary>
        /// Ensures that a newly constructed <see cref="Order"/> has no items
        /// and that all monetary totals are zero.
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
        /// Verifies that <see cref="Order.Subtotal"/> reflects the sum of item prices.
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
        /// Verifies that <see cref="Order.Tax"/> and <see cref="Order.Total"/>
        /// respect the configured tax rate.
        /// </summary>
        [Fact]
        public void TaxAndTotalShouldUseTaxRate()
        {
            var o = new Order { TaxRate = 0.0915m };
            o.Add(new MockMenuItem { Price = 10.00m });
            Assert.Equal(10.00m, o.Subtotal);
            Assert.Equal(0.92m, Math.Round(o.Tax, 2, MidpointRounding.AwayFromZero));
            Assert.Equal(10.92m, Math.Round(o.Total, 2, MidpointRounding.AwayFromZero));
        }

        /// <summary>
        /// Confirms that <see cref="Order"/> can be treated as an
        /// <see cref="ICollection{T}"/> of <see cref="IMenuItem"/>.
        /// </summary>
        [Fact]
        public void ImplementsICollection()
        {
            ICollection<IMenuItem> c = new Order();
            c.Add(new MockMenuItem { Price = 1m });
            Assert.Single(c);
        }

        /// <summary>
        /// Ensures that <see cref="Order"/> implements <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void ShouldImplementINotifyPropertyChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(order);
        }

        /// <summary>
        /// Ensures that <see cref="Order"/> implements <see cref="INotifyCollectionChanged"/>.
        /// </summary>
        [Fact]
        public void ShouldImplementINotifyCollectionChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyCollectionChanged>(order);
        }

        /// <summary>
        /// changing
        /// </summary>
        /// <returns>ah</returns>
        [Fact]
        public async Task ChangingTaxRateShouldNotifyOfPropertyChange()
        {
            var order = new Order();

            await Assert.PropertyChangedAsync(order, nameof(Order.TaxRate),
                () => { order.TaxRate = 0.12m; return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(order, nameof(Order.Tax),
                () => { order.TaxRate = 0.13m; return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(order, nameof(Order.Total),
                () => { order.TaxRate = 0.14m; return Task.CompletedTask; });
        }

        /// <summary>
        /// Ensures that adding an item raises a collection changed event
        /// with <see cref="NotifyCollectionChangedAction.Add"/>.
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
        /// Ensures that removing an item raises a collection changed event
        /// with <see cref="NotifyCollectionChangedAction.Remove"/>.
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
        /// Verifies that each new <see cref="Order"/> instance receives
        /// a unique order number.
        /// </summary>
        [Fact]
        public void EachOrderShouldHaveUniqueNumber()
        {
            var o1 = new Order();
            var o2 = new Order();
            Assert.NotEqual(o1.Number, o2.Number);
        }

        /// <summary>
        /// Confirms that <see cref="Order.PlacedAt"/> does not change over time.
        /// </summary>
        [Fact]
        public void PlacedAtShouldNotChange()
        {
            var order = new Order();
            var first = order.PlacedAt;
            var second = order.PlacedAt;
            Assert.Equal(first, second);
        }

        /// <summary>
        /// Ensures that an order number is always a positive integer.
        /// </summary>
        [Fact]
        public void OrderNumberShouldBePositive()
        {
            Order o = new();
            Assert.True(o.Number >= 1);
        }

        /// <summary>
        /// Additional check that <see cref="Order.PlacedAt"/> remains stable
        /// across multiple accesses.
        /// </summary>
        [Fact]
        public void PlacedAtShouldBeStable()
        {
            var o = new Order();
            DateTime t1 = o.PlacedAt;
            DateTime t2 = o.PlacedAt;
            Assert.Equal(t1, t2);
        }

        /// <summary>
        /// change
        /// </summary>
        /// <returns>re</returns>
        [Fact]
        public async Task ChangingTaxRateNotifiesTaxAndTotal_Again()
        {
            var o = new Order();

            await Assert.PropertyChangedAsync(o, nameof(Order.TaxRate),
                () => { o.TaxRate = 0.0825m; return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Tax),
                () => { o.TaxRate = 0.09m; return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Total),
                () => { o.TaxRate = 0.10m; return Task.CompletedTask; });
        }

        /// <summary>
        /// add
        /// </summary>
        /// <returns>ite</returns>
        [Fact]
        public async Task AddingItemNotifiesTotals()
        {
            var o = new Order();

            await Assert.PropertyChangedAsync(o, nameof(Order.Subtotal),
                () => { o.Add(TestFactories.MakeSmallClubOnWheat()); return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Tax),
                () => { o.Add(TestFactories.MakeCookies(2)); return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Total),
                () => { o.Add(TestFactories.MakeFountainDrinkLargeNoIce()); return Task.CompletedTask; });
        }

        /// <summary>
        /// Ensures that removing an item raises property change notifications
        /// for Subtotal, Tax, and Total.
        /// </summary>
        [Fact]
        public void RemovingItemNotifiesTotals()
        {
            var o = new Order();
            var item = Helpers.Factories.MakeCookies(2);
            o.Add(item);

            var notified = new HashSet<string>();
            o.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName != null)
                    notified.Add(e.PropertyName);
            };

            o.Remove(item);

            Assert.Contains(nameof(Order.Subtotal), notified);
            Assert.Contains(nameof(Order.Tax), notified);
            Assert.Contains(nameof(Order.Total), notified);
        }

        /// <summary>
        /// clearing
        /// </summary>
        /// <returns>re</returns>
        [Fact]
        public async Task ClearingOrderNotifiesTotals()
        {
            var o = new Order();
            o.Add(TestFactories.MakeCookies(5));
            o.Add(TestFactories.MakeCustomWrap());

            await Assert.PropertyChangedAsync(o, nameof(Order.Subtotal),
                () => { o.Clear(); return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Tax),
                () => { o.Clear(); return Task.CompletedTask; });

            await Assert.PropertyChangedAsync(o, nameof(Order.Total),
                () => { o.Clear(); return Task.CompletedTask; });
        }
    }
}
