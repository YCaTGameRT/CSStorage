using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1 {
    class Program {
        static void Main(string[] args) {
            Models.CategoryInfo booksCategory = new Models.CategoryInfo("Книги", "B01");
            Models.CategoryInfo hardwareCategory = new Models.CategoryInfo("Железо", "H02");

            Services.WarehouseManager<Models.IInventoryItem > manager = new Services.WarehouseManager<Models.IInventoryItem>();

            Models.Book book1 = new Models.Book("C# in a Nutshell", 1200m, 10, booksCategory);
            Models.Book book2 = new Models.Book("Clean Code", 800m, 3, booksCategory);
            Models.HardwarePart part1 = new Models.HardwarePart("SSD 1TB", 5000m, 15, hardwareCategory);
            Models.HardwarePart part2 = new Models.HardwarePart("RAM 16GB", 3000m, 2, hardwareCategory);

            manager.Add(book1);
            manager.Add(book2);
            manager.Add(part1);
            manager.Add(part2);

            Console.WriteLine("=== ДЕМОНСТРАЦИЯ СОБЫТИЙ ===");

            manager.OnLowStock += Manager_OnLowStock;

            Console.WriteLine("Изменяем количество 'C# in a Nutshell' на 4:");
            manager.UpdateQuantity("C# in a Nutshell", 4);

            manager.OnLowStock -= Manager_OnLowStock;

            Console.WriteLine("\nИзменяем количество 'C# in a Nutshell' на 2 (после отписки):");
            manager.UpdateQuantity("C# in a Nutshell", 2);


            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ЛИНК АНАЛИТИКИ ===");

            Console.WriteLine("\nТовары с остатком <= 5 (сортировка по имени):");
            foreach (var item in manager.GetLowStockItems(5)) {
                Console.WriteLine($"- {item.Name} (Остаток: {item.Quantity})");
            }

            Console.WriteLine("\nТовары по категориям:");
            foreach (var group in manager.GetItemsByCategory()) {
                Console.WriteLine($"Категория: {group.Key}");
                foreach (var item in group) {
                    Console.WriteLine($"  -> {item.Name}");
                }
            }

            Console.WriteLine($"\nОбщая стоимость товаров на складе: {manager.GetTotalInventoryValue()} руб.");

            Console.WriteLine("\nТоп-1 категория по общей стоимости:");
            foreach (var catName in manager.GetTopCategoriesByValue(1)) {
                Console.WriteLine($"- {catName}");
            }

            Console.ReadKey();
        }
        private static void Manager_OnLowStock(string itemName, int currentQuantity) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ВНИМАНИЕ] Товар '{itemName}' заканчивается! Осталось всего: {currentQuantity} шт.");
            Console.ResetColor();
        }
    }
}
