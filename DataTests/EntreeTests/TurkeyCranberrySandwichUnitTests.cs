using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="TurkeyCranberrySandwich"/> entrée.
    /// These tests verify:
    /// <list type="bullet">
    ///   <item><description>INotifyPropertyChanged implementation</description></item>
    ///   <item><description>Correct default bread and price values</description></item>
    ///   <item><description>Correct pricing behavior when provolone cheese is added</description></item>
    ///   <item><description>Correct behavior of <see cref="TurkeyCranberrySandwich.ToString"/></description></item>
    ///   <item><description>Property change notifications when ingredients are toggled</description></item>
    /// </list>
    /// </summary>
    public class TurkeyCranberrySandwichUnitTests
    {
        /// <summary>
        /// Verifies that <see cref="TurkeyCranberrySandwich"/> implements
        /// <see cref="INotifyPropertyChanged"/>.
        /// </summary>
        [Fact]
        public void TurkeyCranberrySandwichShouldImplementINotifyPropertyChanged()
        {
            var sandwich = new TurkeyCranberrySandwich();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(sandwich);
        }

        /// <summary>
        /// Ensures that a <see cref="TurkeyCranberrySandwich"/> instance
        /// can be assigned to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        [Fact]
        public void Assignable()
        {
            var e = new TurkeyCranberrySandwich();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Tests that a new <see cref="TurkeyCranberrySandwich"/> initializes with
        /// correct default values:
        /// <list type="bullet">
        ///   <item><description>Bread: Wheat</description></item>
        ///   <item><description>Price: $8.49 (medium base)</description></item>
        /// </list>
        /// Also verifies the cheese combo rule:
        /// adding provolone increases the price by <c>$1.00</c> when
        /// both cheeses are included.
        /// </summary>
        [Fact]
        public void DefaultBreadAndCheeseComboPriceRule()
        {
            var e = new TurkeyCranberrySandwich();

            Assert.Equal(BreadType.Wheat, e.Bread);
            Assert.Equal(8.49m, e.Price);

            // Provolone triggers a +$1.00 increase when both cheeses are included
            e.Ingredients[IngredientType.ProvoloneCheese].Included = true;
            Assert.Equal(9.49m, e.Price);
        }

        /// <summary>
        /// Ensures that <see cref="TurkeyCranberrySandwich.ToString"/> returns
        /// the entrée's <see cref="TurkeyCranberrySandwich.Name"/>.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new TurkeyCranberrySandwich();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that toggling an ingredient triggers notifications for
        /// preparation information, price, and calories.
        /// This test uses the first ingredient in the collection.
        /// </summary>
        [Fact]
        public void TogglingIngredientNotifies()
        {
            var e = new TurkeyCranberrySandwich();
            var ing = e.Ingredients.Values.First();

            Assert.PropertyChanged(e, nameof(Entree.PreparationInformation),
                () => ing.Included = !ing.Included);

            Assert.PropertyChanged(e, nameof(Entree.Price),
                () => ing.Included = !ing.Included);

            Assert.PropertyChanged(e, nameof(Entree.Calories),
                () => ing.Included = !ing.Included);
        }

        /// <summary>
        /// Verifies that toggling specific ingredients properly triggers
        /// the expected property change notifications—such as price,
        /// calories, or preparation instructions.
        /// </summary>
        /// <param name="ingredient">The ingredient being modified.</param>
        /// <param name="propertyName">The property expected to raise an event.</param>
        [Theory]
        [InlineData(IngredientType.Bacon, "Price")]
        [InlineData(IngredientType.Bacon, "Calories")]
        [InlineData(IngredientType.SwissCheese, "Price")]
        [InlineData(IngredientType.SwissCheese, "PreparationInformation")]
        public void ChangingIngredientShouldNotifyTurkeyCranberrySandwichProperties(
            IngredientType ingredient, string propertyName)
        {
            var turkey = new TurkeyCranberrySandwich();

            Assert.PropertyChanged(turkey, propertyName, () =>
            {
                turkey.Ingredients[ingredient].Included =
                    !turkey.Ingredients[ingredient].Included;
            });
        }
    }
}
