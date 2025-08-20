using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.ChainOfResponsibilityPattern
{
    public class InfoLogger : Logger
    {
        protected override bool CanHandle(LogLevel level) => level == LogLevel.Info;

        protected override void Write(string message)
        {
            Console.WriteLine($"[INFO]: {message}");
        }
    }
}
