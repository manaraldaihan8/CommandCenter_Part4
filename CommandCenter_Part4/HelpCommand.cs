using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandCenter_Part4
{
    public class HelpCommand : ICommand
    {
        public string Name => "help";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("\nAvailable Commands:");
            Console.WriteLine(" help - Show this help menu");
            Console.WriteLine(" set_name - Change the username");
            Console.WriteLine(" status - Display system status");
            Console.WriteLine(" history - View command history");
            Console.WriteLine(" search_history - Search through past commands");
            Console.WriteLine(" run_diagnostics - Simulate system diagnostics");
            Console.WriteLine(" add_data - Add data to a category");
            Console.WriteLine(" show_data - Display category data");
            Console.WriteLine(" exit - Exit the application");
            return Task.CompletedTask;
        }
    }
}
