using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1.Services {
    public delegate void LowStockAlertHandler(string itemName, int currentQuantity);

    public class WarehouseManager<T> where T : class, Models.IInventoryItem {
        private readonly Dictionary<string, T> _storage = new Dictionary<string, T>();

        public event LowStockAlertHandler OnLowStock;

        public void Add(T item) {
            if (item == null || string.IsNullOrEmpty(item.Name)) return;

            if (_storage.ContainsKey(item.Name)) {
                Console.WriteLine($"Товар {item.Name} уже есть на складе. Используйте обновление.");
                return;
            }
            _storage.Add(item.Name, item);
        }

        public void Remove(string name) {
            if (_storage.ContainsKey(name)) {
                _storage.Remove(name);
            }
        }

        public void UpdateQuantity(string name, int newQuantity) {
            if (!_storage.ContainsKey(name)) {
                Console.WriteLine($"Товар {name} не найден.");
                return;
            }

            if (newQuantity < 0) {
                Console.WriteLine("Количество не может быть отрицательным.");
                return;
            }

            _storage[name].Quantity = newQuantity;

            if (newQuantity <= 5) {
                OnLowStock?.Invoke(name, newQuantity);
            }
        }

        public IEnumerable<T> GetAllItems() {
            return _storage.Values;
        }

        public IEnumerable<T> GetLowStockItems(int threshold) {
            return _storage.Values
                .Where(item => item.Quantity <= threshold)
                .OrderBy(item => item.Name);
        }

        public IEnumerable<IGrouping<string, T>> GetItemsByCategory() {
            return _storage.Values
                .GroupBy(item => item.Category.Name);
        }

        public decimal GetTotalInventoryValue() {
            return _storage.Values
                .Sum(item => item.Price * item.Quantity);
        }

        public IEnumerable<string> GetTopCategoriesByValue(int count) {
            return _storage.Values
                .GroupBy(item => item.Category.Name)
                .Select(g => new { CategoryName = g.Key, TotalValue = g.Sum(i => i.Price * i.Quantity) })
                .OrderByDescending(res => res.TotalValue)
                .Take(count)
                .Select(res => res.CategoryName);
        }
    }
}
