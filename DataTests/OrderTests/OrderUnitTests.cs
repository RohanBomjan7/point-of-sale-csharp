namespace SubHero.DataTests
{
    /// <summary>
    /// A mock implementation of <see cref="IMenuItem"/> 
    /// used for testing the <see cref="Order"/> class without real menu items.
    /// </summary>
    internal class MockMenuItem : IMenuItem
    {
        /// <summary>
        /// Gets or sets the name of the mock item.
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
        /// Gets or sets the calories of the mock item.
        /// </summary>
        public uint Calories { get; set; }

        /// <summary>
        /// Gets or sets the preparation information for the mock item.
        /// </summary>
        public IEnumerable<string> PreparationInformation { get; set; } = Array.Empty<string>();
    }

    /// <summary>
    /// Unit tests for the <see cref="Order"/> class,
    /// verifying collection behavior, subtotal, tax, and total calculations.
    /// </summary>
    public class OrderUnitTests
    {
        /// <summary>
        /// Ensures that a newly created <see cref="Order"/> 
        /// starts empty with zero subtotal, tax, and total.
        /// </summary>
        /// <returns>
        /// The test passes if the order has no items and all monetary values are 0.
        /// </returns>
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
        /// Verifies that <see cref="Order.Subtotal"/> correctly sums
        /// the prices of all added items.
        /// </summary>
        /// <returns>
        /// The test passes if the subtotal equals the sum of all item prices.
        /// </returns>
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
        /// are calculated correctly using the set tax rate.
        /// </summary>
        /// <returns>
        /// The test passes if tax and total are computed based on the subtotal and tax rate.
        /// </returns>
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
        /// Ensures that <see cref="Order"/> implements <see cref="ICollection{IMenuItem}"/>
        /// and behaves like a collection when adding items.
        /// </summary>
        /// <returns>
        /// The test passes if the order can be treated as an <see cref="ICollection{IMenuItem}"/>
        /// and contains the expected number of items after addition.
        /// </returns>
        [Fact]
        public void ImplementsICollection()
        {
            ICollection<IMenuItem> c = new Order();
            c.Add(new MockMenuItem { Price = 1m });
            Assert.Single(c);
        }
    }
}
