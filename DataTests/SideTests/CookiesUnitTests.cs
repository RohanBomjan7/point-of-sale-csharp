using System.ComponentModel;
using SubHero.Data.Enums;

namespace SubHero.DataTests.SideTests
{
    /// <summary>
    /// Unit tests for the <see cref="Cookies"/> class,
    /// verifying interface compliance, cookie count rules,
    /// price calculation, calorie calculation, and preparation text.
    /// </summary>
    public class CookiesUnitTests
    {
        /// <summary>
        /// cookies property changed
        /// </summary>
        [Fact]
        public void CookiesShouldImplementINotifyPropertyChanged()
        {
            var drink = new Cookies();
            Assert.IsAssignableFrom<INotifyPropertyChanged>(drink);
        }
        /// <summary>
        /// Ensures that <see cref="Cookies"/> can be assigned
        /// to both <see cref="IMenuItem"/> and <see cref="Side"/>.
        /// </summary>
        /// <returns>
        /// The test passes if a <see cref="Cookies"/> instance
        /// is assignable to both interfaces without error.
        /// </returns>
        [Fact]
        public void Assignable()
        {
            var x = new Cookies();
            Assert.IsAssignableFrom<IMenuItem>(x);
            Assert.IsAssignableFrom<Side>(x);
        }

        /// <summary>
        /// Verifies that <see cref="Cookies.CookieCount"/> is bounded
        /// and ignores assignments outside its allowed range.
        /// </summary>
        /// <returns>
        /// The test passes if setting <see cref="Cookies.CookieCount"/> 
        /// below or above valid limits does not change the value.
        /// </returns>
        [Fact]
        public void CookieCountIsBounded()
        {
            var x = new Cookies { CookieCount = 2 };
            x.CookieCount = 1; // ignore
            Assert.Equal<uint>(2, x.CookieCount);
            x.CookieCount = 7; // ignore
            Assert.Equal<uint>(2, x.CookieCount);
        }

        /// <summary>
        /// Verifies that <see cref="Cookies.Price"/> matches the expected value
        /// based on pairs of cookies and pricing rules for an odd cookie.
        /// </summary>
        /// <param name="flavor">The cookie flavor being tested.</param>
        /// <param name="count">The number of cookies.</param>
        /// <param name="price">The expected price.</param>
        /// <returns>
        /// The test passes if the computed price matches the expected price
        /// for the given cookie count and flavor.
        /// </returns>
        [Theory]
        [InlineData(Cookies.CookieFlavor.ChocolateChip, 2u, 3.00)]
        [InlineData(Cookies.CookieFlavor.ChocolateChip, 3u, 4.75)] // +$1.75 for the odd cookie
        [InlineData(Cookies.CookieFlavor.OatmealRaisin, 6u, 9.00)]
        public void PriceMatchesPairsAndOdd(Cookies.CookieFlavor flavor, uint count, decimal price)
        {
            var x = new Cookies { Flavor = flavor, CookieCount = count };
            Assert.Equal(price, x.Price);
        }

        /// <summary>
        /// Verifies that <see cref="Cookies.Calories"/> equals
        /// the per-cookie calories multiplied by the count.
        /// </summary>
        /// <param name="flavor">The cookie flavor being tested.</param>
        /// <param name="count">The number of cookies.</param>
        /// <param name="cals">The expected total calories.</param>
        /// <returns>
        /// The test passes if the computed calories equal
        /// per-cookie calories times the cookie count.
        /// </returns>
        [Theory]
        [InlineData(Cookies.CookieFlavor.ChocolateChip, 2u, 360u)]
        [InlineData(Cookies.CookieFlavor.OatmealRaisin, 3u, 450u)]
        [InlineData(Cookies.CookieFlavor.Sugar, 6u, 960u)]
        [InlineData(Cookies.CookieFlavor.PeanutButter, 5u, 950u)]
        public void CaloriesArePerCookieTimesCount(Cookies.CookieFlavor flavor, uint count, uint cals)
        {
            var x = new Cookies { Flavor = flavor, CookieCount = count };
            Assert.Equal(cals, x.Calories);
        }

        /// <summary>
        /// Verifies that <see cref="Cookies.PreparationInformation"/>
        /// includes a string showing the cookie count and flavor.
        /// </summary>
        /// <returns>
        /// The test passes if the preparation information contains
        /// the correct count and flavor description.
        /// </returns>
        [Fact]
        public void PrepTextShowsCountAndFlavor()
        {
            var x = new Cookies { Flavor = Cookies.CookieFlavor.OatmealRaisin, CookieCount = 3 };
            Assert.Contains("3 Oatmeal Raisin Cookies", x.PreparationInformation.ToList());
        }
        /// <summary>
        /// cookies tostring tests
        /// </summary>
        [Fact]
        public void ToStringReturnsName()
        {
            var x = new Cookies();
            Assert.Equal(x.Name, x.ToString());
        }
    }
}
