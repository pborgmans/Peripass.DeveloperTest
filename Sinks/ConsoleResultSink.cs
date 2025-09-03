using Peripass.DeveloperTest.Sinks.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Sinks
{
    internal class ConsoleResultSink : IResultSink
    {
        public void Write(string line) => Console.WriteLine(line);
    }
}
