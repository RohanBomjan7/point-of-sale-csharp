using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SubHero.Data.Enums;

namespace SubHero.Data.Drinks
{
    /// <summary>
    /// Freshly squeezed lemonade, classic or strawberry.
    /// </summary>
    public sealed class Lemonade : Drink, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPC([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        // Keep a private enum internally, but drive it from a bool in the UI.
        public enum LemonadeFlavor { Classic, Strawberry }

        private SizeType _size = SizeType.Medium;
        public SizeType Size
        {
            get => _size;
            set
            {
                if (_size == value) return;
                _size = value;
                OnPC();                         // Size
                OnPC(nameof(Price));
                OnPC(nameof(Calories));
                OnPC(nameof(PreparationInformation));
            }
        }

        private bool _ice = true;
        public bool Ice
        {
            get => _ice;
            set
            {
                if (_ice == value) return;
                _ice = value;
                OnPC();                         // Ice
                OnPC(nameof(PreparationInformation));
            }
        }

        private LemonadeFlavor _flavor = LemonadeFlavor.Classic;
        /// <summary>Internal flavor (kept to preserve model clarity).</summary>
        public LemonadeFlavor Flavor
        {
            get => _flavor;
            set
            {
                if (_flavor == value) return;
                _flavor = value;
                OnPC();                         // Flavor
                OnPC(nameof(Strawberry));
                OnPC(nameof(PreparationInformation));
            }
        }

        /// <summary>
        /// Checkbox-friendly flag for UI. True => Strawberry, False => Classic.
        /// </summary>
        public bool Strawberry
        {
            get => _flavor == LemonadeFlavor.Strawberry;
            set
            {
                var newFlavor = value ? LemonadeFlavor.Strawberry : LemonadeFlavor.Classic;
                if (_flavor == newFlavor) return;
                _flavor = newFlavor;
                OnPC();                         // Strawberry
                OnPC(nameof(Flavor));
                OnPC(nameof(PreparationInformation));
            }
        }

        public override string Name => "Lemonade";
        public override string Description => "Freshly squeezed lemonade in classic or strawberry flavors";

        public override decimal Price
        {
            get
            {
                // Medium base price: 3.00 classic, 3.50 strawberry
                decimal medium = Strawberry ? 3.50m : 3.00m;
                return Size switch
                {
                    SizeType.Small => medium - 0.25m,
                    SizeType.Medium => medium,
                    SizeType.Large => medium + 0.50m,
                    _ => medium
                };
            }
        }

        public override uint Calories
        {
            get
            {
                // Medium baseline: 160 classic, 200 strawberry.
                int medium = Strawberry ? 200 : 160;
                double factor = Size switch
                {
                    SizeType.Small => 16.0 / 20.0,
                    SizeType.Medium => 1.0,
                    SizeType.Large => 32.0 / 20.0,
                    _ => 1.0
                };
                return (uint)Math.Round(medium * factor);
            }
        }

        /// <summary>
        /// Preparation info includes size, "Hold Ice" if excluded,
        /// and "Add Strawberry" if flavored.
        /// </summary>
        public override IEnumerable<string> PreparationInformation
        {
            get
            {
                // Always include size
                yield return Size.ToString();

                if (!Ice)
                    yield return "Hold Ice";

                if (Strawberry)
                    yield return "Add Strawberry";
            }
        }


        // Helpers for bindings (if you use them)
        public Array SizeOptions => Enum.GetValues(typeof(SizeType));
    }
}
