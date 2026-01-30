using System.Collections.Generic;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Algorithms.Base
{
    public interface IAlgorithm
    {
        string Name { get; }
        string Description { get; }
        string Complexity { get; }
        Dictionary<string, string> Code { get; } // Language -> Code
        List<TraceStep> GenerateTrace(object input);
        object GenerateDefaultInput();
    }
}
