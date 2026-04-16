using FluentAssertions;
using PFChangs.Infrastructure.Services;

namespace PFChangs.Tests.Services;

public class NullEmailServiceTests
{
    private readonly NullEmailService _sut = new();

    [Fact]
    public async Task SendAsync_DoesNotThrow()
    {
        var act = async () => await _sut.SendAsync(
            "user@example.com",
            "Test Subject",
            "<p>Hello</p>");

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task SendAsync_CompletesSuccessfully()
    {
        var task = _sut.SendAsync("a@b.com", "s", "b");

        await task;
        task.IsCompletedSuccessfully.Should().BeTrue();
    }
}
