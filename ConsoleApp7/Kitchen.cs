using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    // Receiver — виконує реальні дії (бізнес-логіка)
    public class Kitchen
    {
        private List<Order> orders = new List<Order>();

        // Додати замовлення
        public void AddOrder(Order order)
        {
            orders.Add(order);
            Console.WriteLine($"Додано замовлення: {order.Name}");
        }

        // Видалити замовлення
        public void RemoveOrder(Order order)
        {
            orders.Remove(order);
            Console.WriteLine($"Видалено замовлення: {order.Name}");
        }

        // Показати всі замовлення
        public void ShowOrders()
        {
            Console.WriteLine("\nСписок замовлень:");
            foreach (var order in orders)
            {
                Console.WriteLine($"- {order.Name}");
            }
        }
    }
}
