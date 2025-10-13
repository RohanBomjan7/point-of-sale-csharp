using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Abstract base class for all sandwich, wrap, and sub entree items.
    /// Provides common functionality for bread choice, size, ingredient tracking,
    /// price calculation, calorie calculation, and preparation information.
    /// </summary>
    public abstract class Entree : IMenuItem
    {
        /// <summary>
        /// default type bread
        /// </summary>
        private BreadType _bread;
        /// <summary>
        /// default size
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Initializes a new instance of the <see cref="Entree"/> class
        /// with the specified default bread type.
        /// </summary>
        /// <param name="defaultBread">The default bread type for the entree.</param>
        protected Entree(BreadType defaultBread)
        {
            DefaultBread = defaultBread;
            _bread = defaultBread;
        }

        /// <summary>
        /// Gets the default bread choice for this entree.
        /// </summary>
        public BreadType DefaultBread { get; }

        /// <summary>
        /// Gets or sets the current bread choice for this entree.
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
                    if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                        _size = SizeType.Medium;
                }
            }
        }

        /// <summary>
        /// Gets or sets the current size of this entree.
        /// Bread/size constraints are enforced; invalid changes are ignored.
        /// </summary>
        public SizeType Size
        {
            get => _size;
            set
            {
                if (IsSizeChangeAllowed(_bread, value))
                    _size = value;
            }
        }

        /// <summary>
        /// Gets the display name of this entree.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Gets a short description of this entree.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// Gets the dictionary of ingredients for this entree.
        /// Keys are <see cref="IngredientType"/> values; values are <see cref="IngredientItem"/> instances.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>
        /// Gets the medium baseline price of the entree.
        /// Derived classes override this property to provide their own base price.
        /// Size scaling (−$3 for Small, +$2 for Large) is applied by <see cref="Price"/>.
        /// </summary>
        protected abstract decimal MediumBasePrice { get; }

        /// <summary>
        /// Gets the total price of the entree based on its size.
        /// </summary>
        public virtual decimal Price => Size switch
        {
            SizeType.Small => MediumBasePrice - 3.00m,
            SizeType.Medium => MediumBasePrice,
            SizeType.Large => MediumBasePrice + 2.00m,
            _ => MediumBasePrice
        };

        /// <summary>
        /// Gets the base calories contributed by the bread choice before adding ingredients.
        /// </summary>
        protected virtual int BreadBaseCalories => Bread switch
        {
            BreadType.Wrap => 220,
            BreadType.Wheat or BreadType.Sourdough => 250,
            BreadType.Hoagie => 290,
            _ => 250
        };

        /// <summary>
        /// Gets the total calories of the entree, including bread and included ingredients,
        /// scaled by size (Small ×0.5, Medium ×1.0, Large ×1.5).
        /// </summary>
        public virtual uint Calories
        {
            get
            {
                int total = BreadBaseCalories +
                            Ingredients.Values.Where(i => i.Included).Sum(i => (int)i.Calories);

                double scale = Size switch
                {
                    SizeType.Small => 0.5,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 1.5,
                    _ => 1.0
                };
                return (uint)Math.Floor(total * scale);
            }
        }

        /// <summary>
        /// Gets preparation instructions for this entree.
        /// Includes size (if bread is not Wrap), bread override (if not the default),
        /// and "Add ..." or "Hold ..." instructions for ingredients.
        /// </summary>
        public virtual IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                // 1) Bread override FIRST (if not the default for this entree)
                if (Bread != DefaultBread)
                    info.Add("Use " + BreadDisplay(Bread));

                // 2) Size SECOND (only when bread != Wrap)
                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

                // 3) Then add hold/add instructions for ingredients
                foreach (var ing in Ingredients.Values)
                {
                    if (!ing.Included && ing.Default)
                        info.Add("Hold " + ing.Name);
                    else if (ing.Included && !ing.Default)
                        info.Add("Add " + ing.Name);
                }

                return info;
            }
        }


        /// <summary>
        /// Determines whether changing to the specified bread is allowed
        /// given the current size rules.
        /// </summary>
        /// <param name="newBread">The proposed bread type.</param>
        /// <param name="size">The current size.</param>
        /// <returns><c>true</c> if the change is allowed; otherwise <c>false</c>.</returns>
        protected static bool IsBreadChangeAllowed(BreadType newBread, SizeType size) => newBread switch
        {
            BreadType.Wrap => size == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough => size != SizeType.Large,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Determines whether changing to the specified size is allowed
        /// given the current bread rules.
        /// </summary>
        /// <param name="bread">The current bread type.</param>
        /// <param name="newSize">The proposed size.</param>
        /// <returns><c>true</c> if the change is allowed; otherwise <c>false</c>.</returns>
        protected static bool IsSizeChangeAllowed(BreadType bread, SizeType newSize) => bread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough => newSize == SizeType.Small || newSize == SizeType.Medium,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Converts a <see cref="BreadType"/> into a user-friendly display string
        /// (e.g., "Wheat Bread", "Sourdough Bread", "Hoagie", "Wrap").
        /// </summary>
        /// <param name="b">The bread type to display.</param>
        /// <returns>A formatted string representing the bread type.</returns>
        protected static string BreadDisplay(BreadType b) => b switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => b.ToString()
        };

        /// <summary>
        /// Returns the display name of this menu item for the GUI lists
        /// </summary>
        /// <returns>s</returns>
        public override string ToString() => Name;
    }
}

