namespace Proto2Json.ProtoCompilation;

internal interface IProtoToCSharpCompiler
{
    IEnumerable<string> CompileToCShap(IEnumerable<string> protofiles);
}