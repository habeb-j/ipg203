using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{
    // طاولة — السعر يتأثر بنوع المادة ومساحة السطح
    public class Table : FurnitureItem
    {
        private double _surfaceArea;
        public double SurfaceArea => _surfaceArea;

        public Table(string name, string materialType, double basePrice, int stock, double surfaceArea)
            : base(name, materialType, basePrice, stock)
        {
            _surfaceArea = surfaceArea;
        }

        public override double CalculatePrice()
        {
            double multiplier = 1.0;
            if (MaterialType.ToLower().Contains("oak")) multiplier *= 1.25; // oak premium
            if (SurfaceArea > 10.0) multiplier += 0.10; // larger tables cost more
            return Math.Round(BasePrice * multiplier, 2);
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   Type: Table | SurfaceArea: {SurfaceArea} | FinalPrice: {CalculatePrice()} $");
        }
    }
}
