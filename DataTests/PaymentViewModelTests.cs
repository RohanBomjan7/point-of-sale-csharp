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
    public class PaymentViewModelTests
    {
        private static decimal R2(decimal d) =>
            Math.Round(d, 2, MidpointRounding.AwayFromZero);

        [Fact]
        public void EndToEndScenario_PaymentAndChange()
        {
            // ----- ORDER 1 -----
            var o1 = new Order();

            var combo = TestFactories.MakeSpecifiedCombo();  // build it once
            o1.Add(combo);                                   // add that one

            var cookies = TestFactories.MakeCookies(5);      // 5 sugar cookies
            cookies.Flavor = Cookies.CookieFlavor.Sugar;
            o1.Add(cookies);

            var wrap = TestFactories.MakeCustomWrap();       // custom wrap
            o1.Add(wrap);

            Assert.Equal(29.72m, R2(o1.Subtotal));
            Assert.Equal(2.72m, R2(o1.Tax));      // <- was 2.67, change to 2.72
            Assert.Equal(32.44m, R2(o1.Total));   // <- 29.72 + 2.72

            var vm1 = new PaymentViewModel(o1) { Paid = 40.00m };
            Assert.Equal(7.56m, R2(vm1.Change));  // <- 40 - 32.44

            // ----- ORDER 2 ----- (this part was already matching your prices)
            var o2 = new Order();

            o2.Add(TestFactories.MakeChipsSunChips());  // 1.95

            var italian = new ItalianSub { Size = SizeType.Large }; // 12.99, no salami
            if (italian.Ingredients.ContainsKey(IngredientType.Salami))
                italian.Ingredients[IngredientType.Salami].Included = false;
            o2.Add(italian);

            o2.Add(TestFactories.MakeSmallStrawberryLemonade());    // 3.25

            Assert.Equal(18.19m, R2(o2.Subtotal));
            Assert.Equal(1.66m, R2(o2.Tax));
            Assert.Equal(19.85m, R2(o2.Total));

            Assert.Throws<ArgumentException>(() => new PaymentViewModel(o2) { Paid = 15.00m });
        }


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
