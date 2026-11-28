namespace FossCoffee.Models
{
    public class ProductSize
    {
        private readonly int id;
        private readonly string sizeName;
        private readonly int ounces;
        private decimal price;

        public ProductSize(int id, string sizeName, int ounces, decimal price)
        {
            if (string.IsNullOrWhiteSpace(sizeName))
                throw new BusinessRuleException("Size name is required.");
            if (ounces <= 0)
                throw new BusinessRuleException("Ounces must be greater than zero.");
            this.id = id;
            this.sizeName = sizeName;
            this.ounces = ounces;
            UpdatePrice(price);
        }

        public int Id { get { return id; } }
        public string SizeName { get { return sizeName; } }
        public int Ounces { get { return ounces; } }
        public decimal Price { get { return price; } }

        public virtual int CupsPerUnit { get { return 1; } }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new BusinessRuleException("Price must be greater than zero.");
            price = newPrice;
        }

        public virtual string Describe()
        {
            return sizeName + " (" + ounces + " oz)";
        }

        public override string ToString()
        {
            return Describe() + " · " + Peso.Format(price);
        }

        public static ProductSize Create(int id, string sizeName, int ounces, decimal price)
        {
            if (sizeName == BundleSize.BundleName)
                return new BundleSize(id, ounces, price);
            return new ProductSize(id, sizeName, ounces, price);
        }
    }

    public sealed class BundleSize : ProductSize
    {
        public const string BundleName = "Buy 1 Take 1";

        public BundleSize(int id, int ounces, decimal price) : base(id, BundleName, ounces, price)
        {
        }

        public override int CupsPerUnit { get { return 2; } }

        public override string Describe()
        {
            return base.Describe() + " · 2 cups";
        }
    }
}
