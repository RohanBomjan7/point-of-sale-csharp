using System.ComponentModel;

namespace SubHero.DataTests.SideTests
{
    /// <summary>
    /// Unit tests for the <see cref="Apple"/> class,
    /// verifying interface compliance, default values,
    /// and sliced behavior.
    /// </summary>
    public class AppleUnitTests
    {
        /// <summary>
        /// apple property changed
        /// </summary>
        [Fact]
        public void AppleShouldImplementINotifyPropertyChanged()
        {
            var drink = new Apple();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(drink);
        }
        /// <summary>
        /// Ensures that <see cref="Apple"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Side"/>.
        /// </summary>
        /// <returns>
        /// The test passes if an <see cref="Apple"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var a = new Apple();
            Assert.IsAssignableFrom<IMenuItem>(a);
            Assert.IsAssignableFrom<Side>(a);
        }

        /// <summary>
        /// Ensures that a new <see cref="Apple"/> has correct default values:
        /// - Not sliced
        /// - Price
        /// - Calories
        /// - Empty preparation information
        /// </summary>
        /// <returns>
        /// The test passes if all default property values match expectations.
        /// </returns>
        [Fact]
        public void Defaults()
        {
            var a = new Apple();
            Assert.False(a.Sliced);
            Assert.Equal(1.25m, a.Price);
            Assert.Equal((uint)100, a.Calories);
            Assert.Empty(a.PreparationInformation);
        }

        /// <summary>
        /// Verifies that setting <see cref="Apple.Sliced"/> to true:
        /// - Increases the price
        /// - Adds "Sliced" to the preparation information
        /// </summary>
        /// <returns>
        /// The test passes if the price and preparation information
        /// reflect the sliced state correctly.
        /// </returns>
        [Fact]
        public void SlicedChangesPriceAndPrep()
        {
            var a = new Apple { Sliced = true };
            Assert.Equal(1.75m, a.Price);
            Assert.Contains("Sliced", a.PreparationInformation.ToList());
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Apple();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
