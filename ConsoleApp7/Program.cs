using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Kitchen kitchen = new Kitchen();
            Cashier cashier = new Cashier();

            while (true)
            {
                Console.WriteLine("\n1 - Додати замовлення");
                Console.WriteLine("2 - Видалити замовлення");
                Console.WriteLine("3 - Показати всі");
                Console.WriteLine("0 - Вихід");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Введіть назву: ");
                    string name = Console.ReadLine();

                    Order order = new Order(name);

                    ICommand command = new AddOrderCommand(kitchen, order);
                    cashier.ExecuteCommand(command);
                }
                else if (choice == "2")
                {
                    Console.Write("Що видалити: ");
                    string name = Console.ReadLine();

                    Order order = new Order(name);

                    ICommand command = new RemoveOrderCommand(kitchen, order);
                    cashier.ExecuteCommand(command);
                }
                else if (choice == "3")
                {
                    kitchen.ShowOrders();
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}
