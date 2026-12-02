namespace HelpDesk.Core.Domain;

/// <summary>Запрошенный объект не найден.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
