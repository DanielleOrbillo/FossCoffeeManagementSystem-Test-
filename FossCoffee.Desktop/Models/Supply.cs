namespace FossCoffee.Models
{
    public class Supply
    {
        private int id;
        private string name;
        private string unit;
        private decimal quantity;
        private decimal reorderLevel;
        private decimal usagePerCup;
        private int? cupOunces;

        public Supply(int id, string name, string unit, decimal quantity, decimal reorderLevel, decimal usagePerCup, int? cupOunces)
        {
            this.id = id;
            Name = name;
            Unit = unit;
            Quantity = quantity;
            ReorderLevel = reorderLevel;
            UsagePerCup = usagePerCup;
            CupOunces = cupOunces;
        }

        public int Id
        {
            get { return id; }
            internal set { id = value; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length == 0 || trimmed.Length > 60)
                    throw new BusinessRuleException("Enter a supply name (up to 60 characters).");
                name = trimmed;
            }
        }

        public string Unit
        {
            get { return unit; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length == 0 || trimmed.Length > 20)
                    throw new BusinessRuleException("Enter a unit such as pcs, L or kg.");
                unit = trimmed;
            }
        }

        public decimal Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                    throw new BusinessRuleException("Stock quantity cannot be negative.");
                quantity = value;
            }
        }

        public decimal ReorderLevel
        {
            get { return reorderLevel; }
            set
            {
                if (value < 0)
                    throw new BusinessRuleException("Reorder level cannot be negative.");
                reorderLevel = value;
            }
        }

        public decimal UsagePerCup
        {
            get { return usagePerCup; }
            set
            {
                if (value < 0)
                    throw new BusinessRuleException("Usage per cup cannot be negative.");
                usagePerCup = value;
            }
        }

        public int? CupOunces
        {
            get { return cupOunces; }
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new BusinessRuleException("Cup size must be greater than zero ounces.");
                cupOunces = value;
            }
        }

        public bool IsLowStock { get { return quantity <= reorderLevel; } }
        public bool IsUsedAutomatically { get { return usagePerCup > 0; } }

        public string StockStatus
        {
            get
            {
                if (quantity == 0) return "Out of stock";
                return IsLowStock ? "Low stock" : "OK";
            }
        }

        public decimal RequiredFor(Order order)
        {
            if (!IsUsedAutomatically) return 0;
            int cups = cupOunces.HasValue ? order.CupsOfSize(cupOunces.Value) : order.TotalCups;
            return usagePerCup * cups;
        }

        public void Restock(decimal amount)
        {
            if (amount <= 0)
                throw new BusinessRuleException("Restock amount must be greater than zero.");
            quantity += amount;
        }

        public void Consume(decimal amount)
        {
            if (amount < 0)
                throw new BusinessRuleException("Usage cannot be negative.");
            if (amount > quantity)
                throw new BusinessRuleException("Not enough " + name + " in stock (need " + amount.ToString("0.##") + " " + unit + ", have " + quantity.ToString("0.##") + "). Restock it in Inventory first.");
            quantity -= amount;
        }
    }
}
