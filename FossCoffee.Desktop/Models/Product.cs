using System.Collections.Generic;
using System.Linq;

namespace FossCoffee.Models
{
    public class Category
    {
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public class Product
    {
        public const string HotBrewCategory = "Hot Brew";

        private readonly int id;
        private readonly int categoryId;
        private readonly string categoryName;
        private readonly List<ProductSize> sizes = new List<ProductSize>();
        private string name;
        private bool isAvailable;

        public Product(int id, string name, int categoryId, string categoryName, bool isAvailable)
        {
            this.id = id;
            this.categoryId = categoryId;
            this.categoryName = categoryName ?? "";
            Name = name;
            this.isAvailable = isAvailable;
        }

        public int Id { get { return id; } }
        public int CategoryId { get { return categoryId; } }
        public string CategoryName { get { return categoryName; } }

        public string Name
        {
            get { return name; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length == 0)
                    throw new BusinessRuleException("Enter a drink name.");
                if (trimmed.Length > 100)
                    throw new BusinessRuleException("Drink name must be 100 characters or fewer.");
                name = trimmed;
            }
        }

        public bool IsAvailable
        {
            get { return isAvailable; }
            set { isAvailable = value; }
        }

        public IReadOnlyList<ProductSize> Sizes { get { return sizes.AsReadOnly(); } }

        public bool IsHotBrew { get { return categoryName == HotBrewCategory; } }

        public decimal StartingPrice
        {
            get { return sizes.Count == 0 ? 0 : sizes.Min(s => s.Price); }
        }

        public void AddSize(ProductSize size)
        {
            if (sizes.Any(s => s.SizeName == size.SizeName))
                throw new BusinessRuleException("This drink already has a " + size.SizeName + " size.");
            sizes.Add(size);
        }

        public ProductSize FindSize(string sizeName)
        {
            return sizes.FirstOrDefault(s => s.SizeName == sizeName);
        }
    }
}
