using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace SubHero.Data
{
    /// <summary>
    /// View model for the payment workflow. Exposes order totals, entered payment,
    /// computed change, a finalize guard, and formatted receipt text.
    /// </summary>
    public sealed class PaymentViewModel : INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="name">
        /// The name of the property that changed. Automatically supplied when omitted.
        /// </param>
        private void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        /// <summary>
        /// The backing order whose financials are displayed and used for payment.
        /// </summary>
        private readonly Order _order;

        /// <summary>
        /// Gets the pre-tax cost of the order.
        /// </summary>
        public decimal Subtotal => _order.Subtotal;

        /// <summary>
        /// Gets the tax amount for the order.
        /// </summary>
        public decimal Tax => _order.Tax;

        /// <summary>
        /// Gets the total amount due, including tax.
        /// </summary>
        public decimal Total => _order.Total;

        /// <summary>
        /// Backing field for <see cref="Paid"/>.
        /// </summary>
        private decimal _paid;

        /// <summary>
        /// Gets or sets the amount tendered by the customer.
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
                if (value < Total)
                {
                    throw new ArgumentException("Amount paid cannot be less than total.");
                }

                if (_paid == value) return;

                _paid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Change));
                OnPropertyChanged(nameof(CanFinalize));
            }
        }

        /// <summary>
        /// Gets the change due to the customer, computed as <c>Paid - Total</c>.
        /// </summary>
        public decimal Change => Paid - Total;

        /// <summary>
        /// Gets a value indicating whether the payment is sufficient
        /// to complete the transaction.
        /// </summary>
        public bool CanFinalize => Paid >= Total;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentViewModel"/> class
        /// for the specified order.
        /// </summary>
        /// <param name="order">The order being paid.</param>
        /// <remarks>
        /// Initializes <see cref="Paid"/> to the exact <see cref="Total"/> so that
        /// the initial <see cref="Change"/> is zero.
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
        /// Gets a printable receipt string containing the order number, time stamp,
        /// line items with preparation details, subtotal, tax, total, amount paid, and change.
        /// </summary>
        public string Receipt
        {
            get
            {
                var sb = new StringBuilder();

                sb.AppendLine($"Order number: {_order.Number}");
                sb.AppendLine($"Date: {DateTime.Now}");
                sb.AppendLine();

                foreach (var item in _order.Items)
                {
                    sb.AppendLine($"{item.Name}\t{item.Price:C}");
                    foreach (var line in item.PreparationInformation)
                    {
                        sb.AppendLine($"  {line}");
                    }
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
        /// Callers may want to catch IO-related exceptions when invoking this method.
        /// </remarks>
        public void PrintAndPersistReceipt()
        {
            File.AppendAllText("receipts.txt", Receipt);
        }
    }
}
