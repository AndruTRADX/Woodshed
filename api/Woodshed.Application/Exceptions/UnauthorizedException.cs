namespace Woodshed.Application.Exceptions;

public class UnauthorizedException(string message = "") : Exception(string.IsNullOrWhiteSpace(message) ? "Invalid credentials" : message)
{

}
