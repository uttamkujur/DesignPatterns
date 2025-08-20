using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.ChainOfResponsibilityPattern
{
    public abstract class Logger
    {
        protected Logger _next;

        public void SetNext(Logger next)
        {
            _next = next;
        }

        public void Log(LogLevel level, string message)
        {
            if (CanHandle(level))
            {
                Write(message);
            }

            _next?.Log(level, message); // Pass along the chain
        }

        protected abstract bool CanHandle(LogLevel level);
        protected abstract void Write(string message);
    }
}
