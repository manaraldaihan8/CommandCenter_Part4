using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    public class SearchHistoryCommand : ICommand
    {
        public string Name => "search_history";

        public Task ExecuteAsync(CommandCenter center)
        {
            Console.Write("Enter search keyword: ");
            string term = Console.ReadLine()?.ToLower() ?? "";

            var results = center.CommandHistory.Where(c => c.Contains(term)).ToList();

            if (results.Count == 0)
                Console.WriteLine("No matching commands found.");
            else
            {
                Console.WriteLine("\nMatching Commands:");
                results.ForEach(c => Console.WriteLine($" - {c}"));
            }

            return Task.CompletedTask;
        }
    }
}
