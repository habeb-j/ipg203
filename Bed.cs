using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{

    // سرير — سعر أعلى للحجم الكبير (king size)
    public class Bed : FurnitureItem
    {
        private bool _isKingSize;
        public bool IsKingSize => _isKingSize;

        public Bed(string name, string materialType, double basePrice, int stock, bool isKingSize)
            : base(name, materialType, basePrice, stock)
        {
            _isKingSize = isKingSize;
        }

        public override double CalculatePrice()
        {
            double price = BasePrice;
            if (IsKingSize) price += 100.0;
            return Math.Round(price, 2);
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   Type: Bed | IsKingSize: {IsKingSize} | FinalPrice: {CalculatePrice()} $");
        }
    }

}
