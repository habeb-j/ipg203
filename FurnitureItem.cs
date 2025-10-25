using System;

namespace ipg203
{
    // فئة مجردة: أساس لجميع قطع الأثاث
    public abstract class FurnitureItem : IItem
    {
        private readonly int _id;            // معرف رقمي طبيعي (لا يتغير بعد الإنشاء)
        private string _name;
        private string _materialType;
        private double _basePrice;
        private int _stock;

        private static int _nextId = 1;       // لتعقب المعرف التالي

        public int Id => _id;
        public string Name
        {
            get => _name;
            set
            {
                if (!Validator.IsValidName(value)) throw new ArgumentException("Invalid name");
                _name = value;
            }
        }
        public string MaterialType
        {
            get => _materialType;
            set => _materialType = string.IsNullOrWhiteSpace(value) ? "Unknown" : value;
        }
        public double BasePrice => _basePrice;
        public int Stock => _stock;

        protected FurnitureItem(string name, string materialType, double basePrice, int stock)
        {
            if (!Validator.IsValidName(name)) throw new ArgumentException("Invalid name");
            if (!Validator.IsValidPrice(basePrice)) throw new ArgumentException("Invalid price");
            if (!Validator.IsValidStock(stock)) throw new ArgumentException("Invalid stock");

            _id = _nextId++;
            _name = name;
            _materialType = materialType;
            _basePrice = basePrice;
            _stock = stock;
        }

        public void ReduceStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Quantity must be positive");
            if (amount > _stock) throw new InvalidOperationException("Not enough stock");
            _stock -= amount;
        }

        public void IncreaseStock(int amount)
        {
            if (amount <= 0) throw new ArgumentException("Quantity must be positive");
            _stock += amount;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id} | Name: {Name} | Material: {MaterialType} | BasePrice: {BasePrice} $ | Stock: {Stock}");
        }

        public abstract double CalculatePrice();
    }
}
