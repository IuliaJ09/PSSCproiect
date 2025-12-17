namespace Proiect_PSSC.Domains.Exceptions;

public class InvalidExpediereException : Exception
{
        public InvalidExpediereException() { }
        public InvalidExpediereException(string? message) : base(message) { }
        public InvalidExpediereException(string? message, Exception? innerException) : base(message, innerException) { }
}