using System;
using System.Collections.Generic;
using System.Linq;

namespace FossCoffee.Models
{
    public class OrderLine
    {
        public const int MaxQuantity = 99;
        public const int MaxAddOnQuantity = 10;

        private readonly Product product;
        private readonly ProductSize size;
        private readonly List<AddOn> addOns;
        private readonly int addOnQuantity;
        private int quantity;

        public OrderLine(Product product, ProductSize size, int quantity, IEnumerable<AddOn> addOns, int addOnQuantity)
        {
            if (product == null) throw new ArgumentNullException("product");
            if (size == null) throw new BusinessRuleException("Please select a drink size.");
            if (addOnQuantity < 1 || addOnQuantity > MaxAddOnQuantity)
                throw new BusinessRuleException("Add-on quantity must be 1 to " + MaxAddOnQuantity + ".");
            this.product = product;
            this.size = size;
            this.addOns = (addOns ?? Enumerable.Empty<AddOn>()).ToList();
            this.addOnQuantity = addOnQuantity;
            SetQuantity(quantity);
        }

        public Product Product { get { return product; } }
        public ProductSize Size { get { return size; } }
        public IReadOnlyList<AddOn> AddOns { get { return addOns.AsReadOnly(); } }
        public int AddOnQuantity { get { return addOnQuantity; } }
        public int Quantity { get { return quantity; } }

        public decimal AddOnsPerUnit
        {
            get { return addOns.Sum(a => a.Price) * addOnQuantity; }
        }

        public decimal UnitPrice { get { return size.Price + AddOnsPerUnit; } }
        public decimal DrinkSubtotal { get { return size.Price * quantity; } }
        public decimal LineTotal { get { return UnitPrice * quantity; } }
        public int Cups { get { return size.CupsPerUnit * quantity; } }

        public void ChangeQuantity(int delta)
        {
            SetQuantity(Math.Max(1, Math.Min(MaxQuantity, quantity + delta)));
        }

        private void SetQuantity(int value)
        {
            if (value < 1 || value > MaxQuantity)
                throw new BusinessRuleException("Quantity must be 1 to " + MaxQuantity + ".");
            quantity = value;
        }

        public string Describe()
        {
            string text = product.Name + "\n" + size.Describe();
            if (addOns.Count > 0)
                text += "\n+ " + string.Join(", ", addOns.Select(a => a.Name + " ×" + addOnQuantity));
            return text;
        }
    }
}
