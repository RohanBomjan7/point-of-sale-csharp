using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="MediterraneanWrap"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged implementation</description></item>
    ///   <item><description>Correct default bread and price values</description></item>
    ///   <item><description>Correct pricing behavior when avocado is added</description></item>
    ///   <item><description>Correct behavior of <see cref="MediterraneanWrap.ToString"/></description></item>
    ///   <item><description>Property change notifications when ingredients are toggled</description></item>
    /// </list>
    /// </summary>
    public class MediterraneanWrapUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="MediterraneanWrap"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void MediterraneanWrapShouldImplementINotifyPropertyChanged()
        {
            var wrap = new MediterraneanWrap();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(wrap);
        }

        /// <summary>
        /// Ensures that a <see cref="MediterraneanWrap"/> instance
        /// can be assigned to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var e = new MediterraneanWrap();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Tests the default values of a new <see cref="MediterraneanWrap"/>:
        /// <list type="bullet">
        ///   <item><description>Bread: Wrap</description></item>
        ///   <item><description>Price: $7.99 (medium base)</description></item>
        /// </list>
        /// Also verifies that including avocado increases the price by <c>$1.00</c>.
        /// </summary>
        [Fact]
        public void DefaultsAndAvocadoPrice()
        {
            var e = new MediterraneanWrap();

            Assert.Equal(BreadType.Wrap, e.Bread);
            Assert.Equal(7.99m, e.Price);

            // Adding avocado should increase the medium price by $1.00
            e.Ingredients[IngredientType.Avocado].Included = true;
            Assert.Equal(8.99m, e.Price);
        }

        /// <summary>
        /// Ensures that <see cref="MediterraneanWrap.ToString"/> returns
        /// the entrée's <see cref="MediterraneanWrap.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new MediterraneanWrap();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that toggling the inclusion of certain ingredients
        /// properly triggers the expected property change notifications—
        /// including price, calories, and preparation information updates.
        /// </summary>
        /// <param name="ingredient">The ingredient being modified.</param>
        /// <param name="propertyName">The property expected to raise a change event.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyMediterraneanWrapProperties(
            IngredientType ingredient,
            string propertyName)
        {
            var wrap = new MediterraneanWrap();

            Assert.PropertyChanged(wrap, propertyName, () =>
            {
                wrap.Ingredients[ingredient].Included =
                    !wrap.Ingredients[ingredient].Included;
            });
        }
    }
}
