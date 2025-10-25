using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandCenter_Part4
{
    public class AddDataCommand : ICommand
    {
        public string Name => "add_data";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.Write("Enter category name: ");
            string category = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Enter item to add: ");
            string item = Console.ReadLine()?.Trim() ?? "";

            if (!center.CategoryData.ContainsKey(category))
                center.CategoryData[category] = new List<string>();

            center.CategoryData[category].Add(item);
            Console.WriteLine($"Added '{item}' to '{category}' successfully.");
            return Task.CompletedTask;
        }
    }
}
