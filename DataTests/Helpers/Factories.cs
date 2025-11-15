using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data;
using SubHero.Data.Enums;
using SubHero.Data.Entrees;
using SubHero.Data.Sides;
using SubHero.Data.Drinks;
using SubHero.Data.Ingredients;

namespace SubHero.DataTests.Helpers
{
    /// <summary>
    /// Provides preconfigured menu item instances for integration testing.
    /// </summary>
    public static class Factories
    {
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


        public static Side MakeChipsSunChips()
        {
            return new Chips { Flavor = Chips.ChipType.SunChips };
        }

        public static Data.Drinks.Lemonade MakeSmallStrawberryLemonade()
            => new Data.Drinks.Lemonade { Size = SizeType.Small, Strawberry = true };


        /// <summary>Small Club Sub on wheat.</summary>
        public static ClubSub MakeSmallClubOnWheat()
        {
            var e = new ClubSub
            {
                Size = SizeType.Small,
                Bread = BreadType.Wheat
            };
            return e;
        }

        /// <summary>Cookies with the requested count.</summary>
        public static Cookies MakeCookies(int count)
        {
            var c = new Cookies
            {
                Count = (uint)count
            };
            return c;
        }

        /// <summary>Large fountain drink, Mountain Dew, no ice.</summary>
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

        /// <summary>Custom sandwich on a wrap with common proteins/condiments.</summary>
        public static CustomSandwich MakeCustomWrap()
        {
            var e = new CustomSandwich
            {
                Bread = BreadType.Wrap,
                Size = SizeType.Medium
            };

            // Toggle ingredients to "included" (ensure these exist in your enum & constructor)
            if (e.Ingredients.ContainsKey(IngredientType.Ham)) e.Ingredients[IngredientType.Ham].Included = true;
            if (e.Ingredients.ContainsKey(IngredientType.Turkey)) e.Ingredients[IngredientType.Turkey].Included = true;
            if (e.Ingredients.ContainsKey(IngredientType.Bacon)) e.Ingredients[IngredientType.Bacon].Included = true;
            if (e.Ingredients.ContainsKey(IngredientType.Avocado)) e.Ingredients[IngredientType.Avocado].Included = true;
            if (e.Ingredients.ContainsKey(IngredientType.Mayo)) e.Ingredients[IngredientType.Mayo].Included = true;
            if (e.Ingredients.ContainsKey(IngredientType.Lettuce)) e.Ingredients[IngredientType.Lettuce].Included = true;

            return e;
        }

    }
}


