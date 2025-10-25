using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommandCenter_Part4
{
    public interface ICommand
    {
        string Name { get; }
        Task ExecuteAsync(CommandCenter center);
    }
}
