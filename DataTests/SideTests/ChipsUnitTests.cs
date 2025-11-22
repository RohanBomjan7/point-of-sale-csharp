using System.ComponentModel;

namespace SubHero.DataTests.SideTests
{
    /// <summary>
    /// Unit tests for the <see cref="Chips"/> class,
    /// verifying interface compliance, calorie values,
    /// and preparation information.
    /// </summary>
    public class ChipsUnitTests
    {
        [Fact]
        public void ChipsShouldImplementINotifyPropertyChanged()
        {
            var drink = new Chips();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(drink);
        }
        /// <summary>
        /// Ensures that <see cref="Chips"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Side"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="Chips"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var c = new Chips();
            Assert.IsAssignableFrom<IMenuItem>(c);
            Assert.IsAssignableFrom<Side>(c);
        }

        /// <summary>
        /// Verifies that different <see cref="Chips.ChipType"/> flavors
        /// have the correct price, calorie values, and preparation labels.
        /// </summary>
        /// <param name="t">The chip flavor being tested.</param>
        /// <param name="cals">The expected calorie count.</param>
        /// <param name="label">The expected label in preparation information.</param>
        /// <returns>
        /// The test passes if the price is constant, and the calories
        /// and preparation information match the flavor-specific expectations.
        /// </returns>
        [Theory]
        [InlineData(Chips.ChipType.Lays, 240u, "Lays")]
        [InlineData(Chips.ChipType.Doritos, 250u, "Doritos")]
        [InlineData(Chips.ChipType.Cheetos, 260u, "Cheetos")]
        [InlineData(Chips.ChipType.SunChips, 210u, "Sun Chips")]
        [InlineData(Chips.ChipType.Pretzels, 180u, "Pretzels")]
        public void CaloriesAndPrep(Chips.ChipType t, uint cals, string label)
        {
            var c = new Chips { Flavor = t };
            Assert.Equal(1.95m, c.Price);
            Assert.Equal(cals, c.Calories);
            Assert.Contains(label, c.PreparationInformation.ToList());
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Chips();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
