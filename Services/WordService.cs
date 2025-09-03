using Peripass.DeveloperTest.Interfaces;
using Peripass.DeveloperTest.Sinks.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Services
{

    internal class WordService : IWordService
    {
        public IEnumerable<string> GetWords(string path)
        {
            foreach (string line in File.ReadLines(path))
            {
                yield return line;
            }
        }
    }
}
