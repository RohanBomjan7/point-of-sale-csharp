namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="CaliforniaClubWrap"/> class,
    /// verifying interface compliance, default values, and size restrictions.
    /// </summary>
    public class CaliforniaClubWrapUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="CaliforniaClubWrap"/> can be assigned 
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="CaliforniaClubWrap"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var e = new CaliforniaClubWrap();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Ensures that a new <see cref="CaliforniaClubWrap"/> defaults to 
        /// wrap bread type, medium size, and the correct price.
        /// </summary>
        /// <returns>
        /// The test passes if the bread, size, and price match expected default values.
        /// </returns>
        [Fact]
        public void DefaultsAreWrapMediumAndPrice()
        {
            var e = new CaliforniaClubWrap();
            Assert.Equal(BreadType.Wrap, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);
            Assert.Equal(9.49m, e.Price);
        }

        /// <summary>
        /// Ensures that when the size of a <see cref="CaliforniaClubWrap"/> is set 
        /// to an invalid option (e.g., <see cref="SizeType.Large"/>), 
        /// it automatically reverts to <see cref="SizeType.Medium"/>.
        /// </summary>
        /// <returns>
        /// The test passes if the size property remains medium when set to an invalid size.
        /// </returns>
        [Fact]
        public void WrapForcesMedium()
        {
            var e = new CaliforniaClubWrap();
            e.Size = SizeType.Large;     // invalid for wrap
            Assert.Equal(SizeType.Medium, e.Size);
        }
        /// <summary>
        /// tostring
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new CaliforniaClubWrap();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
