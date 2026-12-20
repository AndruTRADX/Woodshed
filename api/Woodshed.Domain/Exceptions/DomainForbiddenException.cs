namespace Woodshed.Domain.Exceptions;

public class DomainForbiddenException(string message) : DomainException(message);
