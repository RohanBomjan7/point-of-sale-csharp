namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="ItalianSub"/> class,
    /// verifying interface compliance and default property values.
    /// </summary>
    public class ItalianSubUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="ItalianSub"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if an <see cref="ItalianSub"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var e = new ItalianSub();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Ensures that a new <see cref="ItalianSub"/> has correct default values:
        /// - Bread type
        /// - Size
        /// - Price
        /// </summary>
        /// <returns>
        /// The test passes if the default bread, size, and price
        /// match the expected values.
        /// </returns>
        [Fact]
        public void DefaultBreadSizeAndPrice()
        {
            var e = new ItalianSub();
            Assert.Equal(BreadType.Hoagie, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);
            Assert.Equal(10.99m, e.Price);
        }
        /// <summary>
        /// tostring
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new ItalianSub();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
