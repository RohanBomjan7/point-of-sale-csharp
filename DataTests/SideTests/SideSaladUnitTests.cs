using System.ComponentModel;

namespace SubHero.DataTests.SideTests
{
    /// <summary>
    /// Unit tests for the <see cref="SideSalad"/> class,
    /// verifying interface compliance, default price, 
    /// and price changes when ingredients are toggled.
    /// </summary>
    public class SideSaladUnitTests
    {
        /// <summary>
        /// side salad property changed
        /// </summary>
        [Fact]
        public void SideSaladShouldImplementINotifyPropertyChanged()
        {
            var drink = new SideSalad();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(drink);
        }
        /// <summary>
        /// Ensures that <see cref="SideSalad"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Side"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="SideSalad"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var s = new SideSalad();
            Assert.IsAssignableFrom<IMenuItem>(s);
            Assert.IsAssignableFrom<Side>(s);
        }

        /// <summary>
        /// Verifies that a new <see cref="SideSalad"/> has the correct default price
        /// and that toggling avocado inclusion updates the price accordingly.
        /// </summary>
        /// <returns>
        /// The test passes if the default price is correct,
        /// adding avocado increases the price, 
        /// and removing avocado returns it to the default.
        /// </returns>
        [Fact]
        public void DefaultPriceAndSomeToggles()
        {
            var s = new SideSalad();
            Assert.Equal(4.99m, s.Price); // avocado not included by default
            s.Ingredients[IngredientType.Avocado].Included = true;
            Assert.Equal(5.99m, s.Price);
            s.Ingredients[IngredientType.Avocado].Included = false;
            Assert.Equal(4.99m, s.Price);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new SideSalad();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
