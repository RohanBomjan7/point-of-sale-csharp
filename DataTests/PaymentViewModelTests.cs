using System;
using SubHero.Data;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Enums;
using SubHero.DataTests.Helpers;
using TestFactories = SubHero.DataTests.Helpers.Factories;
using Xunit;

namespace SubHero.DataTests
{
    /// <summary>
    /// Unit tests that validate pricing, tax calculations, payment handling,
    /// change due, and receipt formatting for the <see cref="PaymentViewModel"/>.
    /// </summary>
    public class PaymentViewModelTests
    {
        /// <summary>
        /// Rounds a decimal value to two digits using <see cref="MidpointRounding.AwayFromZero"/>.
        /// This helper ensures consistent rounding throughout the tests.
        /// </summary>
        /// <param name="d">The decimal value to round.</param>
        /// <returns>The rounded decimal value.</returns>
        private static decimal R2(decimal d) =>
            Math.Round(d, 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Verifies an end-to-end scenario including subtotal, tax, total,
        /// payment validation, and change due calculation across two different orders.
        /// </summary>
        [Fact]
        public void EndToEndScenario_PaymentAndChange()
        {
            var o1 = new Order();

            var combo = TestFactories.MakeSpecifiedCombo();
            o1.Add(combo);

            var cookies = TestFactories.MakeCookies(5);
            cookies.Flavor = Cookies.CookieFlavor.Sugar;
            o1.Add(cookies);

            var wrap = TestFactories.MakeCustomWrap();
            o1.Add(wrap);

            Assert.Equal(29.72m, R2(o1.Subtotal));
            Assert.Equal(2.72m, R2(o1.Tax));
            Assert.Equal(32.44m, R2(o1.Total));

            var vm1 = new PaymentViewModel(o1) { Paid = 40.00m };
            Assert.Equal(7.56m, R2(vm1.Change));

            var o2 = new Order();

            o2.Add(TestFactories.MakeChipsSunChips());

            var italian = new ItalianSub { Size = SizeType.Large };
            if (italian.Ingredients.ContainsKey(IngredientType.Salami))
                italian.Ingredients[IngredientType.Salami].Included = false;
            o2.Add(italian);

            o2.Add(TestFactories.MakeSmallStrawberryLemonade());

            Assert.Equal(18.19m, R2(o2.Subtotal));
            Assert.Equal(1.66m, R2(o2.Tax));
            Assert.Equal(19.85m, R2(o2.Total));

            Assert.Throws<ArgumentException>(() => new PaymentViewModel(o2) { Paid = 15.00m });
        }

        /// <summary>
        /// Ensures that the generated receipt text contains all required
        /// sections such as order number, date, subtotal, tax, total,
        /// amount paid, and change due.
        /// </summary>
        [Fact]
        public void ReceiptContainsKeyLines()
        {
            var o = new Order();
            o.Add(TestFactories.MakeCookies(2));

            var vm = new PaymentViewModel(o) { Paid = o.Total };
            var text = vm.Receipt;

            Assert.Contains("Order number:", text);
            Assert.Contains("Date:", text);
            Assert.Contains("Subtotal:", text);
            Assert.Contains("Tax:", text);
            Assert.Contains("Total:", text);
            Assert.Contains("Paid:", text);
            Assert.Contains("Change:", text);
        }
    }
}
