namespace Proiect_PSSC.Domains.Exceptions;

public class InvalidFacturareException: Exception
{
    public InvalidFacturareException() { }
    public InvalidFacturareException(string? message) : base(message) { }
    public InvalidFacturareException(string? message, Exception? innerException) : base(message, innerException) { }

}