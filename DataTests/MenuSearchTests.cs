using System.Collections.Generic;
using System.Linq;
using SubHero.Data;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Enums;
using SubHero.Data.Sides;
using Xunit;

namespace SubHero.DataTests
{
    /// <summary>
    /// Contains unit tests for the <see cref="Menu.Search"/>, 
    /// <see cref="Menu.FilterByPrice"/>, and <see cref="Menu.FilterByCalories"/> methods.
    /// Uses a small, controlled in-memory sample list to ensure predictable behavior.
    /// </summary>
    public class MenuSearchTests
    {
        /// <summary>
        /// Sample menu items used for all tests.
        /// Includes drinks, an entrée, and a side to test search and filtering.
        /// </summary>
        private readonly List<IMenuItem> _sample = new()
        {
            new FountainDrink
            {
                DrinkSize = SizeType.Small,
                Flavor = FountainDrink.SodaType.Coke
            },
            new FountainDrink
            {
                DrinkSize = SizeType.Small,
                Flavor = FountainDrink.SodaType.CokeZero
            },
            new IcedTea
            {
                DrinkSize = SizeType.Medium,
                Sweet = true
            },
            new VeggieSandwich(),
            new SideSalad()
        };

        // ---------------- SEARCH TESTS ----------------

        /// <summary>
        /// Ensures that calling <see cref="Menu.Search"/> with null search terms
        /// returns all menu items.
        /// </summary>
        [Fact]
        public void SearchWithNullTermsReturnsAllItems()
        {
            var result = Menu.Search(_sample, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Ensures that calling <see cref="Menu.Search"/> with an empty string
        /// returns all menu items.
        /// </summary>
        [Fact]
        public void SearchWithEmptyTermsReturnsAllItems()
        {
            var result = Menu.Search(_sample, "").ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Verifies that search matching is case-insensitive
        /// and matches drink size + flavor text.
        /// </summary>
        [Fact]
        public void SearchIsCaseInsensitive()
        {
            var result = Menu.Search(_sample, "small coke").ToList();

            Assert.Contains(result, i =>
                i is FountainDrink fd &&
                fd.DrinkSize == SizeType.Small &&
                fd.Flavor == FountainDrink.SodaType.Coke);

            Assert.Contains(result, i =>
                i is FountainDrink fd &&
                fd.DrinkSize == SizeType.Small &&
                fd.Flavor == FountainDrink.SodaType.CokeZero);
        }

        /// <summary>
        /// Ensures that all search terms must match for an item to be returned.
        /// Only the medium iced tea should match "medium tea".
        /// </summary>
        [Fact]
        public void SearchRequiresAllTermsToMatch()
        {
            var result = Menu.Search(_sample, "medium tea").ToList();

            Assert.Single(result);
            Assert.IsType<IcedTea>(result[0]);
        }

        // ---------------- PRICE FILTER TESTS ----------------

        /// <summary>
        /// Confirms that calling <see cref="Menu.FilterByPrice"/> with null bounds
        /// returns the entire menu.
        /// </summary>
        [Fact]
        public void FilterByPriceNullValuesReturnsAllItems()
        {
            var result = Menu.FilterByPrice(_sample, null, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Ensures that if the minimum value is greater than the maximum,
        /// the bounds are swapped internally and valid results are returned.
        /// </summary>
        [Fact]
        public void FilterByPriceMinGreaterThanMaxSwapsValues()
        {
            var result = Menu.FilterByPrice(_sample, 10.0, 2.0).ToList();
            var expected = Menu.FilterByPrice(_sample, 2.0, 10.0).ToList();
            Assert.Equal(expected.Count, result.Count);
        }

        // ---------------- CALORIE FILTER TESTS ----------------

        /// <summary>
        /// Ensures that calling <see cref="Menu.FilterByCalories"/> with null bounds
        /// returns all menu items.
        /// </summary>
        [Fact]
        public void FilterByCaloriesNullValuesReturnsAllItems()
        {
            var result = Menu.FilterByCalories(_sample, null, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Confirms that when calorie min &gt; max, the values are swapped,
        /// resulting in the correct full set of items.
        /// </summary>
        [Fact]
        public void FilterByCaloriesMinGreaterThanMaxSwapsValues()
        {
            var result = Menu.FilterByCalories(_sample, 1000.0, 100.0).ToList();
            var expected = Menu.FilterByCalories(_sample, 100.0, 1000.0).ToList();
            Assert.Equal(expected.Count, result.Count);
        }

        /// <summary>
        /// Additional test ensuring that multiple search terms must match exactly one item.
        /// </summary>
        [Fact]
        public void SearchRequiresAllTermsToMatchSingleItem()
        {
            var result = Menu.Search(_sample, "medium tea").ToList();
            Assert.Single(result);
            Assert.IsType<IcedTea>(result[0]);
        }

        /// <summary>
        /// Duplicate null-term test ensuring consistent behavior 
        /// </summary>
        [Fact]
        public void Search_WithNullTermsReturnsAllItems()
        {
            var result = Menu.Search(_sample, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Duplicate case-insensitive test variant using enum casts.
        /// </summary>
        [Fact]
        public void Search_IsCaseInsensitive()
        {
            var result = Menu.Search(_sample, "small coke").ToList();

            Assert.Contains(result, i =>
                i is FountainDrink fd &&
                fd.DrinkSize == SizeType.Small &&
                fd.Flavor == (FountainDrink.SodaType)SodaFlavor.Coke);

            Assert.Contains(result, i =>
                i is FountainDrink fd &&
                fd.DrinkSize == SizeType.Small &&
                fd.Flavor == (FountainDrink.SodaType)SodaFlavor.CokeZero);
        }

        /// <summary>
        /// Ensures that null price bounds return all items.
        /// </summary>
        [Fact]
        public void FilterByPriceNullBoundsReturnsAll()
        {
            var result = Menu.FilterByPrice(_sample, null, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Ensures swapped price bounds still produce valid results.
        /// </summary>
        [Fact]
        public void FilterByPriceMinGreaterThanMaxSwapsBounds()
        {
            decimal high = _sample.Max(i => i.Price);
            decimal low = _sample.Min(i => i.Price);

            var result = Menu.FilterByPrice(_sample, (double?)high, (double?)low).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }

        /// <summary>
        /// Ensures that null calorie bounds return all menu items.
        /// </summary>
        [Fact]
        public void FilterByCaloriesNullBoundsReturnsAll()
        {
            var result = Menu.FilterByCalories(_sample, null, null).ToList();
            Assert.Equal(_sample.Count, result.Count);
        }
    }
}
