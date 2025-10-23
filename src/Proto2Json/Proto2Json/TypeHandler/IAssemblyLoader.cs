namespace Proto2Json.TypeHandler;

internal interface IAssemblyLoader
{
    Proto2JsonAssembly LoadCsFile(IEnumerable<string> csFileDictionary);
    List<Proto2JsonAssembly> GetAllAssemblies();
    Proto2JsonAssembly GetAssembly(string messageName);
    bool TryUnloadAssembly(Proto2JsonAssembly assembly, out string errorReason);
    bool TryUnloadAssembly(string messageName, out string errorReason);
}