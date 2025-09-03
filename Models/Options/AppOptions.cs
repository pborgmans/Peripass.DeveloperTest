using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Models.Options
{

    public sealed class AppOptions
    {
        public string InputPath { get; init; } = "input.txt";
        public int TargetLength { get; init; } = 6;
        public int MinParts { get; init; } = 2;
        public int? MaxParts { get; init; } = null;
    }
}
