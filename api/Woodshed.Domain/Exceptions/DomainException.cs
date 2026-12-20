namespace Woodshed.Domain.Exceptions;

public class DomainException(string message = "") 
    : Exception(string.IsNullOrWhiteSpace(message) ? "You cannot perform this action." : message)
{

}
