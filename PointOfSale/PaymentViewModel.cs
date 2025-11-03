using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using SubHero.Data;

namespace SubHero.PointOfSale
{
    public class PaymentViewModel : INotifyPropertyChanged
    {
        private readonly Order _order;
        public decimal Subtotal => _order.Subtotal;
        public decimal Tax => _order.Tax;
        public decimal Total => _order.Total;

        private decimal _paid;
        public decimal Paid
        {
            get => _paid;
            set
            {
                // validation
                if (value < Total) throw new ArgumentException("Amount paid cannot be less than total.");
                if (_paid == value) return;
                _paid = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Change));
                OnPropertyChanged(nameof(CanFinalize));
            }
        }

        public decimal Change => Paid - Total;
        public bool CanFinalize => Paid >= Total;

        public PaymentViewModel(Order order)
        {
            _order = order;
            _paid = Total; // start equal to total
        }

        public string Receipt
        {
            get
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Order number: {_order.Number}");
                sb.AppendLine($"Date: {_order.PlacedAt}");
                sb.AppendLine();
                foreach (var item in _order.ToList())
                {
                    sb.AppendLine($"{item.Name}   {item.Price:C}");
                    foreach (var line in item.PreparationInformation)
                        sb.AppendLine($"  {line}");
                }
                sb.AppendLine();
                sb.AppendLine($"Subtotal: {Subtotal:C}");
                sb.AppendLine($"Tax:      {Tax:C}");
                sb.AppendLine($"Total:    {Total:C}");
                sb.AppendLine($"Paid:     {Paid:C}");
                sb.AppendLine($"Change:   {Change:C}");
                sb.AppendLine("--------");
                return sb.ToString();
            }
        }

        public void PrintAndPersistReceipt()
        {
            File.AppendAllText("receipts.txt", Receipt);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

