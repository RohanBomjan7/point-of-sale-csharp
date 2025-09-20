using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubHero.Data
{
    /// <summary>
    /// Defines the common contract that all menu items (entrees, sides, and drinks) must implement.
    /// Provides basic identifying information, pricing, calorie content, and preparation instructions.
    /// </summary>
    public interface IMenuItem
    {
        /// <summary>
        /// Gets the display name of the menu item (e.g., "Club Sub", "Fountain Drink").
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets a short description of the menu item (e.g., "Classic club sandwich stacked high").
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Gets the current price of the menu item in US dollars.
        /// Pricing may vary based on size, included ingredients, or combo discounts.
        /// </summary>
        decimal Price { get; }

        /// <summary>
        /// Gets the total calorie count of the menu item.
        /// Includes base calories (e.g., bread, ounces) and any ingredient or customization adjustments.
        /// </summary>
        uint Calories { get; }

        /// <summary>
        /// Gets the preparation instructions for the menu item.
        /// This sequence describes customizations such as size, bread, flavor, and add/remove ingredient instructions.
        /// </summary>
        IEnumerable<string> PreparationInformation { get; }
    }
}

