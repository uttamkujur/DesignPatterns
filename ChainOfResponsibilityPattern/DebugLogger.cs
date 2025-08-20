using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.ChainOfResponsibilityPattern
{
    public class DebugLogger : Logger
    {
        protected override bool CanHandle(LogLevel level) => level == LogLevel.Debug;

        protected override void Write(string message)
        {
            Console.WriteLine($"[DEBUG]: {message}");
        }
    }
}
