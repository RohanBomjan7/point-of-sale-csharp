namespace SubHero.DataTests.DrinkTests
{
    /// <summary>
    /// Unit tests for the <see cref="Lemonade"/> class,
    /// verifying interface compliance, default values,
    /// price and calorie calculations, and preparation information.
    /// </summary>
    public class LemonadeUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="Lemonade"/> can be assigned 
        /// to both <see cref="IMenuItem"/> and <see cref="Drink"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="Lemonade"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void AssignableToIMenuItemAndDrink()
        {
            var x = new Lemonade();
            Assert.IsAssignableFrom<IMenuItem>(x);
            Assert.IsAssignableFrom<Drink>(x);
        }

        /// <summary>
        /// Ensures that a new <see cref="Lemonade"/> defaults to 
        /// medium size, classic flavor, and ice included.
        /// Also verifies default price and calories.
        /// </summary>
        /// <returns>
        /// The test passes if defaults match the expected
        /// size, flavor, ice setting, price, and calories.
        /// </returns>
        [Fact]
        public void DefaultsAreMediumClassicWithIce()
        {
            var x = new Lemonade();
            Assert.Equal(SizeType.Medium, x.Size);
            Assert.True(x.Ice);
            Assert.False(x.Strawberry);

            // Lemonade defaults: classic medium = $3.00, 160 calories
            Assert.Equal(3.00m, x.Price);
            Assert.Equal((uint)160, x.Calories);
        }

        /// <summary>
        /// Verifies that <see cref="Lemonade.Price"/> and 
        /// <see cref="Lemonade.Calories"/> vary correctly 
        /// according to size and strawberry flavor option.
        /// </summary>
        /// <param name="size">The size of the lemonade.</param>
        /// <param name="strawberry">Whether strawberry flavor is added.</param>
        /// <param name="price">The expected price.</param>
        /// <param name="calories">The expected calorie count.</param>
        /// <returns>
        /// The test passes if the computed price and calories 
        /// match the expected values for the given inputs.
        /// </returns>
        [Theory]
        [InlineData(SizeType.Small, false, 2.75, 128u)]  // 16/20 of 160 = 128
        [InlineData(SizeType.Medium, false, 3.00, 160u)]
        [InlineData(SizeType.Large, false, 3.50, 256u)]  // 32/20 of 160 = 256
        [InlineData(SizeType.Small, true, 3.25, 160u)]   // 16/20 of 200 = 160
        [InlineData(SizeType.Medium, true, 3.50, 200u)]
        [InlineData(SizeType.Large, true, 4.00, 320u)]   // 32/20 of 200 = 320
        public void PriceAndCaloriesFollowSizeAndFlavor(SizeType size, bool strawberry, double price, uint calories)
        {
            var x = new Lemonade { Size = size, Strawberry = strawberry, Ice = true };
            Assert.Equal((decimal)price, x.Price); // cast double -> decimal
            Assert.Equal(calories, x.Calories);
        }

        /// <summary>
        /// Verifies that <see cref="Lemonade.PreparationInformation"/>
        /// lists the correct size and indicates "Add Strawberry"
        /// when the strawberry flavor is selected.
        /// </summary>
        /// <param name="size">The lemonade size.</param>
        /// <param name="strawberry">Whether strawberry flavor is added.</param>
        /// <param name="expected">The expected preparation information list.</param>
        /// <returns>
        /// The test passes if the preparation information contains
        /// the correct size and flavor notes.
        /// </returns>
        [Theory]
        [InlineData(SizeType.Small, false, new[] { "Small" })]
        [InlineData(SizeType.Medium, false, new[] { "Medium" })]
        [InlineData(SizeType.Large, true, new[] { "Large", "Add Strawberry" })]
        public void PreparationInformationListsSizeAndStrawberry(SizeType size, bool strawberry, string[] expected)
        {
            var x = new Lemonade { Size = size, Strawberry = strawberry, Ice = true };
            Assert.Equal(expected, x.PreparationInformation);
        }

        /// <summary>
        /// Ensures that <see cref="Lemonade.PreparationInformation"/>
        /// includes "Hold Ice" when <see cref="Lemonade.Ice"/> is false.
        /// </summary>
        /// <returns>
        /// The test passes if "Hold Ice" is included in the preparation information.
        /// </returns>
        [Fact]
        public void PreparationInformationIncludesHoldIceWhenExcluded()
        {
            var x = new Lemonade { Size = SizeType.Medium, Strawberry = false, Ice = false };
            Assert.Equal(new[] { "Medium", "Hold Ice" }, x.PreparationInformation);
        }

        /// <summary>
        /// Drinks/LemonadeUnitTests
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Lemonade();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
