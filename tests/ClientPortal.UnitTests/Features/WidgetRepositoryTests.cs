using ClientPortal.Infrastructure.Repositories;

namespace ClientPortal.UnitTests.Features;

/// <summary>The views store dates as "MM/dd/yyyy" text. v1 parsed them with the server's culture; now always invariant.</summary>
public sealed class WidgetRepositoryTests
{
    [Fact]
    public void View_dates_round_trip_in_the_invariant_format()
    {
        Assert.Equal("03/07/2026", WidgetRepository.FormatViewDate(new DateOnly(2026, 3, 7)));
        Assert.Equal(new DateOnly(2026, 3, 7), WidgetRepository.ParseViewDate("03/07/2026"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("2026-03-07")]
    [InlineData("13/01/2026")]
    public void Malformed_view_dates_fail_as_in_v1(string? text)
    {
        Assert.Throws<FormatException>(() => WidgetRepository.ParseViewDate(text));
    }
}
