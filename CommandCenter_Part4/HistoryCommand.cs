using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandCenter_Part4
{
    public class HistoryCommand : ICommand
    {
        public string Name => "history";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("\nCommand History:");
            foreach (var cmd in center.CommandHistory)
                Console.WriteLine($" - {cmd}");
            return Task.CompletedTask;
        }
    }
}
