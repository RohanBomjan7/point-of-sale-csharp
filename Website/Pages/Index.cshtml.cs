using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SubHero.Data;
using SubHero.Data.Ingredients;

namespace Website.Pages
{
    /// <summary>
    /// Page model for the Index (home) page.
    /// Provides access to all SubHero menu categories for display.
    /// </summary>
    public class IndexModel : PageModel
    {
        /// <summary>
        /// logger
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

        /// <summary>
        /// Handles GET requests to the Index page.
        /// Called automatically when the page is loaded.
        /// </summary>
        public void OnGet()
        {
        }

        /// <summary>
        /// Gets the full list of entrée items available on the menu.
        /// </summary>
        public IEnumerable<IMenuItem> Entrees => Menu.Entrees;

        /// <summary>
        /// Gets the list of all side item configurations.
        /// </summary>
        public IEnumerable<IMenuItem> Sides => Menu.Sides;

        /// <summary>
        /// Gets all drink configurations, including sizes and flavors.
        /// </summary>
        public IEnumerable<IMenuItem> Drinks => Menu.Drinks;

        /// <summary>
        /// Gets all default combo configurations on the menu.
        /// </summary>
        public IEnumerable<IMenuItem> Combos => Menu.Combos;

        /// <summary>
        /// Gets all available ingredients that can be displayed or used
        /// for custom sandwich-building in the UI.
        /// </summary>
        public IEnumerable<IngredientItem> Ingredients => Menu.Ingredients;
    }
}
