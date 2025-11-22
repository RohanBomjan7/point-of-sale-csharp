using System;
using SubHero.Data;
using SubHero.Data.Enums;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;
using SubHero.Data.Drinks;
using SubHero.Data.Ingredients;

namespace SubHero.DataTests.Helpers
{
    /// <summary>
    /// Provides preconfigured menu item instances used in integration and
    /// unit tests to verify pricing, calories, and preparation logic.
    /// </summary>
    public static class Factories
    {
        /// <summary>
        /// Creates a fully specified <see cref="Combo"/> instance for testing,
        /// consisting of a small Club Sub on wheat, a Side Salad with avocado,
        /// and a large Mountain Dew fountain drink with no ice.
        /// </summary>
        /// <returns>A configured <see cref="Combo"/> instance.</returns>
        public static Combo MakeSpecifiedCombo()
        {
            var combo = new Combo
            {
                SandwichChoice = new ClubSub()
            };

            var club = (ClubSub)combo.SandwichChoice;
            club.Size = SizeType.Small;
            club.Bread = BreadType.Wheat;

            club.Ingredients[IngredientType.SwissCheese].Included = true;
            club.Ingredients[IngredientType.CheddarCheese].Included = true;
            club.Ingredients[IngredientType.Bacon].Included = false;

            combo.SideChoice = new SideSalad();
            var salad = (SideSalad)combo.SideChoice;
            salad.Avocado = true;
            salad.FetaCheese = false;

            combo.DrinkChoice = new FountainDrink
            {
                Size = SizeType.Large,
                Flavor = FountainDrink.SodaType.MountainDew,
                Ice = false
            };

            return combo;
        }

        /// <summary>
        /// Creates a <see cref="Chips"/> side configured as SunChips.
        /// </summary>
        /// <returns>A <see cref="Side"/> representing SunChips.</returns>
        public static Side MakeChipsSunChips()
        {
            return new Chips { Flavor = Chips.ChipType.SunChips };
        }

        /// <summary>
        /// Creates a small strawberry <see cref="Lemonade"/> drink.
        /// </summary>
        /// <returns>A configured <see cref="Lemonade"/> instance.</returns>
        public static Data.Drinks.Lemonade MakeSmallStrawberryLemonade() =>
            new Data.Drinks.Lemonade { Size = SizeType.Small, Strawberry = true };

        /// <summary>
        /// Creates a small <see cref="ClubSub"/> on wheat bread.
        /// </summary>
        /// <returns>A configured <see cref="ClubSub"/> instance.</returns>
        public static ClubSub MakeSmallClubOnWheat()
        {
            var e = new ClubSub
            {
                Size = SizeType.Small,
                Bread = BreadType.Wheat
            };
            return e;
        }

        /// <summary>
        /// Creates a <see cref="Cookies"/> side with the specified cookie count.
        /// </summary>
        /// <param name="count">The number of cookies to include.</param>
        /// <returns>A configured <see cref="Cookies"/> instance.</returns>
        public static Cookies MakeCookies(int count)
        {
            var c = new Cookies
            {
                Count = (uint)count
            };
            return c;
        }

        /// <summary>
        /// Creates a large Mountain Dew <see cref="FountainDrink"/> with no ice.
        /// </summary>
        /// <returns>A configured <see cref="FountainDrink"/> instance.</returns>
        public static FountainDrink MakeFountainDrinkLargeNoIce()
        {
            var d = new FountainDrink
            {
                Size = SizeType.Large,
                Ice = false,
                Flavor = (FountainDrink.SodaType)SodaFlavor.MountainDew
            };
            return d;
        }

        /// <summary>
        /// Creates a custom sandwich on a wrap with common proteins and condiments.
        /// </summary>
        /// <returns>A configured <see cref="CustomSandwich"/> instance.</returns>
        public static CustomSandwich MakeCustomWrap()
        {
            var e = new CustomSandwich
            {
                Bread = BreadType.Wrap,
                Size = SizeType.Medium
            };

            if (e.Ingredients.ContainsKey(IngredientType.Ham))
                e.Ingredients[IngredientType.Ham].Included = true;

            if (e.Ingredients.ContainsKey(IngredientType.Turkey))
                e.Ingredients[IngredientType.Turkey].Included = true;

            if (e.Ingredients.ContainsKey(IngredientType.Bacon))
                e.Ingredients[IngredientType.Bacon].Included = true;

            if (e.Ingredients.ContainsKey(IngredientType.Avocado))
                e.Ingredients[IngredientType.Avocado].Included = true;

            if (e.Ingredients.ContainsKey(IngredientType.Mayo))
                e.Ingredients[IngredientType.Mayo].Included = true;

            if (e.Ingredients.ContainsKey(IngredientType.Lettuce))
                e.Ingredients[IngredientType.Lettuce].Included = true;

            return e;
        }
    }
}
