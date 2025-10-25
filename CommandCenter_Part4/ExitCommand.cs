using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandCenter_Part4
{
    public class ExitCommand : ICommand
    {
        public string Name => "exit";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("Exiting Command Center...");
            center.Stop();
            return Task.CompletedTask;
        }
    }
}
