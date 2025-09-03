using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Sinks.Interfaces
{

    public interface IResultSink
    {
        void Write(string line);
    }
}
