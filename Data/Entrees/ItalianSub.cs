using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents an Italian-inspired sub with layers of savory meats and cheeses.
    /// Supports bread type and size constraints per Milestone 2.
    /// </summary>
    public class ItalianSub
    {
        /// <summary>
        ///  Default bread = Hoagie
        /// </summary>
        private BreadType _bread = BreadType.Hoagie;
        /// <summary>
        /// default size medium
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Italian Sub";

        /// <summary>
        /// A short description of this menu item.
        /// </summary>
        public string Description => "An Italian-inspired sub with layers of savory meats and cheeses";

        /// <summary>Whether the sub includes salami (default true).</summary>
        public bool Salami { get; set; } = true;

        /// <summary>Whether the sub includes pepperoni (default true).</summary>
        public bool Pepperoni { get; set; } = true;

        /// <summary>Whether the sub includes ham (default true).</summary>
        public bool Ham { get; set; } = true;

        /// <summary>Whether the sub includes provolone cheese (default true).</summary>
        public bool ProvoloneCheese { get; set; } = true;

        /// <summary>Whether the sub includes cheddar cheese (default true).</summary>
        public bool CheddarCheese { get; set; } = true;

        /// <summary>Whether the sub includes lettuce (default true).</summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>Whether the sub includes tomato (default true).</summary>
        public bool Tomato { get; set; } = true;

        /// <summary>Whether the sub includes Italian dressing (default true).</summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>Whether the sub includes roasted red peppers (default true).</summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// Gets or sets the bread type.
        /// Default is <see cref="BreadType.Hoagie"/>.
        /// Invalid changes are ignored based on size/bread constraints.
        /// </summary>
        public BreadType Bread
        {
            get => _bread;
            set
            {
                if (IsBreadChangeAllowed(value, _size))
                {
                    _bread = value;

                    if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                        _size = SizeType.Medium;
                }
            }
        }

        /// <summary>
        /// Gets or sets the size of the sub.
        /// Default is <see cref="SizeType.Medium"/>.
        /// Invalid size changes are ignored based on bread/size constraints.
        /// </summary>
        public SizeType Size
        {
            get => _size;
            set
            {
                if (IsSizeChangeAllowed(_bread, value))
                {
                    _size = value;
                }
            }
        }

        /// <summary>
        /// Gets the price of the sub.
        /// Medium = $10.99.
        /// Small = $7.99 (-3.00), Large = $12.99 (+2.00).
        /// Bread choice does not affect price.
        /// </summary>
        public decimal Price => Size switch
        {
            SizeType.Small => 10.99m - 3.00m,
            SizeType.Medium => 10.99m,
            SizeType.Large => 10.99m + 2.00m,
            _ => 10.99m
        };

        /// <summary>
        /// Gets the total calories for the sub.
        /// Includes bread base, ingredient calories, and size scaling.
        /// <para>Base calories by bread:</para>
        /// <list type="bullet">
        ///   <item><description>Wrap: 220</description></item>
        ///   <item><description>Wheat: 250</description></item>
        ///   <item><description>Sourdough: 250</description></item>
        ///   <item><description>Hoagie: 290</description></item>
        /// </list>
        /// <para>Ingredient calories:</para>
        /// <list type="bullet">
        ///   <item><description>Salami: 120</description></item>
        ///   <item><description>Pepperoni: 90</description></item>
        ///   <item><description>Ham: 80</description></item>
        ///   <item><description>Provolone: 80</description></item>
        ///   <item><description>Cheddar: 80</description></item>
        ///   <item><description>Lettuce: 5</description></item>
        ///   <item><description>Tomato: 10</description></item>
        ///   <item><description>Italian dressing: 70</description></item>
        ///   <item><description>Roasted red peppers: 15</description></item>
        /// </list>
        /// <para>Size scaling:</para>
        /// <list type="bullet">
        ///   <item><description>Small: ×0.5</description></item>
        ///   <item><description>Medium: ×1.0</description></item>
        ///   <item><description>Large: ×1.5</description></item>
        /// </list>
        /// </summary>
        public uint Calories
        {
            get
            {
                int baseBread = Bread switch
                {
                    BreadType.Wrap => 220,
                    BreadType.Wheat => 250,
                    BreadType.Sourdough => 250,
                    BreadType.Hoagie => 290,
                    _ => 290
                };

                int total = baseBread;

                if (Salami) total += 120;
                if (Pepperoni) total += 90;
                if (Ham) total += 80;
                if (ProvoloneCheese) total += 80;
                if (CheddarCheese) total += 80;
                if (Lettuce) total += 5;
                if (Tomato) total += 10;
                if (ItalianDressing) total += 70;
                if (RoastedRedPeppers) total += 15;

                double scale = Size switch
                {
                    SizeType.Small => 0.5,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 1.5,
                    _ => 1.0
                };

                return (uint)Math.Round(total * scale);
            }
        }

        /// <summary>
        /// Gets preparation instructions.
        /// Ordering rules:
        /// <list type="number">
        ///   <item><description>If bread is not Wrap, include the size first.</description></item>
        ///   <item><description>If bread is not the default Hoagie, include "Use &lt;Bread&gt;".</description></item>
        ///   <item><description>Include "Hold ..." for excluded ingredients.</description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                if (Bread != BreadType.Hoagie)
                    info.Add("Use " + BreadDisplay(Bread));

                if (!Salami) info.Add("Hold Salami");
                if (!Pepperoni) info.Add("Hold Pepperoni");
                if (!Ham) info.Add("Hold Ham");
                if (!ProvoloneCheese) info.Add("Hold Provolone Cheese");
                if (!CheddarCheese) info.Add("Hold Cheddar Cheese");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");

                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="BreadType"/> value into a user-friendly display string.
        /// Returns "Wheat Bread", "Sourdough Bread", "Hoagie", or "Wrap".
        /// </summary>
        /// <param name="bread">The bread type value to convert</param>
        /// <returns>A formatted display string representing the bread type</returns>
        private static string BreadDisplay(BreadType bread) => bread switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => bread.ToString()
        };

        /// <summary>
        /// Determines whether changing the bread type is allowed based on the current size.
        /// </summary>
        /// <param name="newBread">The proposed new bread type.</param>
        /// <param name="currentSize">The current size of the item.</param>
        /// <returns>
        /// <c>true</c> if the bread change is permitted; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsBreadChangeAllowed(BreadType newBread, SizeType currentSize) => newBread switch
        {
            BreadType.Wrap => currentSize == SizeType.Medium,               // Wrap must be Medium
            BreadType.Wheat => currentSize != SizeType.Large,                // Wheat: Small/Medium only
            BreadType.Sourdough => currentSize != SizeType.Large,                // Sourdough: Small/Medium only
            BreadType.Hoagie => true,                                         // Hoagie: any size
            _ => true
        };

        /// <summary>
        /// Determines whether changing the size is allowed based on the current bread type.
        /// </summary>
        /// <param name="currentBread">The bread type currently in use.</param>
        /// <param name="newSize">The proposed new size.</param>
        /// <returns>
        /// <c>true</c> if the size change is permitted; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSizeChangeAllowed(BreadType currentBread, SizeType newSize) => currentBread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,                                // Wrap must be Medium
            BreadType.Wheat => newSize == SizeType.Small || newSize == SizeType.Medium,   // Wheat: Small/Medium only
            BreadType.Sourdough => newSize == SizeType.Small || newSize == SizeType.Medium,   // Sourdough: Small/Medium only
            BreadType.Hoagie => true,                                                      // Hoagie: any size
            _ => true
        };

    }
}
