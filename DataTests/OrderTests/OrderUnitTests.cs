using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using SubHero.Data;
using Xunit;
using SubHero.DataTests.Helpers;
using TestFactories = SubHero.DataTests.Helpers.Factories;

namespace SubHero.DataTests.OrderTests
{
    /// <summary>
    /// Minimal fake of IMenuItem to exercise Order without real menu items.
    /// </summary>
    internal class MockMenuItem : IMenuItem
    {
        public string Name { get; set; } = "Mock";
        public string Description { get; set; } = "Mock Item";
        public decimal Price { get; set; }
        public uint Calories { get; set; }
        public IEnumerable<string> PreparationInformation { get; set; } = Array.Empty<string>();
    }

    public class OrderUnitTests
    {
        [Fact]
        public void NewOrderShouldBeEmpty()
        {
            var order = new Order();
            Assert.Equal(0, order.Count);
            Assert.Equal(0m, order.Subtotal);
            Assert.Equal(0m, order.Tax);
            Assert.Equal(0m, order.Total);
        }

        [Fact]
        public void SubtotalShouldReflectItemPrices()
        {
            var o = new Order();
            o.Add(new MockMenuItem { Price = 1.00m });
            o.Add(new MockMenuItem { Price = 2.50m });
            o.Add(new MockMenuItem { Price = 3.00m });
            Assert.Equal(6.50m, o.Subtotal);
        }

        [Fact]
        public void TaxAndTotalShouldUseTaxRate()
        {
            var o = new Order { TaxRate = 0.0915m };
            o.Add(new MockMenuItem { Price = 10.00m }); // tax 0.915 -> 0.92
            Assert.Equal(10.00m, o.Subtotal);
            Assert.Equal(0.92m, Math.Round(o.Tax, 2, MidpointRounding.AwayFromZero));
            Assert.Equal(10.92m, Math.Round(o.Total, 2, MidpointRounding.AwayFromZero));
        }

        [Fact]
        public void ImplementsICollection()
        {
            ICollection<IMenuItem> c = new Order();
            c.Add(new MockMenuItem { Price = 1m });
            Assert.Single(c);
        }

        [Fact]
        public void ShouldImplementINotifyPropertyChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(order);
        }

        [Fact]
        public void ShouldImplementINotifyCollectionChanged()
        {
            var order = new Order();
            Assert.IsAssignableFrom<INotifyCollectionChanged>(order);
        }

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

        [Fact]
        public void EachOrderShouldHaveUniqueNumber()
        {
            var o1 = new Order();
            var o2 = new Order();
            Assert.NotEqual(o1.Number, o2.Number);
        }

        [Fact]
        public void PlacedAtShouldNotChange()
        {
            var order = new Order();
            var first = order.PlacedAt;
            var second = order.PlacedAt;
            Assert.Equal(first, second);
        }

        [Fact]
        public void OrderNumberShouldBePositive()
        {
            Order o = new();
            Assert.True(o.Number >= 1);
        }

        [Fact]
        public void PlacedAtShouldBeStable()
        {
            var o = new Order();
            DateTime t1 = o.PlacedAt;
            DateTime t2 = o.PlacedAt;
            Assert.Equal(t1, t2);
        }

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
