namespace FossCoffee.Models
{
    public class AddOn
    {
        private readonly int id;
        private readonly string name;
        private decimal price;

        public AddOn(int id, string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessRuleException("Add-on name is required.");
            this.id = id;
            this.name = name;
            UpdatePrice(price);
        }

        public int Id { get { return id; } }
        public string Name { get { return name; } }
        public decimal Price { get { return price; } }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new BusinessRuleException("Add-on price must be greater than zero.");
            price = newPrice;
        }

        public override string ToString()
        {
            return name + " · " + Peso.Format(price);
        }
    }
}
