using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    public class ShowDataCommand : ICommand
    {
        public string Name => "show_data";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("\n📂 Category Data:");
            if (center.CategoryData.Count == 0)
            {
                Console.WriteLine("No data found.");
                return Task.CompletedTask;
            }

            foreach (var pair in center.CategoryData)
            {
                Console.WriteLine($"[{pair.Key}]");
                foreach (var item in pair.Value)
                    Console.WriteLine($" - {item}");
            }
            return Task.CompletedTask;
        }
    }
}
