using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="CaliforniaClubWrap"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged compliance</description></item>
    ///   <item><description>Correct default bread, size, and price values</description></item>
    ///   <item><description>Wrap-specific size restrictions (medium only)</description></item>
    ///   <item><description>Ingredient-dependent property change notifications</description></item>
    ///   <item><description>Correct behavior of <see cref="CaliforniaClubWrap.ToString"/></description></item>
    /// </list>
    /// </summary>
    public class CaliforniaClubWrapUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="CaliforniaClubWrap"/> implements 
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void CaliforniaClubWrapShouldImplementINotifyPropertyChanged()
        {
            var wrap = new CaliforniaClubWrap();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(wrap);
        }

        /// <summary>
        /// Ensures that a <see cref="CaliforniaClubWrap"/> instance
        /// can be assigned to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var e = new CaliforniaClubWrap();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Verifies the default bread, size, and price values for a new
        /// <see cref="CaliforniaClubWrap"/> instance.
        /// Expected defaults:
        /// <list type="bullet">
        ///   <item><description>Bread: <see cref="BreadType.Wrap"/></description></item>
        ///   <item><description>Size: <see cref="SizeType.Medium"/></description></item>
        ///   <item><description>Price: $9.49</description></item>
        /// </list>
        /// </summary>
        [Fact]
        public void DefaultsAreWrapMediumAndPrice()
        {
            var e = new CaliforniaClubWrap();
            Assert.Equal(BreadType.Wrap, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);
            Assert.Equal(9.49m, e.Price);
        }

        /// <summary>
        /// Ensures that wrap-based entrées cannot be sized outside
        /// of <see cref="SizeType.Medium"/>. If an invalid size is assigned,
        /// the size must automatically revert to medium.
        /// </summary>
        [Fact]
        public void WrapForcesMedium()
        {
            var e = new CaliforniaClubWrap();

            // Attempting to set an invalid size
            e.Size = SizeType.Large;

            // Should still be medium
            Assert.Equal(SizeType.Medium, e.Size);
        }

        /// <summary>
        /// Ensures that <see cref="CaliforniaClubWrap.ToString"/> returns
        /// the same value as the entrée's <see cref="CaliforniaClubWrap.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new CaliforniaClubWrap();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that modifying an ingredient included on the wrap correctly
        /// triggers the expected property change notifications.
        /// For example: price, calories, or preparation information.
        /// </summary>
        /// <param name="ingredient">The ingredient whose inclusion is toggled.</param>
        /// <param name="propertyName">The property expected to raise a changed event.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyCaliforniaClubWrapProperties(
            IngredientType ingredient,
            string propertyName)
        {
            var cali = new CaliforniaClubWrap();

            Assert.PropertyChanged(cali, propertyName, () =>
            {
                cali.Ingredients[ingredient].Included =
                    !cali.Ingredients[ingredient].Included;
            });
        }
    }
}
