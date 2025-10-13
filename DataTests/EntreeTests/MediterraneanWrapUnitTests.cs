namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="MediterraneanWrap"/> class,
    /// verifying interface compliance, default values, and avocado pricing behavior.
    /// </summary>
    public class MediterraneanWrapUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="MediterraneanWrap"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="MediterraneanWrap"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var e = new MediterraneanWrap();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Ensures that a new <see cref="MediterraneanWrap"/> has correct default values:
        /// - Bread type
        /// - Price
        /// Also verifies that including avocado increases the price by $1.
        /// </summary>
        /// <returns>
        /// The test passes if the default bread and price match expectations,
        /// and if including avocado increases the price correctly.
        /// </returns>
        [Fact]
        public void DefaultsAndAvocadoPrice()
        {
            var e = new MediterraneanWrap();
            Assert.Equal(BreadType.Wrap, e.Bread);
            Assert.Equal(7.99m, e.Price);
            e.Ingredients[IngredientType.Avocado].Included = true;          // +$1 on medium
            Assert.Equal(8.99m, e.Price);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new MediterraneanWrap();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
