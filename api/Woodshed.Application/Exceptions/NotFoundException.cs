namespace Woodshed.Application.Exceptions;

public class NotFoundException(string name, object key) : Exception($"Entity \"{name}\" ({key}) has not been found")
{
    
}
