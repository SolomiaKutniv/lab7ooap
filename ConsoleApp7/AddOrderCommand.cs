using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    // Конкретна команда (ConcreteCommand)
    // Відповідає за додавання замовлення
    public class AddOrderCommand : ICommand
    {
        private Kitchen kitchen; // Receiver
        private Order order;     // Дані

        public AddOrderCommand(Kitchen kitchen, Order order)
        {
            this.kitchen = kitchen;
            this.order = order;
        }

        // Виконання команди
        public void Execute()
        {
            kitchen.AddOrder(order);
        }
    }
}
