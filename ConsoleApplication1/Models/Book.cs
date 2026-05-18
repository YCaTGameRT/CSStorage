using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1.Models {
    public class Book : IInventoryItem {
        public string Name { get; }
        public decimal Price { get; }
        public int Quantity { get; set; }
        public CategoryInfo Category { get; }

        public Book(string name, decimal price, int quantity, CategoryInfo category) {
            if (string.IsNullOrWhiteSpace(name)) {
                Console.Write("Ошибка: Имя книги не может быть пустым\n");
                return;
            }
            if (price < 0) {
                Console.Write("Ошибка: Цена книги не может быть отрицательной\n");
                return;
            }
            if (quantity < 0) {
                Console.Write("Ошибка: Количество книги не может быть отрицательным\n");
                return;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
    }
}
