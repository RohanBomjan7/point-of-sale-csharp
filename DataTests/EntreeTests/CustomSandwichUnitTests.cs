using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="CustomSandwich"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged compliance</description></item>
    ///   <item><description>Correct default values for name, bread, size, and price</description></item>
    ///   <item><description>Correct behavior of <see cref="CustomSandwich.ToString"/></description></item>
    ///   <item><description>Ingredient-triggered property change notifications</description></item>
    ///   <item><description>Debug calorie calculation behavior</description></item>
    /// </list>
    /// </summary>
    public class CustomSandwichUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="CustomSandwich"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void CustomSandwichShouldImplementINotifyPropertyChanged()
        {
            var sandwich = new CustomSandwich();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(sandwich);
        }

        /// <summary>
        /// Ensures that a <see cref="CustomSandwich"/> instance can be
        /// assigned to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var c = new CustomSandwich();
            Assert.IsAssignableFrom<IMenuItem>(c);
            Assert.IsAssignableFrom<Entree>(c);
        }

        /// <summary>
        /// Verifies that the default property values on a new
        /// <see cref="CustomSandwich"/> instance are correct.
        /// Expected defaults:
        /// <list type="bullet">
        ///   <item><description>Name: "Custom Sandwich"</description></item>
        ///   <item><description>Bread: Wheat</description></item>
        ///   <item><description>Size: Medium</description></item>
        ///   <item><description>Price: $5.99</description></item>
        /// </list>
        /// </summary>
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
        /// Ensures that <see cref="CustomSandwich.ToString"/> returns
        /// the same value as the entrée's <see cref="CustomSandwich.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new CustomSandwich();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// A debug-only test used to confirm calorie calculations before and after
        /// </summary>
        [Fact]
        public void Debug_CustomLargeHoagie_TurkeyHamBaconRanchOlives()
        {
            var c = new CustomSandwich();
            c.Bread = BreadType.Hoagie;
            c.Size = SizeType.Large;

            // Enable multiple protein and topping ingredients
            c.AddIngredient(IngredientType.Turkey, true);
            c.AddIngredient(IngredientType.Ham, true);
            c.AddIngredient(IngredientType.Bacon, true);
            c.AddIngredient(IngredientType.RanchDressing, true);
            c.AddIngredient(IngredientType.KalamataOlives, true);

            var beforeSize = c.DebugTotalCaloriesBeforeSize();
            var afterSize = c.Calories;

            // No assertions—this test is for exploration/debug validation.
        }

        /// <summary>
        /// Verifies that toggling the inclusion of certain ingredients
        /// correctly triggers the expected property change notifications,
        /// such as price, calories, or preparation information.
        /// </summary>
        /// <param name="ingredient">The ingredient being toggled.</param>
        /// <param name="propertyName">The expected property to raise a change event.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyCustomSandwichProperties(
            IngredientType ingredient, string propertyName)
        {
            var custom = new CustomSandwich();

            Assert.PropertyChanged(custom, propertyName, () =>
            {
                custom.Ingredients[ingredient].Included =
                    !custom.Ingredients[ingredient].Included;
            });
        }
    }
}
