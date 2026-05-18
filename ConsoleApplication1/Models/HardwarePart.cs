using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1.Models {
    public class HardwarePart : IInventoryItem {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; set; }
        public CategoryInfo Category { get; }

        public HardwarePart(string name, decimal price, int quantity, CategoryInfo category) {
            if (string.IsNullOrWhiteSpace(name)) {
                Console.WriteLine("Ошибка: Название детали не может быть пустым.");
                return;
            }
            if (price < 0) {
                Console.WriteLine("Ошибка: Цена детали не может быть отрицательной.");
                return;
            }
            if (quantity < 0) {
                Console.WriteLine("Ошибка: Количество детали не может быть отрицательным.");
                return;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
    }
}
