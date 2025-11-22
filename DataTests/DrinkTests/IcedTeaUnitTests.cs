using System.ComponentModel;

namespace SubHero.DataTests.DrinkTests
{
    /// <summary>
    /// Unit tests for the <see cref="IcedTea"/> class, 
    /// verifying interface compliance, pricing, and calorie calculations.
    /// </summary>
    public class IcedTeaUnitTests
    {
        /// <summary>
        /// IcedTea Propert changed
        /// </summary>
        [Fact]
        public void IcedTeaShouldImplementINotifyPropertyChanged()
        {
            var Ice = new IcedTea();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(Ice);
        }
        /// <summary>
        /// Ensures that <see cref="IcedTea"/> can be assigned 
        /// to both <see cref="IMenuItem"/> and <see cref="Drink"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="IcedTea"/> instance 
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var t = new IcedTea();
            Assert.IsAssignableFrom<IMenuItem>(t);
            Assert.IsAssignableFrom<Drink>(t);
        }

        /// <summary>
        /// size changed
        /// </summary>
        /// <param name="size">s</param>
        /// <param name="propertyName">s</param>
        [Theory]
        [InlineData(SizeType.Small, "DrinkSize")]
        [InlineData(SizeType.Medium, "DrinkSize")]
        [InlineData(SizeType.Large, "DrinkSize")]
        [InlineData(SizeType.Small, "Price")]
        [InlineData(SizeType.Medium, "Price")]
        [InlineData(SizeType.Large, "Price")]
        [InlineData(SizeType.Small, "Calories")]
        [InlineData(SizeType.Medium, "Calories")]
        [InlineData(SizeType.Large, "Calories")]
        public void ChangingSizeShouldNotifyIcedTeaProperties(SizeType size, string propertyName)
        {
            var drink = new IcedTea();
            Assert.PropertyChanged(drink, propertyName, () =>
            {
                drink.DrinkSize = size;
            });
        }

        /// <summary>
        /// Verifies that the <see cref="IcedTea.Price"/> and 
        /// <see cref="IcedTea.Calories"/> properties return 
        /// correct values for given sizes and sweetness options.
        /// </summary>
        /// <param name="s">The drink size being tested.</param>
        /// <param name="sweet">Indicates whether the tea is sweetened.</param>
        /// <param name="price">The expected price for the given size and sweetness.</param>
        /// <param name="cals">The expected calories for the given size and sweetness.</param>
        /// <returns>
        /// The test passes if the <see cref="Price"/> and <see cref="Calories"/> 
        /// values match the expected results.
        /// </returns>
        [Theory]
        [InlineData(SizeType.Small, true, 2.25, 144u)]   // sweet: 180 @ 20oz → 16oz scale
        [InlineData(SizeType.Medium, true, 2.50, 180u)]
        [InlineData(SizeType.Large, true, 3.00, 288u)]
        [InlineData(SizeType.Small, false, 2.25, 4u)]
        [InlineData(SizeType.Medium, false, 2.50, 5u)]
        [InlineData(SizeType.Large, false, 3.00, 8u)]
        public void PriceAndCalories(SizeType s, bool sweet, decimal price, uint cals)
        {
            var t = new IcedTea { Size = s, Sweet = sweet };
            Assert.Equal(price, t.Price);
            Assert.Equal(cals, t.Calories);
        }
        /// <summary>
        /// ToString
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new IcedTea();
            Assert.Equal(x.Name, x.ToString());
        }
        /// <summary>
        /// impl
        /// </summary>
        [Fact]
        public void ImplementsINotifyPropertyChanged()
        {
            var p = new IcedTea();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(p);
        }
        /// <summary>
        /// changed property
        /// </summary>
        /// <param name="size">p</param>
        [Theory]
        [InlineData(SizeType.Small)]
        [InlineData(SizeType.Medium)]
        [InlineData(SizeType.Large)]
        public void ChangingSizeNotifies(SizeType size)
        {
            var p = new IcedTea();

            Assert.PropertyChanged(p, nameof(IcedTea.Size), () => p.Size = size);
            Assert.PropertyChanged(p, nameof(IcedTea.Price), () => p.Size = size);
            Assert.PropertyChanged(p, nameof(IcedTea.Calories), () => p.Size = size);
            Assert.PropertyChanged(p, nameof(IcedTea.PreparationInformation), () => p.Size = size);
        }
        /// <summary>
        /// changed property
        /// </summary>
        [Fact]
        public void ChangingIceNotifiesPrep()
        {
            var p = new IcedTea();
            Assert.PropertyChanged(p, nameof(IcedTea.PreparationInformation), () => p.Ice = !p.Ice);
        }
    }
}
