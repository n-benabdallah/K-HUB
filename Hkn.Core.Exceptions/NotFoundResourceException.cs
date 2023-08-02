namespace Hkn.Core.Exceptions;

public class NotFoundResourceException : Exception
{
    public string Id { get; set; }

    public NotFoundResourceException(string id) => Id = id;
    public NotFoundResourceException(Guid id) => Id = id.ToString();
}