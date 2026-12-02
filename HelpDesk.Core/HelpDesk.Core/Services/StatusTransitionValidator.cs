using HelpDesk.Core.Domain;

namespace HelpDesk.Core.Services;

/// <summary>Матрица допустимых переходов статусов заявки.</summary>
public class StatusTransitionValidator
{
    private static readonly HashSet<(Status From, Status To)> AllowedTransitions = new()
    {
        (Status.New, Status.InProgress),
        (Status.New, Status.Cancelled),
        (Status.InProgress, Status.Resolved),
        (Status.InProgress, Status.Cancelled),
        (Status.Resolved, Status.Closed)
    };

    public bool IsTransitionAllowed(Status from, Status to)
    {
        return AllowedTransitions.Contains((from, to));
    }

    public IReadOnlyList<Status> GetAllowedTransitions(Status from)
    {
        return AllowedTransitions
            .Where(t => t.From == from)
            .Select(t => t.To)
            .OrderBy(s => (int)s)
            .ToList();
    }
}
