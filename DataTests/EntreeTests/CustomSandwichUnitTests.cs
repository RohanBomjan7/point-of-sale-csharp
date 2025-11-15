namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="CustomSandwich"/> class,
    /// verifying interface compliance and default property values.
    /// </summary>
    public class CustomSandwichUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="CustomSandwich"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="CustomSandwich"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var c = new CustomSandwich();
            Assert.IsAssignableFrom<IMenuItem>(c);
            Assert.IsAssignableFrom<Entree>(c);
        }

        /// <summary>
        /// Ensures that a new <see cref="CustomSandwich"/> has correct default values:
        /// - Name
        /// - Bread type
        /// - Size
        /// - Price
        /// </summary>
        /// <returns>
        /// The test passes if all default property values match expectations.
        /// </returns>
        [Fact]
        public void Defaults()
        {
            var c = new CustomSandwich();
            Assert.Equal("Custom Sandwich", c.Name);
            Assert.Equal(BreadType.Wheat, c.Bread);
            Assert.Equal(SizeType.Medium, c.Size);
            Assert.Equal(5.99m, c.Price);
        }
        /// <summary>
        /// tostring
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new CustomSandwich();
            Assert.Equal(x.Name, x.ToString());
        }

        [Fact]
        public void Debug_CustomLargeHoagie_TurkeyHamBaconRanchOlives()
        {
            var c = new CustomSandwich();
            c.Bread = BreadType.Hoagie;
            c.Size = SizeType.Large;

            // turn ON whatever that required test turns on:
            c.AddIngredient(IngredientType.Turkey, true);
            c.AddIngredient(IngredientType.Ham, true);
            c.AddIngredient(IngredientType.Bacon, true);
            c.AddIngredient(IngredientType.RanchDressing, true);
            c.AddIngredient(IngredientType.KalamataOlives, true);

            var beforeSize = c.DebugTotalCaloriesBeforeSize();
            var afterSize = c.Calories;
        }

    }
}
