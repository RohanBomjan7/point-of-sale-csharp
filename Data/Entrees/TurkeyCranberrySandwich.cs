using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Represents a festive sandwich with turkey, cranberry sauce, and cream cheese.
    /// Supports configurable bread and size with enforced constraints.
    /// </summary>
    public class TurkeyCranberrySandwich
    {
        /// <summary>
        ///  Sandwich default bread: Wheaat
        /// </summary>
        private BreadType _bread = BreadType.Wheat;
        /// <summary>
        /// default size: Medium
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// The menu name of this item.
        /// </summary>
        public string Name { get; } = "Turkey Cranberry Sandwich";

        /// <summary>
        /// A short description of this item.
        /// </summary>
        public string Description => "A festive sandwich with turkey, cranberry sauce, and cream cheese";

        /// <summary>
        /// Gets or sets whether turkey is included.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool Turkey { get; set; } = true;

        /// <summary>
        /// Gets or sets whether cranberry sauce is included.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool CranberrySauce { get; set; } = true;

        /// <summary>
        /// Gets or sets whether cream cheese is included.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool CreamCheese { get; set; } = true;

        /// <summary>
        /// Gets or sets whether red onion is included.
        /// Defaults to <c>true</c>.
        /// </summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>
        /// Gets or sets whether provolone cheese (non-default) is added.
        /// Defaults to <c>false</c>.
        /// </summary>
        public bool ProvoloneCheese { get; set; } = false;

        /// <summary>
        /// Gets or sets the bread choice.
        /// Default is <see cref="BreadType.Wheat"/>.
        /// Invalid bread changes (that violate size/bread rules) are ignored.
        /// If set to <see cref="BreadType.Wrap"/>, size will be forced to <see cref="SizeType.Medium"/>.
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
        /// Gets or sets the size of the sandwich.
        /// Default is <see cref="SizeType.Medium"/>.
        /// Invalid size changes (that violate size/bread rules) are ignored.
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
                // else: ignore invalid size change
            }
        }

        /// <summary>
        /// Gets the price of the sandwich.
        /// Medium base price is $8.49 plus $1.00 if both cheeses are present
        /// (<see cref="CreamCheese"/> and <see cref="ProvoloneCheese"/> are both <c>true</c>).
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
                decimal medium = 8.49m + ((CreamCheese && ProvoloneCheese) ? 1.00m : 0m);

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
        /// Gets the total calories of the sandwich after applying bread base,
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
        ///   <item><description>Turkey: 80</description></item>
        ///   <item><description>Cranberry sauce: 120</description></item>
        ///   <item><description>Cream cheese: 150</description></item>
        ///   <item><description>Red onion: 5</description></item>
        ///   <item><description>Provolone cheese: 80</description></item>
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
                    _ => 250
                };

                int total = baseBread;

                if (Turkey) total += 80;
                if (CranberrySauce) total += 120;
                if (CreamCheese) total += 150;
                if (RedOnion) total += 5;
                if (ProvoloneCheese) total += 80;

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
        ///   <item><description>If bread is not the default Wheat, include <c>"Use &lt;Bread&gt;"</c> next.</description></item>
        ///   <item><description>Then include "Hold ..." for excluded default ingredients and "Add ..." for added non-default ingredients.</description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                if (Bread != BreadType.Wheat)
                    info.Add("Use " + BreadDisplay(Bread));

                if (!Turkey) info.Add("Hold Turkey");
                if (!CranberrySauce) info.Add("Hold Cranberry Sauce");
                if (!CreamCheese) info.Add("Hold Cream Cheese");
                if (!RedOnion) info.Add("Hold Red Onion");
                if (ProvoloneCheese) info.Add("Add Provolone Cheese");

                return info;
            }
        }

        /// <summary>
        /// Converts a <see cref="BreadType"/> into a display string per spec
        /// ("Wheat Bread", "Sourdough Bread", "Hoagie", or "Wrap").
        /// </summary>
        /// <param name="bread">The bread type.</param>
        /// <returns>A user-friendly display string for the bread.</returns>
        private static string BreadDisplay(BreadType bread) => bread switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => bread.ToString()
        };

        /// <summary>
        /// Determines whether changing to a new bread is permitted for the current size.
        /// </summary>
        /// <param name="newBread">The proposed bread.</param>
        /// <param name="currentSize">The current size.</param>
        /// <returns><c>true</c> if the change is allowed; otherwise, <c>false</c>.</returns>
        private static bool IsBreadChangeAllowed(BreadType newBread, SizeType currentSize) => newBread switch
        {
            BreadType.Wrap => currentSize == SizeType.Medium,          // Wrap must be Medium
            BreadType.Wheat => currentSize != SizeType.Large,           // Wheat: Small/Medium only
            BreadType.Sourdough => currentSize != SizeType.Large,           // Sourdough: Small/Medium only
            BreadType.Hoagie => true,                                    // Hoagie: any size
            _ => true
        };

        /// <summary>
        /// Determines whether changing to a new size is permitted for the current bread.
        /// </summary>
        /// <param name="currentBread">The current bread.</param>
        /// <param name="newSize">The proposed size.</param>
        /// <returns><c>true</c> if the change is allowed; otherwise, <c>false</c>.</returns>
        private static bool IsSizeChangeAllowed(BreadType currentBread, SizeType newSize) => currentBread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,                      // Wrap must be Medium
            BreadType.Wheat => newSize == SizeType.Small || newSize == SizeType.Medium,
            BreadType.Sourdough => newSize == SizeType.Small || newSize == SizeType.Medium,
            BreadType.Hoagie => true,                                            // Hoagie: any size
            _ => true
        };
    }
}

