namespace Hkn.Infrastructure.Cloud.Exceptions;

public class NotFoundElementException : Exception
{
    public NotFoundElementException(string elementName) :
        base($"L'élement {elementName} n'a pas été trouvé.")
    { }
}
