using System.ComponentModel;

namespace SubHero.DataTests.EntreeTests
{
    /// <summary>
    /// Unit tests for the <see cref="TurkeyCranberrySandwich"/> class,
    /// verifying interface compliance, default values, and cheese pricing rules.
    /// </summary>
    public class TurkeyCranberrySandwichUnitTests
    {
        /// <summary>
        /// Ensures that <see cref="TurkeyCranberrySandwich"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Entree"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="TurkeyCranberrySandwich"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var e = new TurkeyCranberrySandwich();
            Assert.IsAssignableFrom<IMenuItem>(e);
            Assert.IsAssignableFrom<Entree>(e);
        }

        /// <summary>
        /// Ensures that a new <see cref="TurkeyCranberrySandwich"/> has correct default values:
        /// - Bread type
        /// - Price
        /// Also verifies that including provolone cheese increases the price
        /// by $1 when both cheeses are included.
        /// </summary>
        /// <returns>
        /// The test passes if the default bread and price match expectations,
        /// and if the cheese pricing rule is applied correctly.
        /// </returns>
        [Fact]
        public void DefaultBreadAndCheeseComboPriceRule()
        {
            var e = new TurkeyCranberrySandwich();
            Assert.Equal(BreadType.Wheat, e.Bread);
            Assert.Equal(8.49m, e.Price);
            e.Ingredients[IngredientType.ProvoloneCheese].Included = true;
            Assert.Equal(9.49m, e.Price);    // +$1 when BOTH cheeses
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new TurkeyCranberrySandwich();
            Assert.Equal(x.Name, x.ToString());
        }

        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            var e = new TurkeyCranberrySandwich();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(e);
        }

        [Fact]
        public void TogglingIngredientNotifies()
        {
            var e = new TurkeyCranberrySandwich();
            // Find any ingredient then toggle
            var ing = e.Ingredients.Values.First();

            Assert.PropertyChanged(e, nameof(Entree.PreparationInformation), () => ing.Included = !ing.Included);
            Assert.PropertyChanged(e, nameof(Entree.Price), () => ing.Included = !ing.Included);
            Assert.PropertyChanged(e, nameof(Entree.Calories), () => ing.Included = !ing.Included);
        }
    }
}
