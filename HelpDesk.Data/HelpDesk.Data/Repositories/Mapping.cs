using HelpDesk.Core.Domain;

namespace HelpDesk.Data.Repositories;

internal static class Mapping
{
    public static DateTimeOffset ToOffset(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => new DateTimeOffset(value),
            DateTimeKind.Local => new DateTimeOffset(value.ToUniversalTime()),
            _ => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc))
        };
    }

    public static DateTime ToUtc(DateTimeOffset value) => value.UtcDateTime;

    public static Status ToStatus(int id)
    {
        if (!Enum.IsDefined(typeof(Status), id))
        {
            throw new InvalidOperationException($"В БД найден неизвестный статус заявки с id={id}.");
        }

        return (Status)id;
    }

    public static Priority ToPriority(int id)
    {
        if (!Enum.IsDefined(typeof(Priority), id))
        {
            throw new InvalidOperationException($"В БД найден неизвестный приоритет заявки с id={id}.");
        }

        return (Priority)id;
    }
}
