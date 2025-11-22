using System.ComponentModel;
using SubHero.Data.Entrees;

namespace SubHero.DataTests
{
    /// <summary>
    /// Unit tests for the <see cref="Combo"/> class, ensuring it behaves correctly
    /// as an <see cref="IMenuItem"/> with proper default components, calorie totals,
    /// price discounting, and property change notifications.
    /// </summary>
    public class ComboUnitTests
    {
        /// <summary>
        /// Combo property changed
        /// </summary>
        [Fact]
        public void ComboShouldImplementINotifyPropertyChanged()
        {
            var com = new Combo();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(com);
        }
        /// <summary>
        /// Ensures that <see cref="Combo"/> implements <see cref="IMenuItem"/>.
        /// </summary>
        [Fact]
        public void ComboImplementsIMenuItem()
        {
            IMenuItem item = new Combo();
            Assert.NotNull(item);
        }

        /// <summary>
        /// Ensures that a newly constructed <see cref="Combo"/> has the correct
        /// default component types for sandwich, side, and drink.
        /// </summary>
        [Fact]
        public void DefaultsAreCorrectTypes()
        {
            var combo = new Combo();
            Assert.IsType<CustomSandwich>(combo.SandwichChoice);
            Assert.IsType<Chips>(combo.SideChoice);
            Assert.IsType<FountainDrink>(combo.DrinkChoice);
        }

        /// <summary>
        /// Verifies that <see cref="Combo.Calories"/> equals the sum of calories
        /// from the sandwich, side, and drink components.
        /// </summary>
        [Fact]
        public void CaloriesAreSumOfComponents()
        {
            var c = new Combo();
            Assert.Equal(
                c.SandwichChoice.Calories + c.SideChoice.Calories + c.DrinkChoice.Calories,
                c.Calories);
        }

        /// <summary>
        /// Verifies that <see cref="Combo.Price"/> is calculated as 20% off
        /// the combined price of the sandwich, side, and drink.
        /// </summary>
        [Fact]
        public void PriceIsTwentyPercentOffSum()
        {
            var c = new Combo();
            var sum = c.SandwichChoice.Price + c.SideChoice.Price + c.DrinkChoice.Price;
            Assert.Equal(decimal.Round(sum * 0.8m, 2), c.Price);
        }

        /// <summary>
        /// Ensures that <see cref="Combo.ToString"/> returns the combo's name.
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Combo();
            Assert.Equal(x.Name, x.ToString());
        }

        /// <summary>
        /// Verifies that changing the entrée (sandwich) triggers property change
        /// notifications for combo-level properties such as preparation information,
        /// price, and calories.
        /// </summary>
        [Fact]
        public void ChangingEntreeNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.SandwichChoice = new ClubSub());
            Assert.PropertyChanged(c, nameof(Combo.Price), () => c.SandwichChoice = new ClubSub());
            Assert.PropertyChanged(c, nameof(Combo.Calories), () => c.SandwichChoice = new ClubSub());
        }

        /// <summary>
        /// Verifies that changing the side triggers a property change notification
        /// for combo preparation information.
        /// </summary>
        [Fact]
        public void ChangingSideNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.SideChoice = new SideSalad());
        }

        /// <summary>
        /// Verifies that changing the drink triggers a property change notification
        /// for combo preparation information.
        /// </summary>
        [Fact]
        public void ChangingDrinkNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.DrinkChoice = new FountainDrink());
        }
        /// <summary>
        /// combo property changed
        /// </summary>
        /// <param name="propertyName">p</param>
        [Theory]
        [InlineData("SandwichChoice")]
        [InlineData("SideChoice")]
        [InlineData("DrinkChoice")]
        [InlineData("Price")]
        public void ChangingComboItemsShouldNotifyProperties(string propertyName)
        {
            var combo = new Combo();
            Assert.PropertyChanged(combo, propertyName, () =>
            {
                combo.SandwichChoice = new ClubSub();
                combo.SideChoice = new SideSalad();
                combo.DrinkChoice = new FountainDrink();
            });
        }
    }
}
