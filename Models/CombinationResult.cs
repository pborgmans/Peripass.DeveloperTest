using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peripass.DeveloperTest.Models
{
    /// <summary>
    /// Result record: the parts making up the target word.
    /// </summary>
    public record CombinationResult(string Target, IReadOnlyList<string> Parts);
}
