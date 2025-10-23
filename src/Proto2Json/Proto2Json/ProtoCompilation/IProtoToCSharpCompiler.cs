using System.Collections.Generic;

namespace Proto2Json.ProtoCompilation
{
    internal interface IProtoToCSharpCompiler
    {
        IDictionary<string, string> CompileToCSharp(IEnumerable<string> protofiles);
    }
}
