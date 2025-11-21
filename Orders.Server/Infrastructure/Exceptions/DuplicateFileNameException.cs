namespace Orders.Server.Infrastructure.Exceptions;

[Serializable]
public class DuplicateFileNameException : Exception
{
    public DuplicateFileNameException() { }
    public DuplicateFileNameException(string message) : base(message) { }
    public DuplicateFileNameException(string message, Exception inner) : base(message, inner) { }
}
