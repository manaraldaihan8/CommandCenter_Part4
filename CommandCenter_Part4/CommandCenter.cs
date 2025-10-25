using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandCenter_Part4
{
    public class CommandCenter
    {
        public string UserName { get; private set; } = "Guest";
        public bool IsOperational { get; private set; } = true;
        public int CommandsProcessed { get; private set; } = 0;

        private readonly List<string> _commandHistory = new List<string>();
        public List<string> CommandHistory => _commandHistory;

        private readonly Dictionary<string, ICommand> _commands;

        public CommandCenter()
        {
            _commands = new Dictionary<string, ICommand>()
            {
                { "help", new HelpCommand() },
                { "status", new StatusCommand() },
                { "set_name", new SetNameCommand() },
                { "exit", new ExitCommand() },
                { "history", new HistoryCommand() },
                { "search_history", new SearchHistoryCommand() },
                { "run_diagnostics", new RunDiagnosticsCommand() },
                { "add_data", new AddDataCommand() },
                { "show_data", new ShowDataCommand() }
            };
        }

        public async Task RunAsync()
        {
            Console.WriteLine("Welcome to the Command Center!");

            while (IsOperational)
            {
                Console.Write("\nEnter command: ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";

                _commandHistory.Add(input);
                CommandsProcessed++;

                if (_commands.ContainsKey(input))
                    await _commands[input].ExecuteAsync(this);
                else
                    Console.WriteLine("Invalid command. Type 'help' for options.");
            }
        }

        public void Stop() => IsOperational = false;
        public void SetUserName(string name) => UserName = name;

        public void ShowStatus()
        {
            Console.WriteLine($"\nUser: {UserName}");
            Console.WriteLine($"Operational: {IsOperational}");
            Console.WriteLine($"Commands processed: {CommandsProcessed}");
        }

        // Category data system (Dictionary with List)
        private readonly Dictionary<string, List<string>> _categoryData = new Dictionary<string, List<string>>();
        public Dictionary<string, List<string>> CategoryData => _categoryData;
    }
}
