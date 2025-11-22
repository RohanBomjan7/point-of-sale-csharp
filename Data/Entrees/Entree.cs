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
    /// Provides common behavior for bread choice, size, ingredients, price, calories,
    /// and preparation information, and supports data binding via <see cref="INotifyPropertyChanged"/>.
    /// </summary>
    public abstract class Entree : IMenuItem, INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises <see cref="PropertyChanged"/> for the property named <paramref name="n"/>.
        /// </summary>
        /// <param name="n">The property name.</param>
        protected void OnPC(string n) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        /// <summary>
        /// Raises <see cref="PropertyChanged"/> for the specified property.
        /// Call from derived classes when a property value changes.
        /// </summary>
        /// <param name="name">
        /// The name of the property that changed. Filled automatically when omitted.
        /// </param>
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
        /// All ingredients that this entrée type can use, ordered by name.
        /// </summary>
        public IEnumerable<IngredientItem> PossibleIngredients =>
            Ingredients.Values.OrderBy(i => i.Name);

        /// <summary>
        /// The current bread selection.
        /// </summary>
        private BreadType _bread;

        /// <summary>
        /// The current size selection (defaults to <see cref="SizeType.Medium"/>).
        /// </summary>
        private SizeType _size = SizeType.Medium;

        /// <summary>
        /// Initializes a new <see cref="Entree"/> with the given default bread.
        /// </summary>
        /// <param name="defaultBread">The entrée’s default bread.</param>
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

                if (!IsBreadChangeAllowed(value, _size)) return;

                _bread = value;

                if (_bread == BreadType.Wrap && _size != SizeType.Medium)
                {
                    _size = SizeType.Medium;
                    OnPropertyChanged(nameof(Size));
                    OnPropertyChanged(nameof(BreadOptions));
                }

                OnPropertyChanged();                        // Bread
                OnPropertyChanged(nameof(SizeOptions));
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

                if (!IsSizeChangeAllowed(_bread, value)) return;

                _size = value;

                OnPropertyChanged();                        // Size
                OnPropertyChanged(nameof(BreadOptions));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
                OnPropertyChanged(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Display name for the entrée.
        /// </summary>
        public abstract string Name { get; }

        /// <summary>
        /// Human-readable description for the entrée.
        /// </summary>
        public abstract string Description { get; }

        /// <summary>
        /// The ingredients in this entrée, keyed by <see cref="IngredientType"/>.
        /// Each <see cref="IngredientItem"/> tracks whether it’s included by default
        /// and whether it is currently included.
        /// </summary>
        public Dictionary<IngredientType, IngredientItem> Ingredients { get; } = new();

        /// <summary>
        /// Convenience alias for the ingredient map that some derived classes may use.
        /// </summary>
        protected readonly Dictionary<IngredientType, IngredientItem> Ingredient = new();

        /// <summary>
        /// Medium size baseline price; derived classes must provide this.
        /// </summary>
        protected abstract decimal MediumBasePrice { get; }

        /// <summary>
        /// Total added cost for non-default ingredients that are included.
        /// </summary>
        protected virtual decimal AddedIngredientsCost =>
            Ingredients.Values.Where(i => i.Included && !i.Default).Sum(i => i.UnitCost);

        /// <summary>
        /// Price adjusted by <see cref="Size"/> plus <see cref="AddedIngredientsCost"/>.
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
            BreadType.Wheat => 250,
            BreadType.Sourdough => 270,
            BreadType.Hoagie => 285,
            _ => 250
        };

        /// <summary>
        /// Total calories (bread + included ingredients) scaled by size:
        /// Small × 0.5, Medium × 1.0, Large × 1.5.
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
        /// Preparation instructions describing how to prepare this entrée.
        /// </summary>
        /// <remarks>
        /// Instructions include:
        /// <list type="bullet">
        /// <item><description>If bread is not the default, “Use &lt;Bread&gt;”.</description></item>
        /// <item><description>If bread is not Wrap, include the size (Small/Medium/Large).</description></item>
        /// <item><description>“Hold …” for default ingredients that were removed.</description></item>
        /// <item><description>“Add …” for non-default ingredients that were added.</description></item>
        /// </list>
        /// </remarks>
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
        /// Returns whether a bread choice is valid for a given size.
        /// </summary>
        /// <param name="newBread">The proposed bread.</param>
        /// <param name="size">The current or proposed size.</param>
        /// <returns><see langword="true"/> if the combination is allowed; otherwise <see langword="false"/>.</returns>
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
        /// <param name="bread">The current bread.</param>
        /// <param name="newSize">The proposed size.</param>
        /// <returns><see langword="true"/> if the combination is allowed; otherwise <see langword="false"/>.</returns>
        protected static bool IsSizeChangeAllowed(BreadType bread, SizeType newSize) => bread switch
        {
            BreadType.Wrap => newSize == SizeType.Medium,
            BreadType.Wheat or BreadType.Sourdough => newSize is SizeType.Small or SizeType.Medium,
            BreadType.Hoagie => true,
            _ => true
        };

        /// <summary>
        /// Converts a <see cref="BreadType"/> value to a user-friendly display string.
        /// </summary>
        /// <param name="b">The bread type.</param>
        /// <returns>A user-friendly display name.</returns>
        protected static string BreadDisplay(BreadType b) => b switch
        {
            BreadType.Wheat => "Wheat Bread",
            BreadType.Sourdough => "Sourdough Bread",
            BreadType.Hoagie => "Hoagie",
            BreadType.Wrap => "Wrap",
            _ => b.ToString()
        };

        /// <summary>
        /// Handles ingredient property changes and propagates them to entrée-level
        /// </summary>
        /// <param name="sender">s</param>
        /// <param name="e">e</param>
        private void OnIngredientChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IngredientItem.Included))
            {
                OnPropertyChanged(nameof(PreparationInformation));
                OnPropertyChanged(nameof(Price));
                OnPropertyChanged(nameof(Calories));
            }
        }

        /// <summary>
        /// Replaces the entire ingredient set at once and wires change notifications.
        /// </summary>
        /// <param name="items">Pairs of ingredient type and whether it is a default inclusion.</param>
        protected void SetIngredients(IEnumerable<(IngredientType type, bool isDefault)> items)
        {
            foreach (var old in Ingredients.Values)
                old.PropertyChanged -= OnIngredientChanged;

            Ingredients.Clear();

            foreach (var (type, isDefault) in items)
            {
                var ing = new IngredientItem(type, isDefault);
                ing.PropertyChanged += OnIngredientChanged;
                Ingredients[type] = ing;
            }

            OnPropertyChanged(nameof(PossibleIngredients));
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }

        /// <summary>
        /// Adds or replaces a single ingredient and wires change notifications.
        /// </summary>
        /// <param name="t">The ingredient type.</param>
        /// <param name="isDefault">Whether the ingredient is a default inclusion.</param>
        /// <param name="included">Whether the ingredient is currently included.</param>
        protected void AddIngredient(IngredientType t, bool isDefault, bool included)
        {
            if (Ingredients.TryGetValue(t, out var existing))
                existing.PropertyChanged -= OnIngredientChanged;

            var item = new IngredientItem(t, isDefault) { Included = included };
            item.PropertyChanged += OnIngredientChanged;
            Ingredients[t] = item;

            OnPropertyChanged(nameof(PossibleIngredients));
            OnPropertyChanged(nameof(Price));
            OnPropertyChanged(nameof(Calories));
            OnPropertyChanged(nameof(PreparationInformation));
        }

        /// <summary>
        /// Computes the total calories before size scaling, for debugging purposes.
        /// </summary>
        /// <returns>
        /// The sum of bread calories and calories of all included ingredients,
        /// without applying the size multiplier.
        /// </returns>
        public int DebugTotalCaloriesBeforeSize()
        {
            int bread = BreadBaseCalories;
            int sum = bread;

            foreach (var ing in Ingredients.Values)
            {
                if (ing.Included)
                    sum += (int)ing.Calories;
            }

            return sum;
        }

        /// <summary>
        /// Gets all size options (unfiltered), useful for binding raw size lists.
        /// </summary>
        public Array SizeOption => Enum.GetValues(typeof(SizeType));

        /// <summary>
        /// Gets all bread options (unfiltered), useful for binding raw bread lists.
        /// </summary>
        public Array BreadOption => Enum.GetValues(typeof(BreadType));

        /// <summary>
        /// Returns the display name of the entrée, used by list controls.
        /// </summary>
        /// <returns>The entrée's display name.</returns>
        public override string ToString() => Name;
    }
}
