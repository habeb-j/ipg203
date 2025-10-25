using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{
    // فئة المتجر التي تحتوي على قائمة العناصر وتطبق الأحداث والخواص الساكنة
    public class Store
    {
        // الحقول (private)
        private List<FurnitureItem> _inventory = new List<FurnitureItem>();
        private const int LowStockThreshold = 3;

        // خصائص ساكنة لقياس العدد والإيرادات
        public static int TotalItemsCount { get; private set; } = 0;
        public static double TotalRevenue { get; private set; } = 0.0;

        // أحداث
        public event LowStockHandler LowStock;
        public event SaleCompletedHandler SaleCompleted;

        // إضافة عنصر إلى المتجر
        public void AddItem(FurnitureItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            _inventory.Add(item);
            TotalItemsCount++;
        }

        // البحث بواسطة Id
        public FurnitureItem FindById(int id)
        {
            return _inventory.Find(i => i.Id == id);
        }

        // البحث بواسطة الاسم (case-insensitive)
        public FurnitureItem FindByName(string name)
        {
            return _inventory.Find(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        // عرض جميع العناصر (يوضح تعدد الأشكال: كل عنصر يستدعي عرضه المخصص)
        public void ShowAllItems()
        {
            Console.WriteLine("\n--- Inventory ---");
            if (_inventory.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            foreach (var item in _inventory)
            {
                item.DisplayInfo();
                Console.WriteLine();
            }
        }

        // بيع عنصر: تقليل المخزون، حساب السعر، إطلاق الأحداث المناسبة
        public void SellItem(int id, int quantity)
        {
            var item = FindById(id);
            if (item == null)
            {
                Console.WriteLine("Item not found.");
                return;
            }

            try
            {
                double unitPrice = item.CalculatePrice();
                item.ReduceStock(quantity);
                double totalPrice = Math.Round(unitPrice * quantity, 2);

                // تحديث الإيراد الكلي (خاصية ساكنة)
                TotalRevenue += totalPrice;

                // إطلاق حدث إتمام البيع
                SaleCompleted?.Invoke(item, quantity, totalPrice);

                // فحص المخزون المنخفض وإطلاق الحدث إن لزم
                if (item.Stock < LowStockThreshold)
                {
                    LowStock?.Invoke(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sale failed: {ex.Message}");
            }
        }

        // تعبئة مخزون عنصر
        public void RestockItem(int id, int amount)
        {
            var item = FindById(id);
            if (item == null) { Console.WriteLine("Item not found."); return; }
            try
            {
                item.IncreaseStock(amount);
                Console.WriteLine($"Restocked {amount} units of {item.Name}. New stock: {item.Stock}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Restock failed: {ex.Message}");
            }
        }
    }

}
