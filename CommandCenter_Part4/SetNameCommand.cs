using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    public class SetNameCommand : ICommand
    {
        public string Name => "set_name";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.Write("Enter new username: ");
            string name = Console.ReadLine() ?? "Guest";
            center.SetUserName(name);
            Console.WriteLine($"Username updated to: {center.UserName}");
            return Task.CompletedTask;
        }
    }
}
