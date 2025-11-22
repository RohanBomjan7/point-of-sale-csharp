using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="VeggieSandwich"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged implementation</description></item>
    ///   <item><description>Correct default bread and price values</description></item>
    ///   <item><description>Correct behavior of <see cref="VeggieSandwich.ToString"/></description></item>
    ///   <item><description>Property change notifications when ingredients are toggled</description></item>
    /// </list>
    /// </summary>
    public class VeggieSandwichUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="VeggieSandwich"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void VeggieSandwichShouldImplementINotifyPropertyChanged()
        {
            var veg = new VeggieSandwich();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(veg);
        }

        /// <summary>
        /// Ensures that a <see cref="VeggieSandwich"/> instance
        /// can be assigned to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var e = new VeggieSandwich();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Verifies the default property values for a new <see cref="VeggieSandwich"/>:
        /// <list type="bullet">
        ///   <item><description>Bread: Sourdough</description></item>
        ///   <item><description>Price: $7.99</description></item>
        /// </list>
        /// </summary>
        [Fact]
        public void DefaultBreadIsSourdoughAndPrice()
        {
            var e = new VeggieSandwich();
            Assert.Equal(BreadType.Sourdough, e.Bread);
            Assert.Equal(7.99m, e.Price);
        }

        /// <summary>
        /// Ensures that <see cref="VeggieSandwich.ToString"/> returns
        /// the entrée's <see cref="VeggieSandwich.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new VeggieSandwich();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that toggling the inclusion of certain ingredients
        /// triggers the expected property change notifications—such as updates
        /// to price, calories, or preparation instructions.
        /// </summary>
        /// <param name="ingredient">The ingredient being toggled.</param>
        /// <param name="propertyName">The property expected to change.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyVeggieSandwichProperties(
            IngredientType ingredient, string propertyName)
        {
            var veg = new VeggieSandwich();

            Assert.PropertyChanged(veg, propertyName, () =>
            {
                veg.Ingredients[ingredient].Included =
                    !veg.Ingredients[ingredient].Included;
            });
        }
    }
}
