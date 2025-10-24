using Google.Protobuf;
using Proto2Json.ProtoCompilation;

namespace Proto2Json;

public interface IProto2Json
{
    /// <summary>
    /// Compile .proto files and cache the generated types for reuse.
    /// Returns the compiled types for reference. 
    /// The compiled proto types will be added to a dynamic assembly
    /// </summary>
    /// <param name="protoFiles">A System.IO.Stream that conmtains the .proto files.</param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException">Throws a file not found exception if the protoc executable is not found. This only happens if the Google.Protobuf.Tools is not found.</exception>
    /// <exception cref="PlatformNotSupportedException">Supported platforms are Windows/Linux/MacOSx 64 bit.</exception>
    /// <exception cref="ProtocException">Trown if the protoc process crashes or proto compilation is unsuccessful.</exception>
    Proto2JsonAssembly CompileProto(IEnumerable<Stream> protoFiles);

    /// <summary>
    /// Compile .proto files and cache the generated types for reuse.
    /// Returns the compiled types for reference. 
    /// The compiled proto types will be added to a dynamic assembly
    /// </summary>
    /// <param name="protoFileContents">A list of proto file contents.</param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException">Throws a file not found exception if the protoc executable is not found. This only happens if the Google.Protobuf.Tools is not found.</exception>
    /// <exception cref="PlatformNotSupportedException">Supported platforms are Windows/Linux/MacOSx 64 bit.</exception>
    /// <exception cref="ProtocException">Trown if the protoc process crashes or proto compilation is unsuccessful.</exception>
    Proto2JsonAssembly CompileProto(IEnumerable<string> protoFileContents);

    /// <summary>
    /// Returns a json string
    /// </summary>
    /// <param name="assembly"></param>
    /// <param name="messageName"></param>
    /// <param name="protobufMessage"></param>
    /// <param name="settings">Options JsonFormatter settings</param>
    /// <returns></returns>
    string GetJsonFromProtobufMessage(Proto2JsonAssembly assembly, string messageName, byte[] protobufMessage, JsonFormatter.Settings? settings = null);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="messageName"></param>
    /// <param name="protobufMessage"></param>
    /// <returns></returns>
    string GetJsonFromProtobufMessage(string messageName, byte[] protobufMessage, JsonFormatter.Settings? serializerSettings);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assembly"></param>
    /// <param name="messageName"></param>
    /// <param name="jsonMessage"></param>
    /// <returns></returns>
    IMessage GetProtobufMessageFromJson(Proto2JsonAssembly assembly, string messageName, string jsonMessage);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="messageName"></param>
    /// <param name="jsonMessage"></param>
    /// <returns></returns>
    IMessage GetProtobufMessageFromJson(string messageName, string jsonMessage);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="assembly"></param>
    /// <param name="messageName"></param>
    /// <param name="jsonMessage"></param>
    /// <returns></returns>
    byte[] GetProtobufByteArrayFromJson(Proto2JsonAssembly assembly, string messageName, string jsonMessage);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="messageName"></param>
    /// <param name="jsonMessage"></param>
    /// <returns></returns>
    byte[] GetProtobufByteArrayFromJson(string messageName, string jsonMessage);

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerable<Proto2JsonAssembly> GetAllCompiledAssemblies();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="messageName"></param>
    /// <returns></returns>
    Proto2JsonAssembly GetCompiledAssembly(string messageName);

    /// <summary>
    /// This unloads the whole assembly
    /// YOU WILL NOT BE ABLE TO USE ANY PROTO THAT HAS BEEN COMPILED AS PART OF THIS ASSEMBLY
    /// </summary>
    /// <param name="proto2JsonType">The assembly that was previously compiled and loaded</param>
    /// <param name="errorReason">Output parameter. Gets populated with the error reason if the unload was unsuccessful.</param>
    /// <returns>True if the unload was successful. False Otherwise</returns>
    bool TryUnloadAssembly(Proto2JsonAssembly proto2JsonType, out string errorReason);

    /// <summary>
    /// This unloads the whole assembly that this message name is part of
    /// YOU WILL NOT BE ABLE TO USE ANY PROTO THAT HAS BEEN COMPILED AS PART OF THIS ASSEMBLY
    /// </summary>
    /// <param name="messageName">The message name to look out for</param>
    /// <param name="errorReason">Error description</param>
    /// <returns>True if the unload was successful. False Otherwise</returns>
    bool TryUnloadAssembly(string messageName, out string errorReason);
}
