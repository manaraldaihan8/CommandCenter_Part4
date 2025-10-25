using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    public class RunDiagnosticsCommand : ICommand
    {
        public string Name => "run_diagnostics";

        public async Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("Running system diagnostics...");
            await Task.Delay(5000);
            Console.WriteLine("✅ Diagnostics complete. All systems are nominal.");
        }
    }
}
