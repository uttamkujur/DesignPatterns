using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.ChainOfResponsibilityPattern
{
    public class ErrorLogger : Logger
    {
        protected override bool CanHandle(LogLevel level) => level == LogLevel.Error;

        protected override void Write(string message)
        {
            Console.WriteLine($"[ERROR]: {message}");
        }
    }
}
