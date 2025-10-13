namespace SubHero.DataTests.DrinkTests
{
    /// <summary>
    /// Unit tests for the <see cref="FountainDrink"/> class, 
    /// verifying interface compliance, price and calorie calculations, 
    /// and preparation information output.
    /// </summary>
    public class FountainDrinkUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="FountainDrink"/> can be assigned 
        /// to both <see cref="IMenuItem"/> and <see cref="Drink"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="FountainDrink"/> instance 
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var f = new FountainDrink();
            Assert.IsAssignableFrom<IMenuItem>(f);
            Assert.IsAssignableFrom<Drink>(f);
        }

        /// <summary>
        /// Verifies that the <see cref="FountainDrink.Price"/> and 
        /// <see cref="FountainDrink.Calories"/> properties return 
        /// correct values for given sizes and flavors.
        /// </summary>
        /// <param name="size">The size of the drink being tested.</param>
        /// <param name="flavor">The soda flavor being tested.</param>
        /// <param name="price">The expected price for the given size and flavor.</param>
        /// <param name="cals">The expected calories for the given size and flavor.</param>
        /// <returns>
        /// The test passes if the <see cref="Price"/> and <see cref="Calories"/> 
        /// values match the expected results.
        /// </returns>
        [Theory]
        [InlineData(SizeType.Small, FountainDrink.SodaType.Coke, 1.75, 16 * 12u)]
        [InlineData(SizeType.Medium, FountainDrink.SodaType.CokeZero, 2.00, 0u)]
        [InlineData(SizeType.Large, FountainDrink.SodaType.MountainDew, 2.50, 32 * 14u)]
        [InlineData(SizeType.Medium, FountainDrink.SodaType.DrPepper, 2.00, 20 * 13u)]
        public void PriceAndCalories(SizeType size, FountainDrink.SodaType flavor, decimal price, uint cals)
        {
            var f = new FountainDrink { Size = size, Flavor = flavor };
            Assert.Equal(price, f.Price);
            Assert.Equal(cals, f.Calories);
        }

        /// <summary>
        /// Ensures that <see cref="FountainDrink.PreparationInformation"/> 
        /// includes the size, flavor, and ice preference in its output.
        /// </summary>
        /// <returns>
        /// The test passes if the preparation information contains 
        /// the correct size, flavor name, and an ice preference string.
        /// </returns>
        [Fact]
        public void PrepShowsSizeFlavorAndIce()
        {
            var f = new FountainDrink { Size = SizeType.Small, Flavor = FountainDrink.SodaType.OrangeFanta, Ice = false };
            var pi = f.PreparationInformation.ToList();
            Assert.Contains("Small", pi);
            Assert.Contains("Orange Fanta", pi);
            Assert.Contains("Hold Ice", pi);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new FountainDrink();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
