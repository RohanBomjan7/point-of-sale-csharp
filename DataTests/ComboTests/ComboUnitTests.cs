using System.ComponentModel;
using SubHero.Data.Entrees;

namespace SubHero.DataTests
{
    /// <summary>
    /// Unit tests for the <see cref="Combo"/> class, ensuring it behaves as expected
    /// as an <see cref="IMenuItem"/> with proper defaults, calorie calculations,
    /// and price discounting.
    /// </summary>
    public class ComboUnitTests
    {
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
        /// Ensures that the default components of a <see cref="Combo"/>
        /// are the expected types: <see cref="CustomSandwich"/>, <see cref="Chips"/>, 
        /// and <see cref="FountainDrink"/>.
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
        /// Verifies that the <see cref="Combo.Calories"/> property is equal
        /// to the sum of calories from the sandwich, side, and drink components.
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
        /// Verifies that the <see cref="Combo.Price"/> is calculated as
        /// 20% off the sum of the sandwich, side, and drink prices.
        /// </summary>
        [Fact]
        public void PriceIsTwentyPercentOffSum()
        {
            var c = new Combo();
            var sum = c.SandwichChoice.Price + c.SideChoice.Price + c.DrinkChoice.Price;
            Assert.Equal(decimal.Round(sum * 0.8m, 2), c.Price);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Combo();
            Assert.Equal(x.Name, x.ToString());
        }

        [Fact]
        public void ChangingEntreeNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.SandwichChoice = new ClubSub());
            Assert.PropertyChanged(c, nameof(Combo.Price), () => c.SandwichChoice = new ClubSub());
            Assert.PropertyChanged(c, nameof(Combo.Calories), () => c.SandwichChoice = new ClubSub());
        }

        [Fact]
        public void ChangingSideNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.SideChoice = new SideSalad());
        }

        [Fact]
        public void ChangingDrinkNotifiesCombo()
        {
            Combo c = new();
            Assert.PropertyChanged(c, nameof(Combo.PreparationInformation), () => c.DrinkChoice = new FountainDrink());
        }
    }
}
