namespace Woodshed.Application.Exceptions;

public class BadRequestException(string message = "") : Exception(string.IsNullOrWhiteSpace(message) ? "Bad request" : message)
{

}