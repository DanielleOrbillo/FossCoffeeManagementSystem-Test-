using System;
using System.Collections.Generic;
using System.Text;

namespace FossCoffee.Models
{
    public class SaleAddOn
    {
        public SaleAddOn(string name, int quantity, decimal unitPrice)
        {
            Name = name;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public string Name { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
    }

    public class SaleItem
    {
        private readonly List<SaleAddOn> addOns = new List<SaleAddOn>();

        public SaleItem(string productName, string sizeName, int quantity, decimal unitPrice, decimal lineTotal)
        {
            ProductName = productName;
            SizeName = sizeName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            LineTotal = lineTotal;
        }

        public string ProductName { get; private set; }
        public string SizeName { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal LineTotal { get; private set; }
        public IReadOnlyList<SaleAddOn> AddOns { get { return addOns.AsReadOnly(); } }

        public void AddAddOn(SaleAddOn addOn)
        {
            addOns.Add(addOn);
        }
    }

    public class Sale
    {
        private readonly List<SaleItem> items = new List<SaleItem>();

        public Sale(int id, string receiptNumber, DateTime soldAt, decimal subtotal, decimal total, string status, string cashier)
        {
            Id = id;
            ReceiptNumber = receiptNumber;
            SoldAt = soldAt;
            Subtotal = subtotal;
            Total = total;
            Status = status;
            Cashier = cashier;
        }

        public int Id { get; private set; }
        public string ReceiptNumber { get; private set; }
        public DateTime SoldAt { get; private set; }
        public decimal Subtotal { get; private set; }
        public decimal Total { get; private set; }
        public string Status { get; private set; }
        public string Cashier { get; private set; }
        public IReadOnlyList<SaleItem> Items { get { return items.AsReadOnly(); } }

        public void AddItem(SaleItem item)
        {
            items.Add(item);
        }

        public string ToReceiptText()
        {
            string line = new string('-', 40);
            var sb = new StringBuilder();
            sb.AppendLine("FOSS COFFEE");
            sb.AppendLine("ORDER RECEIPT");
            sb.AppendLine(line);
            sb.AppendLine(ReceiptNumber);
            sb.AppendLine(SoldAt.ToString("yyyy-MM-dd HH:mm:ss"));
            if (!string.IsNullOrEmpty(Cashier)) sb.AppendLine("Cashier: " + Cashier);
            sb.AppendLine("Status: " + Status);
            sb.AppendLine(line);
            foreach (SaleItem item in items)
            {
                sb.AppendLine(item.ProductName + " / " + item.SizeName);
                sb.AppendLine("  " + item.Quantity + " × " + Peso.Format(item.UnitPrice)
                    + (item.SizeName == BundleSize.BundleName ? " (2 cups per bundle)" : ""));
                foreach (SaleAddOn addOn in item.AddOns)
                    sb.AppendLine("  + " + addOn.Name + " × " + addOn.Quantity + " @ " + Peso.Format(addOn.UnitPrice));
                sb.AppendLine("  Line total: " + Peso.Format(item.LineTotal));
            }
            sb.AppendLine(line);
            sb.AppendLine("Drink subtotal: " + Peso.Format(Subtotal));
            sb.AppendLine("Add-ons: " + Peso.Format(Total - Subtotal));
            sb.AppendLine("TOTAL: " + Peso.Format(Total));
            sb.AppendLine(line);
            sb.AppendLine("Thank you for choosing Foss Coffee!");
            return sb.ToString();
        }
    }
}
