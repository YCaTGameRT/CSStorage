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

            Console.Write("События:\n");

            manager.OnLowStock += Manager_OnLowStock;

            Console.Write("Изменяем количество 'C# in a Nutshell' на 4:\n");
            manager.UpdateQuantity("C# in a Nutshell", 4);

            manager.OnLowStock -= Manager_OnLowStock;

            Console.Write("\nИзменяем количество 'C# in a Nutshell' на 2 (после отписки):\n");
            manager.UpdateQuantity("C# in a Nutshell", 2);


            Console.Write("\nЛинк аоналитика:\n");

            Console.Write("\nТовары с остатком <= 5 (сортировка по имени):\n");
            foreach (var item in manager.GetLowStockItems(5)) {
                Console.Write($"- {item.Name} (Остаток: {item.Quantity})\n");
            }

            Console.Write("\nТовары по категориям:");
            foreach (var group in manager.GetItemsByCategory()) {
                Console.Write($"Категория: {group.Key}");
                foreach (var item in group) {
                    Console.Write($"  -> {item.Name}");
                }
            }

            Console.Write($"\nОбщая стоимость товаров на складе: {manager.GetTotalInventoryValue()} руб.\n");

            Console.Write("\nТоп-1 категория по общей стоимости:\n");
            foreach (var catName in manager.GetTopCategoriesByValue(1)) {
                Console.Write($"- {catName}");
            }
        }
        private static void Manager_OnLowStock(string itemName, int currentQuantity) {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"[ВНИМАНИЕ] Товар '{itemName}' заканчивается! Осталось всего: {currentQuantity} шт.\n");
            Console.ResetColor();
        }
    }
}
