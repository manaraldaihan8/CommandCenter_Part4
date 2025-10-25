using System;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    class Program
    {
        static async Task Main(string[] args)
        {
            CommandCenter center = new CommandCenter();
            await center.RunAsync();
        }
    }
}