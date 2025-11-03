using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SubHero.Data.Enums;
using SubHero.Data.Ingredients;

namespace SubHero.Data.Entrees
{
    /// <summary>
    /// Abstract base class for all sandwich/wrap/sub entrée items.
    /// Provides common behavior for bread choice, size, ingredients, price,
    /// calories, and preparation information, and supports data binding
    /// via <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class Entree : IMenuItem, INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises <see cref="PropertyChanged"/> for the specified property.
        /// Call from derived classes when a property value changes.
        /// </summary>
        /// <param name="name">The name of the property that changed.
        /// Filled automatically when omitted.</param>
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// Available size options based on the current <see cref="Bread"/> selection.
        /// </summary>
        public IEnumerable<SizeType> SizeOptions =>
           Enum.GetValues(typeof(SizeType)).Cast<SizeType>().Where(sz => IsSizeChangeAllowed(Bread, sz));

        /// <summary>
        /// Available bread options based on the current <see cref="Size"/> selection.
        /// </summary>
        public IEnumerable<BreadType> BreadOptions =>
             Enum.GetValues(typeof(BreadType)).Cast<BreadType>().Where(br => IsBreadChangeAllowed(br, Size));

        /// <summary>
        /// bread type
        /// </summary>
        private BreadType _bread;

        /// <summary>
        /// size
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Initializes a new <see cref="Entree"/> with the given default bread.
        /// </summary>
        /// <param name="defaultBread">The entree’s default bread.</param>
        protected Entree(BreadType defaultBread)
        {
            DefaultBread = defaultBread;
            _bread = defaultBread;
        }

        /// <summary>
        /// The default bread for this entrée (used for preparation text).
        /// </summary>
        public BreadType DefaultBread { get; }

        /// <summary>
        /// The current bread choice. Invalid changes are ignored.
        /// If set to <see cref="BreadType.Wrap"/>, <see cref="Size"/> is forced to
        /// <see cref="SizeType.Medium"/>.
        /// </summary>
        public BreadType Bread
        {
            get => _bread;
            set
            {
                if (_bread == value) return;

                // reject illegal bread/size combinations
                if (!IsBreadChangeAllowed(value, _size)) return;

                _bread = value;

                // If Wrap, force Medium size (only legal size for Wrap)
                if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                {
                    _size = SizeType.Medium;
                    OnPropertyChanged(nameof(Size));
                    OnPropertyChanged(nameof(BreadOptions));
                }

                OnPropertyChanged();                        // Bread
                OnPropertyChanged(nameof(SizeOptions));     // options changed
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// The current size. Invalid changes are ignored.
        /// </summary>
        public SizeType Size
        {
            get => _size;
            set
            {
                if (_size == value) return;

                // reject illegal size/bread combinations
                if (!IsSizeChangeAllowed(_bread, value)) return;

                _size = value;

                OnPropertyChanged();                        // Size
                OnPropertyChanged(nameof(BreadOptions));    // options changed
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>Display name for the entrée.</summary>
        public abstract string Name { get; }

        /// <summary>Human-readable description for the entrée.</summary>
        public abstract string Description { get; }

        /// <summary>
        /// The ingredients in this entrée, keyed by <see cref="IngredientType"/>.
        /// Each <see cref="IngredientItem"/> tracks whether it’s included by default
        /// and whether it is currently included.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>
        /// Medium size baseline price; derived classes must provide this.
        /// </summary>
        protected abstract decimal MediumBasePrice { get; }

        protected virtual decimal AddedIngredientsCost =>
        Ingredients.Values.Where(i => i.Included && !i.Default).Sum(i => i.UnitCost);

        /// <summary>
        /// Price adjusted by <see cref="Size"/>:
        /// Small = Medium − 3.00; Medium = base; Large = Medium + 2.00.
        /// </summary>
        public decimal Price => (Size switch
        {
            SizeType.Small => MediumBasePrice - 3.00m,
            SizeType.Medium => MediumBasePrice,
            SizeType.Large => MediumBasePrice + 2.00m,
            _ => MediumBasePrice
        }) + AddedIngredientsCost;

        /// <summary>
        /// Calories contributed by the selected <see cref="Bread"/> before ingredients.
        /// </summary>
        protected virtual int BreadBaseCalories => Bread switch
        {
            BreadType.Wrap => 220,
            BreadType.Wheat or BreadType.Sourdough => 250,
            BreadType.Hoagie => 290,
            _ => 250
        };

        /// <summary>
        /// Total calories (bread + included ingredients) scaled by size:
        /// Small ×0.5, Medium ×1.0, Large ×1.5.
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
        /// Preparation instructions (used by the order summary):
        /// • If bread is not the default, “Use &lt;Bread&gt;”  
        /// • If bread is not Wrap, include the size (Small/Medium/Large)  
        /// • “Hold …” for default ingredients that were removed  
        /// • “Add …” for non-default ingredients that were added
        /// </summary>
        public virtual IEnumerable<string> PreparationInformation
        {
            get
            {
                var info = new List<string>();

                if (Bread != DefaultBread)
                    info.Add("Use " + BreadDisplay(Bread));

                if (Bread != BreadType.Wrap)
                    info.Add(Size.ToString());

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
        /// eturns whether a bread choice is valid for a given size.
        /// </summary>
        /// <param name="newBread">bread</param>
        /// <param name="size">new size</param>
        /// <returns>b</returns>
        protected static bool IsBreadChangeAllowed(BreadType newBread, SizeType size) => newBread switch
        {
            BreadType.Wrap => size == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough => size != SizeType.Large,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Returns whether a size choice is valid for a given bread.
        /// </summary>
        /// <param name="bread">current bread</param>
        /// <param name="newSize">proposed size</param>
        /// <returns>s</returns>
        protected static bool IsSizeChangeAllowed(BreadType bread, SizeType newSize) => bread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough => newSize is SizeType.Small or SizeType.Medium,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Converts a <see cref="BreadType"/> to a friendly display string.
        /// </summary>
        /// <param name="b">bread type</param>
        /// <returns>s</returns>
        protected static string BreadDisplay(BreadType b) => b switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => b.ToString()
        };

        // 1) Wire-up once for every IngredientItem
        private void OnIngredientChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IngredientItem.Included))
            {
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        // 2a) Add/replace the whole set at once (nice for constructors)
        protected void SetIngredients(IEnumerable<(IngredientType type, bool isDefault)> items)
        {
            Ingredients.Clear();

            foreach (var (type, isDefault) in items)
            {
                var ing = new IngredientItem(type, isDefault); // starts Included = isDefault
                ing.PropertyChanged += OnIngredientChanged;
                Ingredients[type] = ing;
            }

            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }

        // 2b) Or add one at a time
        protected void AddIngredient(IngredientType type, bool isDefault)
        {
            var ing = new IngredientItem(type, isDefault);
            ing.PropertyChanged += OnIngredientChanged;
            Ingredients[type] = ing;

            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }
        public Array SizeOption => Enum.GetValues(typeof(SizeType));
        public Array BreadOption=> Enum.GetValues(typeof(BreadType));

        /// <summary>
        /// Returns the display name for list controls.
        /// </summary>
        /// <returns>s</returns>
        public override string ToString() => Name;
    }
}
