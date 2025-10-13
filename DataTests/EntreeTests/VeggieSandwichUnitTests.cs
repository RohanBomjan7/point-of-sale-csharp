namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="VeggieSandwich"/> class,
    /// verifying interface compliance and default property values.
    /// </summary>
    public class VeggieSandwichUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="VeggieSandwich"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="VeggieSandwich"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var e = new VeggieSandwich();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Ensures that a new <see cref="VeggieSandwich"/> has correct default values:
        /// - Bread type
        /// - Price
        /// </summary>
        /// <returns>
        /// The test passes if the default bread and price
        /// match the expected values.
        /// </returns>
        [Fact]
        public void DefaultBreadIsSourdoughAndPrice()
        {
            var e = new VeggieSandwich();
            Assert.Equal(BreadType.Sourdough, e.Bread);
            Assert.Equal(7.99m, e.Price);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new VeggieSandwich();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
