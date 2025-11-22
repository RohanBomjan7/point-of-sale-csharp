using System.ComponentModel;

namespace SubHero.DataTests.DrinkTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="Lemonade"/> drink class.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>Interface compliance (<see cref="INotifyPropertyChanged"/>)</description></item>
    ///   <item><description>Default values for size, flavor, ice, price, and calories</description></item>
    ///   <item><description>Price and calorie scaling based on size and flavor</description></item>
    ///   <item><description>Correct property change notifications</description></item>
    ///   <item><description>Correct preparation information output</description></item>
    ///   <item><description>Basic behavior such as <see cref="Lemonade.ToString"/></description></item>
    /// </list>
    /// </summary>
    public class LemonadeUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="Lemonade"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void LemonadeShouldImplementINotifyPropertyChanged()
        {
            var lemon = new Lemonade();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(lemon);
        }

        /// <summary>
        /// Ensures that a <see cref="Lemonade"/> instance is assignable
        /// to both <see cref="IMenuItem"/> and <see cref="Drink"/>.
        /// </summary>
        [Fact]
        public void AssignableToIMenuItemAndDrink()
        {
            var x = new Lemonade();
            Assert.IsAssignableFrom<IMenuItem>(x);
            Assert.IsAssignableFrom<Drink>(x);
        }

        /// <summary>
        /// Verifies that a newly constructed <see cref="Lemonade"/> defaults to:
        /// <list type="bullet">
        ///   <item><description>Size = Medium</description></item>
        ///   <item><description>Flavor = Classic</description></item>
        ///   <item><description>Ice = included</description></item>
        ///   <item><description>Price = $3.00</description></item>
        ///   <item><description>Calories = 160</description></item>
        /// </list>
        /// </summary>
        [Fact]
        public void DefaultsAreMediumClassicWithIce()
        {
            var x = new Lemonade();

            Assert.Equal(SizeType.Medium, x.Size);
            Assert.True(x.Ice);
            Assert.False(x.Strawberry);

            Assert.Equal(3.00m, x.Price);
            Assert.Equal((uint)160, x.Calories);
        }

        /// <summary>
        /// Ensures that <see cref="Lemonade.Price"/> and
        /// <see cref="Lemonade.Calories"/> vary correctly
        /// based on drink size and whether it is strawberry flavored.
        /// </summary>
        /// <param name="size">The drink size to test.</param>
        /// <param name="strawberry">Whether strawberry flavor is selected.</param>
        /// <param name="price">Expected price.</param>
        /// <param name="calories">Expected calorie count.</param>
        [Theory]
        [InlineData(SizeType.Small, false, 2.75, 128u)]
        [InlineData(SizeType.Medium, false, 3.00, 160u)]
        [InlineData(SizeType.Large, false, 3.50, 256u)]
        [InlineData(SizeType.Small, true, 3.25, 160u)]
        [InlineData(SizeType.Medium, true, 3.50, 200u)]
        [InlineData(SizeType.Large, true, 4.00, 320u)]
        public void PriceAndCaloriesFollowSizeAndFlavor(SizeType size, bool strawberry, double price, uint calories)
        {
            var x = new Lemonade { Size = size, Strawberry = strawberry, Ice = true };

            Assert.Equal((decimal)price, x.Price);
            Assert.Equal(calories, x.Calories);
        }

        /// <summary>
        /// Ensures that changing <see cref="Lemonade.Size"/>
        /// triggers the correct property change notifications.
        /// Properties tested: <c>DrinkSize</c>, <c>Price</c>, <c>Calories</c>.
        /// </summary>
        /// <param name="size">The size being tested.</param>
        /// <param name="propertyName">Expected property name to change.</param>
        [Theory]
        [InlineData(SizeType.Small, "DrinkSize")]
        [InlineData(SizeType.Medium, "DrinkSize")]
        [InlineData(SizeType.Large, "DrinkSize")]
        [InlineData(SizeType.Small, "Price")]
        [InlineData(SizeType.Medium, "Price")]
        [InlineData(SizeType.Large, "Price")]
        [InlineData(SizeType.Small, "Calories")]
        [InlineData(SizeType.Medium, "Calories")]
        [InlineData(SizeType.Large, "Calories")]
        public void ChangingSizeShouldNotifyLemonadeProperties(SizeType size, string propertyName)
        {
            var drink = new Lemonade();
            Assert.PropertyChanged(drink, propertyName, () =>
            {
                drink.Size = size;
            });
        }

        /// <summary>
        /// property changed
        /// </summary>
        /// <param name="size">s</param>
        /// <param name="strawberry">s</param>
        /// <param name="expected">e</param>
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
        /// Verifies that "Hold Ice" is included in
        /// <see cref="Lemonade.PreparationInformation"/> when
        /// <see cref="Lemonade.Ice"/> is set to <c>false</c>.
        /// </summary>
        [Fact]
        public void PreparationInformationIncludesHoldIceWhenExcluded()
        {
            var x = new Lemonade { Size = SizeType.Medium, Strawberry = false, Ice = false };
            Assert.Equal(new[] { "Medium", "Hold Ice" }, x.PreparationInformation);
        }

        /// <summary>
        /// Ensures that <see cref="Lemonade.ToString"/> returns
        /// the same value as <see cref="Lemonade.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Lemonade();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
