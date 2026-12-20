namespace Woodshed.Domain.Common;

public class DomainForbiddenException(string message) : DomainException(message);
