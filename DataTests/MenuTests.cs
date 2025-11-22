using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;
using SubHero.Data.Sides;
using Xunit;

namespace SubHero.DataTests
{
    /// <summary>
    /// Unit tests for the static <see cref="Menu"/> class.
    /// Verifies that each menu category has the expected number of items
    /// and that representative combinations and ingredient listings are present.
    /// </summary>
    public class MenuTests
    {
        // ------------- DRINKS -------------

        /// <summary>
        /// Verifies that <see cref="Menu.Drinks"/> contains the expected number
        /// of drink configurations:
        /// 3 sizes × (2 iced tea options + 2 lemonade options + 5 fountain flavors).
        /// </summary>
        [Fact]
        public void DrinksShouldHaveExpectedCount()
        {
            // 3 sizes * (IcedTea:2 sweet options + Lemonade:2 flavor options + Fountain:5 soda flavors)
            int expected = 3 * (2 + 2 + 5);
            int actual = Menu.Drinks.Count();

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// Ensures that all iced tea combinations are present in <see cref="Menu.Drinks"/>,
        /// for each size and both sweetened and unsweetened options.
        /// </summary>
        [Fact]
        public void DrinksShouldIncludeAllIcedTeaCombinations()
        {
            foreach (SizeType size in Enum.GetValues(typeof(SizeType)))
            {
                Assert.Contains(Menu.Drinks, m =>
                    m is IcedTea t &&
                    t.DrinkSize == size &&
                    t.Sweet == true);

                Assert.Contains(Menu.Drinks, m =>
                    m is IcedTea t &&
                    t.DrinkSize == size &&
                    t.Sweet == false);
            }
        }

        /// <summary>
        /// Ensures that all lemonade combinations are present in <see cref="Menu.Drinks"/>,
        /// for each size and both classic and strawberry flavors.
        /// </summary>
        [Fact]
        public void DrinksShouldIncludeAllLemonadeCombinations()
        {
            foreach (SizeType size in Enum.GetValues(typeof(SizeType)))
            {
                // Classic
                Assert.Contains(Menu.Drinks, m =>
                    m is Lemonade l &&
                    l.Size == size &&
                    l.Strawberry == false);

                // Strawberry
                Assert.Contains(Menu.Drinks, m =>
                    m is Lemonade l &&
                    l.Size == size &&
                    l.Strawberry == true);
            }
        }

        /// <summary>
        /// Ensures that all fountain drink combinations (every size × every flavor)
        /// are present in <see cref="Menu.Drinks"/>.
        /// </summary>
        [Fact]
        public void DrinksShouldIncludeAllFountainDrinkCombinations()
        {
            var sizes = Enum.GetValues(typeof(SizeType)).Cast<SizeType>();
            var flavors = Enum.GetValues(typeof(FountainDrink.SodaType)).Cast<FountainDrink.SodaType>();

            foreach (var size in sizes)
            {
                foreach (var flavor in flavors)
                {
                    Assert.Contains(Menu.Drinks, m =>
                        m is FountainDrink f &&
                        f.Size == size &&
                        f.Flavor == flavor);
                }
            }
        }

        // ------------- ENTREES -------------

        /// <summary>
        /// Verifies that <see cref="Menu.Entrees"/> contains at least one instance
        /// of each entrée type on the menu.
        /// </summary>
        [Fact]
        public void EntreesShouldContainEachEntreeType()
        {
            Assert.Contains(Menu.Entrees, m => m is ClubSub);
            Assert.Contains(Menu.Entrees, m => m is ItalianSub);
            Assert.Contains(Menu.Entrees, m => m is MediterraneanWrap);
            Assert.Contains(Menu.Entrees, m => m is TurkeyCranberrySandwich);
            Assert.Contains(Menu.Entrees, m => m is VeggieSandwich);
            Assert.Contains(Menu.Entrees, m => m is CustomSandwich);
        }

        /// <summary>
        /// Spot-checks that <see cref="Menu.Entrees"/> only contains valid
        /// bread and size combinations as determined by the bread/size rules,
        /// and that obviously invalid combinations are absent.
        /// </summary>
        [Fact]
        public void EntreesShouldContainValidBreadAndSizeCombinations()
        {
            // Just spot-check a few combinations that should exist based on IsValidBreadSizePair
            Assert.Contains(Menu.Entrees, m =>
                m is Entree e &&
                e.Bread == BreadType.Hoagie &&
                e.Size == SizeType.Large);

            Assert.Contains(Menu.Entrees, m =>
                m is Entree e &&
                e.Bread == BreadType.Wrap &&
                e.Size == SizeType.Medium);

            Assert.DoesNotContain(Menu.Entrees, m =>
                m is Entree e &&
                e.Bread == BreadType.Wrap &&
                e.Size == SizeType.Small);
        }

        // ------------- SIDES -------------

        /// <summary>
        /// Verifies that <see cref="Menu.Sides"/> includes a <see cref="SideSalad"/>
        /// in its default configuration.
        /// </summary>
        [Fact]
        public void SidesShouldContainSideSalad()
        {
            Assert.Contains(Menu.Sides, m => m is SideSalad);
        }

        /// <summary>
        /// Verifies that <see cref="Menu.Sides"/> includes at least one
        /// <see cref="Cookies"/> entry, representing the cookie side.
        /// </summary>
        [Fact]
        public void SidesShouldContainSugarCookie()
        {
            // Adjust this if you renamed/removed SugarCookie
            Assert.Contains(Menu.Sides, m => m is Cookies);
        }

        // ------------- COMBOS -------------

        /// <summary>
        /// Verifies that <see cref="Menu.Combos"/> contains the expected number
        /// of combinations, based on:
        /// <c>DefaultEntreeTypes (6) × DefaultSideTypes (2) × DefaultDrinkTypes (3)</c>.
        /// </summary>
        [Fact]
        public void CombosShouldHaveExpectedCount()
        {
            // Based on Menu.DefaultEntreeTypes (6) * DefaultSideTypes (2) * DefaultDrinkTypes (3)
            int expected = 6 * 2 * 3;
            int actual = Menu.Combos.Count();

            Assert.Equal(expected, actual);
        }

        /// <summary>
        /// Ensures that a specific combo configuration
        /// (Club Sub + Side Salad + Iced Tea) exists in <see cref="Menu.Combos"/>.
        /// </summary>
        [Fact]
        public void CombosShouldIncludeClubSubSideSaladIcedTeaCombo()
        {
            Assert.Contains(Menu.Combos, m =>
                m is Combo c &&
                c.SandwichChoice is ClubSub &&
                c.SideChoice is SideSalad &&
                c.DrinkChoice is IcedTea);
        }

        // ------------- FULL MENU -------------

        /// <summary>
        /// Verifies that <see cref="Menu.FullMenu"/> is exactly the union
        /// of all menu categories (entrees, sides, drinks, and combos).
        /// </summary>
        [Fact]
        public void FullMenuShouldContainAllCategories()
        {
            int fullCount = Menu.FullMenu.Count();
            int sumOfParts =
                Menu.Entrees.Count() +
                Menu.Sides.Count() +
                Menu.Drinks.Count() +
                Menu.Combos.Count();

            Assert.Equal(sumOfParts, fullCount);
        }

        // ------------- INGREDIENTS -------------

        /// <summary>
        /// Ensures that <see cref="Menu.Ingredients"/> contains an
        /// <see cref="IngredientItem"/> for each <see cref="IngredientType"/> enum value.
        /// </summary>
        [Fact]
        public void IngredientsShouldContainAllIngredientTypes()
        {
            var byType = Menu.Ingredients.ToDictionary(i => i.Ingredient, i => i);

            foreach (IngredientType t in Enum.GetValues(typeof(IngredientType)))
            {
                Assert.True(byType.ContainsKey(t),
                    $"Menu.Ingredients is missing ingredient type {t}");
            }
        }

        /// <summary>
        /// Verifies that the number of items in <see cref="Menu.Ingredients"/>
        /// matches the number of defined <see cref="IngredientType"/> enum values.
        /// </summary>
        [Fact]
        public void IngredientsShouldHaveMatchingCountsWithEnum()
        {
            int enumCount = Enum.GetValues(typeof(IngredientType)).Length;
            int menuCount = Menu.Ingredients.Count();

            Assert.Equal(enumCount, menuCount);
        }
    }
}
