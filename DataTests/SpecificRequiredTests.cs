namespace SubHero.DataTests
{
    /// <summary>
    /// Scenario-based unit tests that verify specific menu combinations
    /// and customization behaviors across entrees, sides, and drinks.
    /// </summary>
    public class SpecificRequiredTests
    {
        /// <summary>
        /// Verifies that a <see cref="ClubSub"/> with small sourdough bread,
        /// both cheeses, and avocado has correct calories, price, and preparation steps.
        /// </summary>
        /// <returns>
        /// The test passes if calories, price, and preparation information
        /// match expectations for this configuration.
        /// </returns>
        [Fact]
        public void ClubSmallSourdoughBothCheesesAndAvocado()
        {
            var sub = new ClubSub
            {
                Bread = BreadType.Sourdough,
                Size = SizeType.Small,
                SwissCheese = true,
                Avocado = true
            };

            Assert.Equal<uint>(445u, sub.Calories);
            Assert.Equal(7.99m, sub.Price);

            var pi = sub.PreparationInformation.ToList();
            Assert.Collection(pi,
                s => Assert.Equal("Use Sourdough Bread", s),
                s => Assert.Equal("Small", s),
                s => Assert.Equal("Add Swiss Cheese", s),
                s => Assert.Equal("Add Avocado", s)
            );
        }

        /// <summary>
        /// Verifies that a <see cref="MediterraneanWrap"/> with hummus
        /// and Italian dressing removed has correct calories, price,
        /// and preparation information.
        /// </summary>
        /// <returns>
        /// The test passes if calories, price, and prep text
        /// reflect removing hummus and Italian dressing.
        /// </returns>
        [Fact]
        public void MediterraneanNoHummusNoItalian()
        {
            var w = new MediterraneanWrap
            {
                Hummus = false,
                ItalianDressing = false
            };

            Assert.Equal<uint>(335u, w.Calories);
            Assert.Equal(7.99m, w.Price);

            var pi = w.PreparationInformation.ToList();
            Assert.Collection(pi,
                s => Assert.Equal("Hold Hummus", s),
                s => Assert.Equal("Hold Italian Dressing", s)
            );
        }

        /// <summary>
        /// Verifies that a large <see cref="CustomSandwich"/> on hoagie bread
        /// with turkey, ham, bacon, ranch, and olives has correct calories,
        /// price, and preparation information.
        /// </summary>
        /// <returns>
        /// The test passes if calories, price, and prep text
        /// reflect all added ingredients and bread choice.
        /// </returns>
        [Fact]
        public void CustomLargeHoagieTurkeyHamBaconRanchOlives()
        {
            var c = new CustomSandwich
            {
                Bread = BreadType.Hoagie,
                Size = SizeType.Large
            };
            c.AddIngredient(IngredientType.Turkey, true);
            c.AddIngredient(IngredientType.Ham, true);
            c.AddIngredient(IngredientType.Bacon, true);
            c.AddIngredient(IngredientType.RanchDressing, true);
            c.AddIngredient(IngredientType.KalamataOlives, true);

            Assert.Equal<uint>(1147u, c.Calories);
            Assert.Equal(11.49m, c.Price);

            var pi = c.PreparationInformation.ToList();
            Assert.Collection(pi,
                s => Assert.Equal("Use Hoagie", s),
                s => Assert.Equal("Large", s),
                s => Assert.Equal("Add Turkey", s),
                s => Assert.Equal("Add Ham", s),
                s => Assert.Equal("Add Bacon", s),
                s => Assert.Equal("Add Ranch Dressing", s),
                s => Assert.Equal("Add Kalamata Olives", s)
            );
        }

        /// <summary>
        /// Verifies that a <see cref="SideSalad"/> without tomato or red onion,
        /// but with avocado added, has correct calories, price,
        /// and preparation information.
        /// </summary>
        /// <returns>
        /// The test passes if calories, price, and prep text
        /// reflect removing tomato and onion and adding avocado.
        /// </returns>
        [Fact]
        public void SideSaladNoTomatoesNoRedOnionsWithAvocado()
        {
            var s = new SideSalad
            {
                Tomato = false,
                RedOnion = false,
                Avocado = true
            };

            Assert.Equal<uint>(470u, s.Calories);
            Assert.Equal(5.99m, s.Price);

            var pi = s.PreparationInformation.ToList();
            Assert.Collection(pi,
                x => Assert.Equal("Hold Tomato", x),
                x => Assert.Equal("Hold Red Onion", x),
                x => Assert.Equal("Add Avocado", x)
            );
        }

        /// <summary>
        /// Verifies that a large strawberry <see cref="Lemonade"/> 
        /// has correct calories, price, and preparation information.
        /// </summary>
        /// <returns>
        /// The test passes if calories, price, and prep text
        /// reflect the large strawberry lemonade configuration.
        /// </returns>
        [Fact]
        public void LargeStrawberryLemonade()
        {
            var l = new Lemonade { Size = SizeType.Large, Strawberry = true };

            Assert.Equal<uint>(320u, l.Calories);
            Assert.Equal(4.00m, l.Price);

            var pi = l.PreparationInformation.ToList();
            Assert.Collection(pi,
                s => Assert.Equal("Large", s),
                s => Assert.Equal("Add Strawberry", s)
            );
        }

        /// <summary>
        /// veVerifies a <see cref="Combo"/> consisting of:
        /// </summary>
        [Fact]
        public void ComboSmallTurkeyCranAddProv_ThreeOatmeal_LargeDew()
        {
            var combo = new Combo();

            var sand = new TurkeyCranberrySandwich { Size = SizeType.Small };
            sand.ProvoloneCheese = true;

            var cookies = new Cookies
            {
                Flavor = Cookies.CookieFlavor.OatmealRaisin,
                CookieCount = 3
            };

            var drink = new FountainDrink
            {
                Size = SizeType.Large,
                Flavor = FountainDrink.SodaType.MountainDew
            };

            combo.SandwichChoice = sand;
            combo.SideChoice = cookies;
            combo.DrinkChoice = drink;

            Assert.Equal<uint>(1240u, combo.Calories);
            Assert.Equal(10.99m, combo.Price);

            var pi = combo.PreparationInformation.ToList();
            Assert.Collection(pi,
                s => Assert.Equal("Sandwich: Turkey Cranberry Sandwich", s),
                s => Assert.Equal("\tSmall", s),
                s => Assert.Equal("\tAdd Provolone Cheese", s),
                s => Assert.Equal("Side: Cookies", s),
                s => Assert.Equal("\t3 Oatmeal Raisin Cookies", s),
                s => Assert.Equal("Drink: Fountain Drink", s),
                s => Assert.Equal("\tLarge", s),
                s => Assert.Equal("\tMountain Dew", s)
            );
        }
    }
}
