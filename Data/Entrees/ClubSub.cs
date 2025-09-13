using System;
using System.Collections.Generic;
using SubHero.Data.Enums;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Classic club sandwich stacked high, with configurable bread and size.
    /// Implements ingredient customizations, price adjustments, and calorie scaling.
    /// </summary>
    public class ClubSub
    {
        /// <summary>
        /// This is a "sub": default bread is Hoagie.
        /// </summary>
        private BreadType _bread = BreadType.Hoagie;

        /// <summary>
        /// default size
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// The display name of this menu item.
        /// </summary>
        public string Name { get; } = "Club Sub";

        /// <summary>
        /// A short description of this menu item.
        /// </summary>
        public string Description => "Classic club sandwich stacked high";

        /// <summary>Gets or sets whether turkey is included. Defaults to <c>true</c>.</summary>
        public bool Turkey { get; set; } = true;

        /// <summary>Gets or sets whether ham is included. Defaults to <c>true</c>.</summary>
        public bool Ham { get; set; } = true;

        /// <summary>Gets or sets whether bacon is included. Defaults to <c>true</c>.</summary>
        public bool Bacon { get; set; } = true;

        /// <summary>Gets or sets whether cheddar cheese is included. Defaults to <c>true</c>.</summary>
        public bool CheddarCheese { get; set; } = true;

        /// <summary>Gets or sets whether chipotle mayo is included. Defaults to <c>true</c>.</summary>
        public bool ChipotleMayo { get; set; } = true;

        /// <summary>Gets or sets whether lettuce is included. Defaults to <c>true</c>.</summary>
        public bool Lettuce { get; set; } = true;

        /// <summary>Gets or sets whether tomato is included. Defaults to <c>true</c>.</summary>
        public bool Tomato { get; set; } = true;

        /// <summary>Gets or sets whether red onion is included. Defaults to <c>true</c>.</summary>
        public bool RedOnion { get; set; } = true;

        /// <summary>Gets or sets whether Swiss cheese is added (non-default). Defaults to <c>false</c>.</summary>
        public bool SwissCheese { get; set; } = false;

        /// <summary>Gets or sets whether avocado is added (non-default). Defaults to <c>false</c>.</summary>
        public bool Avocado { get; set; } = false;

        /// <summary>
        /// Gets or sets the bread choice. Default is <see cref="BreadType.Hoagie"/>.
        /// Bread/size constraints are enforced; invalid changes are ignored.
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
                    // Wrap must always be Medium
                    if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                        _size = SizeType.Medium;
                }
                // else: invalid bread change ignored
            }
        }

        /// <summary>
        /// Gets or sets the size of the sandwich. Default is <see cref="SizeType.Medium"/>.
        /// Bread/size constraints are enforced; invalid changes are ignored.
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
                // else: invalid size change ignored
            }
        }

        /// <summary>
        /// Gets the price of the sandwich.
        /// <para>Medium baseline: $8.99.</para>
        /// <para>Adjustments:</para>
        /// <list type="bullet">
        ///   <item><description>+ $1.00 if both cheeses (Swiss and Cheddar)</description></item>
        ///   <item><description>+ $1.00 if avocado added</description></item>
        ///   <item><description>Small: - $3.00 from medium</description></item>
        ///   <item><description>Large: + $2.00 from medium</description></item>
        /// </list>
        /// Bread choice does not affect price.
        /// </summary>
        public decimal Price
        {
            get
            {
                decimal medium = 8.99m;

                if (SwissCheese && CheddarCheese) medium += 1.00m;
                if (Avocado) medium += 1.00m;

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
        /// Gets the calorie count of the sandwich.
        /// Includes bread base + ingredients, then scaled by size.
        /// <para>Base bread calories:</para>
        /// <list type="bullet">
        ///   <item><description>Wrap: 220</description></item>
        ///   <item><description>Wheat: 250</description></item>
        ///   <item><description>Sourdough: 250</description></item>
        ///   <item><description>Hoagie: 290</description></item>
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

                if (Turkey) total += 80;
                if (Ham) total += 80;
                if (Bacon) total += 100;
                if (CheddarCheese) total += 80;
                if (SwissCheese) total += 80;
                if (ChipotleMayo) total += 100;
                if (Lettuce) total += 5;
                if (Tomato) total += 10;
                if (RedOnion) total += 5;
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
        /// Gets preparation instructions for the sandwich.
        /// <list type="number">
        ///   <item><description>If bread is not Wrap, include size first.</description></item>
        ///   <item><description>If bread is not Hoagie (default), include "Use &lt;Bread&gt;".</description></item>
        ///   <item><description>Add "Hold ..." for excluded defaults.</description></item>
        ///   <item><description>Add "Add ..." for optional non-defaults (Swiss cheese, avocado).</description></item>
        /// </list>
        /// </summary>
        public IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != BreadType.Wrap) info.Add(Size.ToString());
                if (Bread != BreadType.Hoagie) info.Add("Use " + BreadDisplay(Bread));

                if (!Turkey) info.Add("Hold Turkey");
                if (!Ham) info.Add("Hold Ham");
                if (!Bacon) info.Add("Hold Bacon");
                if (!CheddarCheese) info.Add("Hold Cheddar Cheese");
                if (!ChipotleMayo) info.Add("Hold Chipotle Mayo");
                if (!Lettuce) info.Add("Hold Lettuce");
                if (!Tomato) info.Add("Hold Tomato");
                if (!RedOnion) info.Add("Hold Red Onion");

                if (SwissCheese) info.Add("Add Swiss Cheese");
                if (Avocado) info.Add("Add Avocado");

                return info;
            }
        }

        /// <summary>
        /// Converts a bread type into a display string per spec
        /// ("Wheat Bread", "Sourdough Bread", "Hoagie", "Wrap").
        /// </summary>
        /// <param name="bread">The bread type to convert.</param>
        /// <returns>A user-friendly display string.</returns>
        private static string BreadDisplay(BreadType bread) => bread switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => bread.ToString()
        };

        /// <summary>
        /// Determines whether a bread change is allowed given the current size.
        /// </summary>
        /// <param name="newBread">The proposed bread type.</param>
        /// <param name="currentSize">The current size of the item.</param>
        /// <returns><c>true</c> if the bread change is permitted; otherwise, <c>false</c>.</returns>
        private static bool IsBreadChangeAllowed(BreadType newBread, SizeType currentSize) => newBread switch
        {
            BreadType.Wrap => currentSize == SizeType.Medium,                              // Wrap must be Medium
            BreadType.Wheat => currentSize != SizeType.Large,                              // Wheat: Small/Medium
            BreadType.Sourdough => currentSize != SizeType.Large,                          // Sourdough: Small/Medium
            BreadType.Hoagie => true,                                                      // Hoagie: any size
            _ => true
        };

        /// <summary>
        /// Determines whether a size change is allowed given the current bread.
        /// </summary>
        /// <param name="currentBread">The bread type currently in use.</param>
        /// <param name="newSize">The proposed size.</param>
        /// <returns><c>true</c> if the size change is permitted; otherwise, <c>false</c>.</returns>
        private static bool IsSizeChangeAllowed(BreadType currentBread, SizeType newSize) => currentBread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,                                  // Wrap must be Medium
            BreadType.Wheat => newSize == SizeType.Small || newSize == SizeType.Medium,    // Wheat: Small/Medium
            BreadType.Sourdough => newSize == SizeType.Small || newSize == SizeType.Medium,// Sourdough: Small/Medium
            BreadType.Hoagie => true,                                                      // Hoagie: any size
            _ => true
        };
    }
}

