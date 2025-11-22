using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="ClubSub"/> class,
    /// verifying interface compliance, default values,
    /// bread and size constraints, and pricing logic.
    /// </summary>
    public class ClubSubUnitTests
    {
        /// <summary>
        /// clubsub property changed
        /// </summary>
        [Fact]
        public void ClubSubShouldImplementINotifyPropertyChanged()
        {
            var drink = new ClubSub();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(drink);
        }
        /// <summary>
        /// Ensures that <see cref="ClubSub"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="ClubSub"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void ShouldBeAssignableToIMenuItemAndEntree()
        {
            var e = new ClubSub();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Verifies that a new <see cref="ClubSub"/> has correct default values:
        /// - Name, bread type, and size
        /// - Default included and not-included ingredients
        /// </summary>
        /// <returns>
        /// The test passes if all default property values and ingredient states match expectations.
        /// </returns>
        [Fact]
        public void DefaultValuesTest()
        {
            var e = new ClubSub();
            Assert.Equal("Club Sub", e.Name);
            Assert.Equal(BreadType.Hoagie, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);

            // defaults: included
            Assert.True(e.Ingredients[IngredientType.Turkey].Included);
            Assert.True(e.Ingredients[IngredientType.Ham].Included);
            Assert.True(e.Ingredients[IngredientType.Bacon].Included);
            Assert.True(e.Ingredients[IngredientType.CheddarCheese].Included);
            Assert.True(e.Ingredients[IngredientType.ChipotleMayo].Included);
            Assert.True(e.Ingredients[IngredientType.Lettuce].Included);
            Assert.True(e.Ingredients[IngredientType.Tomato].Included);
            Assert.True(e.Ingredients[IngredientType.RedOnion].Included);

            // defaults: NOT included
            Assert.False(e.Ingredients[IngredientType.SwissCheese].Included);
            Assert.False(e.Ingredients[IngredientType.Avocado].Included);
        }

        /// <summary>
        /// Verifies bread and size constraints for <see cref="ClubSub"/>.
        /// - Wrap only allowed at Medium size
        /// - Wrap forces Medium size
        /// - Wheat and Sourdough cannot be Large
        /// </summary>
        /// <returns>
        /// The test passes if bread and size values behave according to rules.
        /// </returns>
        [Fact]
        public void BreadAndSizeConstraints()
        {
            var e = new ClubSub { Size = SizeType.Small };

            // Attempting to change to Wrap while size is Small should be ignored
            e.Bread = BreadType.Wrap;
            Assert.Equal(BreadType.Hoagie, e.Bread);      // stays the same (default)

            // Medium → Wrap is allowed; Wrap forces/keeps Medium
            e.Size = SizeType.Medium;
            e.Bread = BreadType.Wrap;
            Assert.Equal(BreadType.Wrap, e.Bread);
            Assert.Equal(SizeType.Medium, e.Size);

            // While on Wrap, attempting to Large should be ignored
            e.Size = SizeType.Large;
            Assert.Equal(SizeType.Medium, e.Size);

            // Wheat/Sourdough cannot be Large
            e.Bread = BreadType.Wheat;                    // allowed at Medium
            Assert.Equal(BreadType.Wheat, e.Bread);
            e.Size = SizeType.Large;                      // invalid for Wheat
            Assert.Equal(SizeType.Medium, e.Size);
        }

        /// <summary>
        /// Verifies that including both cheeses and avocado
        /// increases the price correctly for a Medium <see cref="ClubSub"/>.
        /// </summary>
        /// <returns>
        /// The test passes if the price reflects the additional charges.
        /// </returns>
        [Fact]
        public void BothCheesesAndAvocadoAffectPrice_Medium()
        {
            var e = new ClubSub();
            // Cheddar defaults true; add Swiss + Avocado
            e.Ingredients[IngredientType.SwissCheese].Included = true;
            e.Ingredients[IngredientType.Avocado].Included = true;

            // Medium base 8.99 + $1 (both cheeses) + $1 (avocado) = 10.99
            Assert.Equal(10.99m, e.Price);
        }

        /// <summary>
        /// Verifies that including both cheeses and avocado
        /// increases the price correctly for a Small <see cref="ClubSub"/>.
        /// </summary>
        /// <returns>
        /// The test passes if the price reflects the base size adjustment
        /// plus the additional charges.
        /// </returns>
        [Fact]
        public void BothCheesesAndAvocadoAffectPrice_Small()
        {
            var e = new ClubSub();
            e.Ingredients[IngredientType.SwissCheese].Included = true;
            e.Ingredients[IngredientType.Avocado].Included = true;

            e.Size = SizeType.Small; // small is medium - $3.00  ⇒ 10.99 - 3.00 = 7.99
            Assert.Equal(7.99m, e.Price);
        }
        /// <summary>
        /// tostring
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new ClubSub();
            Assert.Equal(x.Name, x.ToString());
        }
        /// <summary>
        /// club sub property changed
        /// </summary>
        /// <param name="ingredient">s</param>
        /// <param name="propertyName">s</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyClubSubProperties(IngredientType ingredient, string propertyName)
        {
            var sub = new ClubSub();
            Assert.PropertyChanged(sub, propertyName, () =>
            {
                sub.Ingredients[ingredient].Included = !sub.Ingredients[ingredient].Included;
            });
        }

    }
}
