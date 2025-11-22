using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;
using SubHero.Data.Sides;

namespace SubHero.Data
{
    /// <summary>
    /// Provides grouped collections of all menu items and ingredients
    /// available at Sub Hero. This class serves as a catalog listing of
    /// all possible menu configurations of entrees, sides, drinks, and combos.
    /// </summary>
    public static class Menu
    {
        /// <summary>
        /// Gets all entree configurations on the menu.
        /// Each entree type appears in every valid bread/size combination,
        /// using the entree's default ingredient setup.
        /// </summary>
        public static IEnumerable<IMenuItem> Entrees
        {
            get
            {
                foreach (var entree in CreateEntreesForType(() => new ClubSub()))
                    yield return entree;

                foreach (var entree in CreateEntreesForType(() => new ItalianSub()))
                    yield return entree;

                foreach (var entree in CreateEntreesForType(() => new MediterraneanWrap()))
                    yield return entree;

                foreach (var entree in CreateEntreesForType(() => new TurkeyCranberrySandwich()))
                    yield return entree;

                foreach (var entree in CreateEntreesForType(() => new VeggieSandwich()))
                    yield return entree;

                // Custom sandwich appears in default ingredient configuration.
                foreach (var entree in CreateEntreesForType(() => new CustomSandwich()))
                    yield return entree;
            }
        }

        /// <summary>
        /// Gets all side items on the menu.
        /// Includes every possible configuration for each side, except
        /// <see cref="SideSalad"/>, which only appears in its default configuration.
        /// </summary>
        public static IEnumerable<IMenuItem> Sides
        {
            get
            {
                // Apple – 2 configurations (whole or sliced)
                yield return new Apple() { Sliced = false };
                yield return new Apple() { Sliced = true };

                // Cookies – flavor × count combinations
                uint[] counts = { 2u, 3u };

                foreach (Cookies.CookieFlavor flavor in Enum.GetValues(typeof(Cookies.CookieFlavor)))
                {
                    foreach (var c in counts)
                    {
                        yield return new Cookies
                        {
                            Flavor = flavor,
                            Count = c
                        };
                    }
                }

                // Chips – each distinct flavor
                yield return new Chips() { Flavor = Chips.ChipType.Lays };
                yield return new Chips() { Flavor = Chips.ChipType.Doritos };
                yield return new Chips() { Flavor = Chips.ChipType.Cheetos };
                yield return new Chips() { Flavor = Chips.ChipType.SunChips };
                yield return new Chips() { Flavor = Chips.ChipType.Pretzels };

                // Side salad – default configuration only
                yield return new SideSalad();
            }
        }

        /// <summary>
        /// Gets all drink configurations on the menu.
        /// Includes every size and flavor combination for each drink type.
        /// Drink ice levels do not vary in this catalog.
        /// </summary>
        public static IEnumerable<IMenuItem> Drinks
        {
            get
            {
                var drinks = new List<IMenuItem>();

                // Iced Tea: 3 sizes × 2 sweetness levels
                foreach (SizeType size in AllSizes)
                {
                    drinks.Add(new IcedTea { DrinkSize = size, Sweet = true });
                    drinks.Add(new IcedTea { DrinkSize = size, Sweet = false });
                }

                // Lemonade: 3 sizes × 2 flavors
                foreach (SizeType size in AllSizes)
                {
                    drinks.Add(new Lemonade { Size = size, Strawberry = false });
                    drinks.Add(new Lemonade { Size = size, Strawberry = true });
                }

                // Fountain Drink: 3 sizes × all fountain soda flavors
                foreach (SizeType size in AllSizes)
                {
                    foreach (FountainDrink.SodaType flavor in Enum.GetValues(typeof(FountainDrink.SodaType)))
                    {
                        drinks.Add(new FountainDrink
                        {
                            Size = size,
                            Flavor = flavor
                        });
                    }
                }

                return drinks;
            }
        }

        /// <summary>
        /// Gets all combo configurations on the menu.
        /// A combo includes an entree, a side, and a drink — each in their
        /// default configuration.
        /// </summary>
        public static IEnumerable<IMenuItem> Combos
        {
            get
            {
                var combos = new List<IMenuItem>();

                var defaultEntrees = DefaultEntreeTypes().ToList();
                var defaultSides = DefaultSideTypes().ToList();
                var defaultDrinks = DefaultDrinkTypes().ToList();

                foreach (var entreeFactory in defaultEntrees)
                {
                    foreach (var sideFactory in defaultSides)
                    {
                        foreach (var drinkFactory in defaultDrinks)
                        {
                            combos.Add(new Combo
                            {
                                SandwichChoice = entreeFactory(),
                                SideChoice = (Side)sideFactory(),
                                DrinkChoice = (Drink)drinkFactory()
                            });
                        }
                    }
                }

                return combos;
            }
        }

        /// <summary>
        /// Gets all menu items: entrees, sides, drinks, and combos.
        /// </summary>
        public static IEnumerable<IMenuItem> FullMenu =>
            Entrees.Concat(Sides).Concat(Drinks).Concat(Combos);

        /// <summary>
        /// Gets all ingredient types available for customization of entrees and salads.
        /// </summary>
        public static IEnumerable<IngredientItem> Ingredients
        {
            get
            {
                foreach (IngredientType type in Enum.GetValues(typeof(IngredientType)))
                {
                    yield return new IngredientItem(type, isDefault: false);
                }
            }
        }

        #region Helpers

        /// <summary>
        /// Gets a collection of all valid drink/entree sizes.
        /// </summary>
        private static IEnumerable<SizeType> AllSizes =>
            Enum.GetValues(typeof(SizeType)).Cast<SizeType>();

        /// <summary>
        /// Gets a collection of all available bread types.
        /// </summary>
        private static IEnumerable<BreadType> AllBreads =>
            Enum.GetValues(typeof(BreadType)).Cast<BreadType>();

        /// <summary>
        ///  Creates all valid bread and size combinations for a given entree type,
        /// </summary>
        /// <param name="factory">p</param>
        /// <returns>r</returns>
        private static IEnumerable<IMenuItem> CreateEntreesForType(Func<Entree> factory)
        {
            foreach (BreadType bread in AllBreads)
            {
                foreach (SizeType size in AllSizes)
                {
                    if (!IsValidBreadSizePair(bread, size))
                        continue;

                    var entree = factory();
                    entree.Bread = bread;
                    entree.Size = size;

                    yield return entree;
                }
            }
        }

        /// <summary>
        /// Determines whether a given bread/size pair is allowed,
        /// following the rules defined in <see cref="Entree"/>.
        /// </summary>
        /// <param name="bread">The chosen bread type.</param>
        /// <param name="size">The chosen entree size.</param>
        /// <returns>True if the pair is allowed; otherwise false.</returns>
        private static bool IsValidBreadSizePair(BreadType bread, SizeType size) => bread switch
        {
            BreadType.Wrap => size == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough =>
                size is SizeType.Small or SizeType.Medium,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Creates factories for each side in its default configuration.
        /// </summary>
        /// <returns>r</returns>
        private static IEnumerable<Func<Entree>> DefaultEntreeTypes()
        {
            yield return () => new ClubSub();
            yield return () => new ItalianSub();
            yield return () => new MediterraneanWrap();
            yield return () => new TurkeyCranberrySandwich();
            yield return () => new VeggieSandwich();
            yield return () => new CustomSandwich();
        }

        /// <summary>
        /// Creates factories for each side in its default configuration.
        /// </summary>
        /// <returns>r</returns>
        private static IEnumerable<Func<IMenuItem>> DefaultSideTypes()
        {
            yield return () => new SideSalad();
            yield return () => new Cookies();
        }

        /// <summary>
        /// Creates factories for drinks in their default
        /// </summary>
        /// <returns>used</returns>
        private static IEnumerable<Func<IMenuItem>> DefaultDrinkTypes()
        {
            yield return () => new IcedTea();
            yield return () => new Lemonade();
            yield return () => new FountainDrink();
        }

        #endregion
    }
}
