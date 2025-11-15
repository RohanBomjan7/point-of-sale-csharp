using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using SubHero.Data;

namespace SubHero.PointOfSale
{
    /// <summary>
    /// View model for the payment workflow. Exposes order totals, entered payment,
    /// computed change, a finalize guard, and formatted receipt text.
    /// </summary>
    public sealed class PaymentViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Raised when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Notifies subscribers that a property value has changed.
        /// </summary>
        /// <param name="n">The name of the property. Automatically supplied by the caller.</param>
        private void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        /// <summary>
        /// The backing order whose financials are displayed and used for payment.
        /// </summary>
        private readonly Order _order;

        /// <summary>
        /// The pre-tax cost of the order.
        /// </summary>
        public decimal Subtotal => _order.Subtotal;

        /// <summary>
        /// The tax amount for the order.
        /// </summary>
        public decimal Tax => _order.Tax;

        /// <summary>
        /// The total amount due, including tax.
        /// </summary>
        public decimal Total => _order.Total;

        private decimal _paid;

        /// <summary>
        /// The amount tendered by the customer.
        /// </summary>
        /// <value>
        /// Must be greater than or equal to <see cref="Total"/>. Setting this value
        /// raises <see cref="PropertyChanged"/> for <see cref="Paid"/>,
        /// <see cref="Change"/>, and <see cref="CanFinalize"/>.
        /// </value>
        /// <exception cref="ArgumentException">
        /// Thrown when the value is less than <see cref="Total"/>.
        /// </exception>
        public decimal Paid
        {
            get => _paid;
            set
            {
                if (value < Total)throw new ArgumentException("Amount paid cannot be less than total.");
                if (_paid == value) return;

                _paid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Change));
                OnPropertyChanged(nameof(CanFinalize));
            }
        }

        /// <summary>
        /// The change due to the customer: <c>Paid - Total</c>.
        /// </summary>
        public decimal Change => Paid - Total;

        /// <summary>
        /// Indicates whether the payment is sufficient to complete the transaction.
        /// </summary>
        public bool CanFinalize => Paid >= Total;

        /// <summary>
        /// Creates a new <see cref="PaymentViewModel"/> for the specified order.
        /// </summary>
        /// <param name="order">The order being paid.</param>
        /// <remarks>
        /// Initializes <see cref="Paid"/> to the exact <see cref="Total"/> so that
        /// change starts at zero.
        /// </remarks>
        public PaymentViewModel(Order order)
        {
            _order = order ?? throw new ArgumentNullException(nameof(order));
            _paid = Total; // start equal to total
            OnPropertyChanged(nameof(Paid));
            OnPropertyChanged(nameof(Change));
            OnPropertyChanged(nameof(CanFinalize));
        }

        /// <summary>
        /// A printable receipt string containing the order number, time stamp,
        /// line items with preparation details, subtotal, tax, total, paid, and change.
        /// </summary>
        public string Receipt
        {
            get
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Order number: {_order.Number}");
                sb.AppendLine($"Date: {DateTime.Now}");
                sb.AppendLine();

                foreach (var m in _order.Items)
                {
                    sb.AppendLine($"{m.Name}\t{m.Price:C}");
                    foreach (var s in m.PreparationInformation)
                        sb.AppendLine($"  {s}");
                    sb.AppendLine();
                }

                sb.AppendLine($"Subtotal: {Subtotal:C}");
                sb.AppendLine($"Tax: {Tax:C}");
                sb.AppendLine($"Total: {Total:C}");
                sb.AppendLine($"Paid: {Paid:C}");
                sb.AppendLine($"Change: {Change:C}");
                sb.AppendLine(new string('-', 25));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Appends the current <see cref="Receipt"/> text to a local file named <c>receipts.txt</c>.
        /// </summary>
        /// <remarks>
        /// Uses <see cref="File.AppendAllText(string,string)"/> and will create the file if it does not exist.
        /// Consider surrounding with try/catch at call sites if IO errors should be surfaced to the UI.
        /// </remarks>
        public void PrintAndPersistReceipt()
        {
            File.AppendAllText("receipts.txt", Receipt);
        }
    }
}
