using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk.Tests.Unit;

public class StatusTransitionValidatorTests
{
    private static readonly (Status From, Status To)[] ForbiddenTransitions =
    {
        (Status.New, Status.Closed),
        (Status.New, Status.Resolved),
        (Status.New, Status.New),
        (Status.InProgress, Status.New),
        (Status.InProgress, Status.Closed),
        (Status.InProgress, Status.InProgress),
        (Status.Resolved, Status.New),
        (Status.Resolved, Status.InProgress),
        (Status.Resolved, Status.Cancelled),
        (Status.Resolved, Status.Resolved),
        (Status.Closed, Status.New),
        (Status.Closed, Status.InProgress),
        (Status.Closed, Status.Resolved),
        (Status.Closed, Status.Cancelled),
        (Status.Closed, Status.Closed),
        (Status.Cancelled, Status.New),
        (Status.Cancelled, Status.InProgress),
        (Status.Cancelled, Status.Resolved),
        (Status.Cancelled, Status.Closed),
        (Status.Cancelled, Status.Cancelled)
    };

    [Theory]
    [InlineData(Status.New, Status.InProgress)]
    [InlineData(Status.New, Status.Cancelled)]
    [InlineData(Status.InProgress, Status.Resolved)]
    [InlineData(Status.InProgress, Status.Cancelled)]
    [InlineData(Status.Resolved, Status.Closed)]
    public void IsTransitionAllowed_AllowedTransition_ReturnsTrue(Status from, Status to)
    {
        // Arrange
        var sut = new StatusTransitionValidator();

        // Act
        var allowed = sut.IsTransitionAllowed(from, to);

        // Assert
        Assert.True(allowed);
    }

    [Fact]
    public void IsTransitionAllowed_ForbiddenTransition_ReturnsFalse()
    {
        // Arrange
        var sut = new StatusTransitionValidator();

        // Act
        var results = ForbiddenTransitions.Select(t => sut.IsTransitionAllowed(t.From, t.To)).ToArray();

        // Assert
        Assert.All(results, result => Assert.False(result));
    }
}
