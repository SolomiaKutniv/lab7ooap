using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    // Invoker — викликає команди
    // НЕ знає, що саме виконується
    public class Cashier
    {
        public void ExecuteCommand(ICommand command)
        {
            command.Execute(); // просто виклик
        }
    }
}
