using System;

namespace ipg203
{
    // كرسي
    public class Chair : FurnitureItem
    {
        private bool _hasCushion;
        public bool HasCushion => _hasCushion;

        public Chair(string name, string materialType, double basePrice, int stock, bool hasCushion)
            : base(name, materialType, basePrice, stock)
        {
            _hasCushion = hasCushion;
        }

        public override double CalculatePrice()
        {
            double price = BasePrice;
            if (HasCushion) price += 15.0;
            return Math.Round(price * 0.97, 2);
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   Type: Chair | HasCushion: {HasCushion} | FinalPrice: {CalculatePrice()} $");
        }
    }
}
