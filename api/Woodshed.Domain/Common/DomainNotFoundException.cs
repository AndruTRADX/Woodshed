namespace Woodshed.Domain.Common;

public class DomainNotFoundException(string message) : DomainException(message);
