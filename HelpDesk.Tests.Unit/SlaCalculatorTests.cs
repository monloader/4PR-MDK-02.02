using HelpDesk.Core.Domain;
using HelpDesk.Core.Services;

namespace HelpDesk.Tests.Unit;

public class SlaCalculatorTests
{
    [Theory]
    [InlineData(Priority.Low, 72)]
    [InlineData(Priority.Normal, 24)]
    [InlineData(Priority.High, 8)]
    [InlineData(Priority.Critical, 4)]
    public void CalculateSlaDeadline_KnownPriority_ReturnsCreatedAtPlusExpectedHours(Priority priority, int expectedHours)
    {
        // Arrange
        var createdAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);
        var sut = new SlaCalculator();

        // Act
        var deadline = sut.CalculateSlaDeadline(createdAt, priority);

        // Assert
        Assert.Equal(createdAt.AddHours(expectedHours), deadline);
    }

    [Fact]
    public void CalculateSlaDeadline_UnknownPriority_ThrowsArgumentOutOfRange()
    {
        // Arrange
        var sut = new SlaCalculator();

        // Act
        Action act = () => sut.CalculateSlaDeadline(DateTimeOffset.UtcNow, (Priority)999);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(3, 59, false)]
    [InlineData(4, 0, false)]
    [InlineData(4, 1, true)]
    public void IsOverdue_CriticalAtBoundary_ReturnsExpectedResult(int hours, int minutes, bool expected)
    {
        // Arrange
        var createdAt = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);
        var now = createdAt.AddHours(hours).AddMinutes(minutes);
        var sut = new SlaCalculator();

        // Act
        var isOverdue = sut.IsOverdue(createdAt, Priority.Critical, now);

        // Assert
        Assert.Equal(expected, isOverdue);
    }
}
