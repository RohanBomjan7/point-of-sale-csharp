using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="ItalianSub"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged implementation</description></item>
    ///   <item><description>Correct default bread, size, and price values</description></item>
    ///   <item><description>Correct behavior of <see cref="ItalianSub.ToString"/></description></item>
    ///   <item><description>Property change notifications when ingredients are toggled</description></item>
    /// </list>
    /// </summary>
    public class ItalianSubUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="ItalianSub"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void ItalianSubShouldImplementINotifyPropertyChanged()
        {
            var sub = new ItalianSub();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(sub);
        }

        /// <summary>
        /// Ensures that an <see cref="ItalianSub"/> instance can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var e = new ItalianSub();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Verifies that a new <see cref="ItalianSub"/> has the correct default values:
        /// <list type="bullet">
        ///   <item><description>Bread: <see cref="BreadType.Hoagie"/></description></item>
        ///   <item><description>Size: <see cref="SizeType.Medium"/></description></item>
        ///   <item><description>Price: $10.99</description></item>
        /// </list>
        /// </summary>
        [Fact]
        public void DefaultBreadSizeAndPrice()
        {
            var e = new ItalianSub();
            Assert.Equal(BreadType.Hoagie, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);
            Assert.Equal(10.99m, e.Price);
        }

        /// <summary>
        /// Ensures that <see cref="ItalianSub.ToString"/> returns
        /// the value of <see cref="ItalianSub.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new ItalianSub();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that toggling the inclusion of certain ingredients
        /// triggers the correct property change notifications.
        /// For example: price, calories, or preparation information.
        /// </summary>
        /// <param name="ingredient">The ingredient being modified.</param>
        /// <param name="propertyName">The property expected to raise a changed event.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyItalianSubProperties(IngredientType ingredient, string propertyName)
        {
            var italian = new ItalianSub();

            Assert.PropertyChanged(italian, propertyName, () =>
            {
                italian.Ingredients[ingredient].Included =
                    !italian.Ingredients[ingredient].Included;
            });
        }
    }
}
