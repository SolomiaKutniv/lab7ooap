using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    // Модель замовлення
    public class Order
    {
        public string Name { get; set; }

        public Order(string name)
        {
            Name = name;
        }
    }
}
