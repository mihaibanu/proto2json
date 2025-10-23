namespace Proto2Json.ProtoCompilation;

public class ProtocException : Exception
{
    public int ExitCode { get; }

    public ProtocException(int exitCode, string message)
        : base(message)
    {
        ExitCode = exitCode;
    }

    public ProtocException(int exitCode, string message, Exception inner)
        : base(message, inner)
    {
        ExitCode = exitCode;
    }
}
