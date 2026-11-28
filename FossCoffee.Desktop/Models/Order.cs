using System;
using System.Collections.Generic;
using System.Linq;

namespace FossCoffee.Models
{
    public class Order
    {
        private readonly List<OrderLine> lines = new List<OrderLine>();
        private string requestId;

        public Order()
        {
            NewRequestId();
        }

        public IReadOnlyList<OrderLine> Lines { get { return lines.AsReadOnly(); } }
        public string RequestId { get { return requestId; } }
        public bool IsEmpty { get { return lines.Count == 0; } }

        public decimal Subtotal { get { return lines.Sum(l => l.DrinkSubtotal); } }
        public decimal Total { get { return lines.Sum(l => l.LineTotal); } }
        public int TotalUnits { get { return lines.Sum(l => l.Quantity); } }
        public int TotalCups { get { return lines.Sum(l => l.Cups); } }

        public int CupsOfSize(int ounces)
        {
            return lines.Where(l => l.Size.Ounces == ounces).Sum(l => l.Cups);
        }

        public void Add(OrderLine line)
        {
            if (line == null) throw new ArgumentNullException("line");
            lines.Add(line);
            NewRequestId();
        }

        public void RemoveAt(int index)
        {
            CheckIndex(index);
            lines.RemoveAt(index);
            NewRequestId();
        }

        public void ChangeQuantity(int index, int delta)
        {
            CheckIndex(index);
            lines[index].ChangeQuantity(delta);
            NewRequestId();
        }

        public void Clear()
        {
            lines.Clear();
            NewRequestId();
        }

        public void EnsureReadyForCheckout()
        {
            if (IsEmpty)
                throw new BusinessRuleException("Add at least one drink before completing the order.");
            if (Total > 99999999.99m)
                throw new BusinessRuleException("Order total is too large.");
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= lines.Count)
                throw new BusinessRuleException("Select an order item first.");
        }

        private void NewRequestId()
        {
            requestId = Guid.NewGuid().ToString("N");
        }
    }
}
