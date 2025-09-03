using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Interfaces
{
    public interface IWordService
    {
        IEnumerable<string> GetWords(string path);
    }
}
