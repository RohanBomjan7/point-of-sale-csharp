using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SubHero.Data;
using SubHero.Data.Drinks;
using SubHero.Data.Entrees;
using SubHero.Data.Ingredients;
using SubHero.Data.Sides;

namespace Website.Pages
{
    /// <summary>
    /// Page model for the Index (home) page.
    /// Provides access to all Sub Hero menu categories and
    /// supports searching and filtering.
    /// </summary>
    public class IndexModel : PageModel
    {
        /// <summary>
        /// Logger for diagnostic output.
        /// </summary>
        private readonly ILogger<IndexModel> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="IndexModel"/> class
        /// using the provided logger.
        /// </summary>
        /// <param name="logger">The logger used for diagnostic output.</param>
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        // -------- Search & filter inputs (bound from the form) --------

        /// <summary>
        /// Free-text search terms entered by the user.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public string? SearchTerms { get; set; }

        /// <summary>
        /// Minimum calories filter (inclusive), or null for no minimum.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public double? MinCalories { get; set; }

        /// <summary>
        /// Maximum calories filter (inclusive), or null for no maximum.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public double? MaxCalories { get; set; }

        /// <summary>
        /// Minimum price filter (inclusive), or null for no minimum.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public double? MinPrice { get; set; }

        /// <summary>
        /// Maximum price filter (inclusive), or null for no maximum.
        /// </summary>
        [BindProperty(SupportsGet = true)]
        public double? MaxPrice { get; set; }

        // -------- Filtered menu collections used by the view --------

        /// <summary>
        /// Filtered list of entrees to display.
        /// </summary>
        public IEnumerable<IMenuItem> Entrees { get; private set; } = Enumerable.Empty<IMenuItem>();

        /// <summary>
        /// Filtered list of sides to display.
        /// </summary>
        public IEnumerable<IMenuItem> Sides { get; private set; } = Enumerable.Empty<IMenuItem>();

        /// <summary>
        /// Filtered list of drinks to display.
        /// </summary>
        public IEnumerable<IMenuItem> Drinks { get; private set; } = Enumerable.Empty<IMenuItem>();

        /// <summary>
        /// Filtered list of combos to display.
        /// </summary>
        public IEnumerable<IMenuItem> Combos { get; private set; } = Enumerable.Empty<IMenuItem>();

        /// <summary>
        /// All results (all categories together) after filters.
        /// Not currently used by the view, but kept for debugging/extension.
        /// </summary>
        public IEnumerable<IMenuItem> Results { get; private set; } = Enumerable.Empty<IMenuItem>();

        /// <summary>
        /// Gets all available ingredients that can be displayed or used
        /// for custom sandwich-building in the UI.
        /// </summary>
        public IEnumerable<IngredientItem> Ingredients => Menu.Ingredients;

        /// <summary>
        /// Handles GET requests to the Index page.
        /// Applies search and filter criteria (if any) to the full menu
        /// and then splits results into categories.
        /// </summary>
        public void OnGet()
        {
            IEnumerable<IMenuItem> items = Menu.FullMenu;

            items = Menu.Search(items, SearchTerms);

            items = Menu.FilterByPrice(items, MinPrice, MaxPrice);

            items = Menu.FilterByCalories(items, MinCalories, MaxCalories);

            Results = items;

          
            Entrees = items.Where(i => i is Entree);
            Sides = items.Where(i => i is Side);
            Drinks = items.Where(i => i is Drink);
            Combos = items.Where(i => i is Combo);
        }
    }
}
