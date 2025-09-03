using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Models.Options
{

    /// <summary>
    /// Options for the combiner. Change TargetLength/MinParts/MaxParts to adapt requirements.
    /// </summary>
    public sealed class WordCombinerOptions
    {
        public int TargetLength { get; init; } = 6;
        public int MinParts { get; init; } = 2;
        public int? MaxParts { get; init; } = null;
    }
}
