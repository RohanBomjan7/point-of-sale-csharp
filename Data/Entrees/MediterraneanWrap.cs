using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a vegetarian Mediterranean-style wrap.
    /// Supports configurable bread and size with enforced constraints.
    /// </summary>
    public class MediterraneanWrap
    {
        /// <summary>
        /// Per spec: wraps default to Wrap bread, 
        /// </summary>
        private BreadType _bread = BreadType.Wrap;

        /// <summary>
        /// and default size is Medium.
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// The name of this menu item.
        /// </summary>
        public string Name { get; } = "Mediterranean Wrap";

        /// <summary>
        /// A short description of this item.
        /// </summary>
        public string Description => "A vegetarian Mediterranean-style wrap";

        /// <summary>
        /// Gets or sets whether hummus is included. Defaults to <c>true</c>.
        /// </summary>
        public bool Hummus { get; set; } = true;

        /// <summary>
        /// Gets or sets whether feta cheese is included. Defaults to <c>true</c>.
        /// </summary>
        public bool FetaCheese { get; set; } = true;

        /// <summary>
        /// Gets or sets whether kalamata olives are included. Defaults to <c>true</c>.
        /// </summary>
        public bool KalamataOlives { get; set; } = true;

        /// <summary>
        /// Gets or sets whether cucumber is included. Defaults to <c>true</c>.
        /// </summary>
        public bool Cucumber { get; set; } = true;

        /// <summary>
        /// Gets or sets whether tomato is included. Defaults to <c>true</c>.
        /// </summary>
        public bool Tomato { get; set; } = true;

        /// <summary>
        /// Gets or sets whether Italian dressing is included. Defaults to <c>true</c>.
        /// </summary>
        public bool ItalianDressing { get; set; } = true;

        /// <summary>
        /// Gets or sets whether roasted red peppers are included. Defaults to <c>true</c>.
        /// </summary>
        public bool RoastedRedPeppers { get; set; } = true;

        /// <summary>
        /// Gets or sets whether avocado (non-default add-on) is included. Defaults to <c>false</c>.
        /// </summary>
        public bool Avocado { get; set; } = false;

        /// <summary>
        /// Gets or sets the bread choice. Default is <see cref="BreadType.Wrap"/>.
        /// Invalid bread changes (that violate size/bread rules) are ignored.
        /// If set to <see cref="BreadType.Wrap"/>, size is forced to <see cref="SizeType.Medium"/>.
        /// </summary>
        public BreadType Bread
        {
            get => _bread;
            set
            {
                if (IsBreadChangeAllowed(value, _size))
                {
                    _bread = value;

                    // Wrap must be Medium by rule.
                    if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                        _size = SizeType.Medium;
                }
                // else: ignore invalid bread change
            }
        }

        /// <summary>
        /// Gets or sets the size of the wrap. Default is <see cref="SizeType.Medium"/>.
        /// Invalid size changes (that violate size/bread rules) are ignored.
        /// </summary>
        public SizeType Size
        {
            get => _size;
            set
            {
                if (IsSizeChangeAllowed(_bread, value))
                    _size = value;
                // else: ignore invalid size change
            }
        }

        /// <summary>
        /// Gets the price of the wrap.
        /// Medium base price is $7.99 plus $1.00 if <see cref="Avocado"/> is included.
        /// Size adjustments relative to the medium price:
        /// <list type="bullet">
        ///   <item><description>Small: -$3.00</description></item>
        ///   <item><description>Medium: baseline</description></item>
        ///   <item><description>Large: +$2.00</description></item>
        /// </list>
        /// Bread choice does not affect price.
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal medium = 7.99m + (Avocado ? 1.00m : 0m);
                return Size switch
                {
                    SizeType.Small => medium - 3.00m,
                    SizeType.Medium => medium,
                    SizeType.Large => medium + 2.00m,
                    _ => medium
                };
            }
        }

        /// <summary>
        /// Gets the total calories of the wrap after applying bread base,
        /// included ingredient calories, and size scaling.
        /// <para>Base calories by bread:</para>
        /// <list type="bullet">
        ///   <item><description>Wrap: 220</description></item>
        ///   <item><description>Wheat: 250</description></item>
        ///   <item><description>Sourdough: 250</description></item>
        ///   <item><description>Hoagie: 290</description></item>
        /// </list>
        /// <para>Ingredient calories:</para>
        /// <list type="bullet">
        ///   <item><description>Hummus: 120</description></item>
        ///   <item><description>Feta cheese: 70</description></item>
        ///   <item><description>Kalamata olives: 15</description></item>
        ///   <item><description>Cucumber: 5</description></item>
        ///   <item><description>Tomato: 10</description></item>
        ///   <item><description>Italian dressing: 70</description></item>
        ///   <item><description>Roasted red peppers: 15</description></item>
        ///   <item><description>Avocado: 100 (if added)</description></item>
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
                    _ => 220
                };

                int total = baseBread;

                if (Hummus) total += 120;
                if (FetaCheese) total += 70;
                if (KalamataOlives) total += 15;
                if (Cucumber) total += 5;
                if (Tomato) total += 10;
                if (ItalianDressing) total += 70;
                if (RoastedRedPeppers) total += 15;
                if (Avocado) total += 100;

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
        ///   <item><description>If bread is not Wrap, include the size ("Small", "Medium", "Large") first.</description></item>
        ///   <item><description>If bread is not the default Wrap, include <c>"Use &lt;Bread&gt;"</c> next.</description></item>
        ///   <item><description>Then include "Hold ..." for excluded defaults and "Add ..." for added non-defaults.</description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                if (Bread != BreadType.Wrap)
                    info.Add("Use " + BreadDisplay(Bread));

                if (!Hummus) info.Add("Hold Hummus");
                if (!FetaCheese) info.Add("Hold Feta Cheese");
                if (!KalamataOlives) info.Add("Hold Kalamata Olives");
                if (!Cucumber) info.Add("Hold Cucumber");
                if (!Tomato) info.Add("Hold Tomato");
                if (!ItalianDressing) info.Add("Hold Italian Dressing");
                if (!RoastedRedPeppers) info.Add("Hold Roasted Red Peppers");
                if (Avocado) info.Add("Add Avocado");

                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="BreadType"/> into a display string per spec
        /// ("Wheat Bread", "Sourdough Bread", "Hoagie", or "Wrap").
        /// </summary>
        /// <param name="bread">The bread type to format.</param>
        /// <returns>A user-friendly display string for the bread type.</returns>
        private static string BreadDisplay(BreadType bread) => bread switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => bread.ToString()
        };

        /// <summary>
        /// Determines whether changing the bread type is allowed for the current size.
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
        /// Determines whether changing the size is allowed for the current bread type.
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

