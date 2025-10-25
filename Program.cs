using System;

namespace ipg203
{
    class Program
    {
        static void Main(string[] args)
        {
            var store = new Store();

            store.LowStock += item => Console.WriteLine($"[Warning] Low stock for {item.Name} (Remaining: {item.Stock})");
            store.SaleCompleted += (item, qty, total) => Console.WriteLine($"[Sale] {qty} x {item.Name} sold. Total: {total} $");

            // بيانات افتراضية
            store.AddItem(new Chair("Comfort Chair", "Oak", 120.0, 5, true));
            store.AddItem(new Table("Dining Table", "Pine", 250.0, 2, 12.5));
            store.AddItem(new Bed("Family Bed", "Mahogany", 500.0, 4, true));

            while (true)
            {
                Console.WriteLine("\n=== Furniture Store Menu ===");
                Console.WriteLine("1. Add new item");
                Console.WriteLine("2. Show all items");
                Console.WriteLine("3. Sell item");
                Console.WriteLine("4. Restock item");
                Console.WriteLine("5. Show totals");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option (1-6): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddNewItemFlow(store); break;
                    case "2": store.ShowAllItems(); break;
                    case "3": SellItemFlow(store); break;
                    case "4": RestockFlow(store); break;
                    case "5":
                        Console.WriteLine($"\nTotal items ever added: {Store.TotalItemsCount}");
                        Console.WriteLine($"Total revenue: {Store.TotalRevenue} $");
                        break;
                    case "6":
                        Console.WriteLine("Exiting... Goodbye!");
                        return;
                    default: Console.WriteLine("Invalid option. Try again."); break;
                }
            }
        }

        private static void AddNewItemFlow(Store store)
        {
            Console.WriteLine("\n--- Add New Item ---");
            Console.Write("Enter type (chair/table/bed): ");
            string type = (Console.ReadLine() ?? "").Trim().ToLower();

            Console.Write("Enter name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter material: ");
            string material = Console.ReadLine() ?? "";

            Console.Write("Enter base price (numeric): ");
            if (!double.TryParse(Console.ReadLine(), out double price) || !Validator.IsValidPrice(price)) { Console.WriteLine("Invalid price."); return; }

            Console.Write("Enter stock (integer): ");
            if (!int.TryParse(Console.ReadLine(), out int stock) || !Validator.IsValidStock(stock)) { Console.WriteLine("Invalid stock."); return; }

            try
            {
                switch (type)
                {
                    case "chair":
                        Console.Write("Has cushion? (yes/no): ");
                        string cushion = (Console.ReadLine() ?? "").Trim().ToLower();
                        bool hasCushion = (cushion == "yes" || cushion == "y");
                        store.AddItem(new Chair(name, material, price, stock, hasCushion));
                        break;
                    case "table":
                        Console.Write("Enter surface area (numeric): ");
                        if (!double.TryParse(Console.ReadLine(), out double area)) { Console.WriteLine("Invalid surface area."); return; }
                        store.AddItem(new Table(name, material, price, stock, area));
                        break;
                    case "bed":
                        Console.Write("Is king size? (yes/no): ");
                        string king = (Console.ReadLine() ?? "").Trim().ToLower();
                        bool isKing = (king == "yes" || king == "y");
                        store.AddItem(new Bed(name, material, price, stock, isKing));
                        break;
                    default: Console.WriteLine("Unknown type. Supported: chair, table, bed."); return;
                }

                Console.WriteLine("Item added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to add item: {ex.Message}");
            }
        }

        private static void SellItemFlow(Store store)
        {
            Console.WriteLine("\n--- Sell Item ---");
            Console.Write("Enter item ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || !Validator.IsValidQuantity(qty)) { Console.WriteLine("Invalid quantity."); return; }

            store.SellItem(id, qty);
        }

        private static void RestockFlow(Store store)
        {
            Console.WriteLine("\n--- Restock Item ---");
            Console.Write("Enter item ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Invalid ID."); return; }
            Console.Write("Enter amount to restock: ");
            if (!int.TryParse(Console.ReadLine(), out int amount) || amount <= 0) { Console.WriteLine("Invalid amount."); return; }

            store.RestockItem(id, amount);
        }
    }
}
