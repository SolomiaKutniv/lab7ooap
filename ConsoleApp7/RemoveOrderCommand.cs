using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    // Конкретна команда для видалення
    public class RemoveOrderCommand : ICommand
    {
        private Kitchen kitchen;
        private Order order;

        public RemoveOrderCommand(Kitchen kitchen, Order order)
        {
            this.kitchen = kitchen;
            this.order = order;
        }

        public void Execute()
        {
            kitchen.RemoveOrder(order);
        }
    }
}
