using System;
using System.IO;
using PortfolioChatBot.Services;
using Xunit;

namespace PortfolioChatBot.Tests;

/// <summary>
/// Covers JSON loading and error-handling behaviour of <see cref="PortfolioService"/>.
/// </summary>
public class PortfolioServiceTests : IDisposable
{
    private readonly string _tempFile;

    public PortfolioServiceTests()
    {
        _tempFile = Path.Combine(Path.GetTempPath(), $"portfolio-test-{Guid.NewGuid():N}.json");
    }

    [Fact]
    public void Missing_file_returns_empty_portfolio()
    {
        var sut = new PortfolioService(Path.Combine(Path.GetTempPath(), "definitely-not-here.json"));
        var data = sut.GetPortfolio();

        Assert.NotNull(data);
        Assert.Empty(data.Skills);
        Assert.Empty(data.Projects);
        Assert.Equal(string.Empty, data.Personal.FullName);
    }

    [Fact]
    public void Corrupt_json_returns_empty_portfolio_without_throwing()
    {
        File.WriteAllText(_tempFile, "{ this is not valid json !!!");
        var sut = new PortfolioService(_tempFile);

        var data = sut.GetPortfolio();
        Assert.NotNull(data);
    }

    [Fact]
    public void Valid_json_is_deserialised_case_insensitively()
    {
        File.WriteAllText(_tempFile,
            """
            {
              "personal": { "fullName": "Jane Doe", "headline": "Dev" },
              "skills":   [{ "name": "C#", "category": "Language", "proficiencyLevel": 5 }],
              "contact":  { "email": "jane@example.com" }
            }
            """);

        var sut  = new PortfolioService(_tempFile);
        var data = sut.GetPortfolio();

        Assert.Equal("Jane Doe",          data.Personal.FullName);
        Assert.Equal("Dev",               data.Personal.Headline);
        Assert.Single(data.Skills);
        Assert.Equal("C#",                data.Skills[0].Name);
        Assert.Equal(5,                   data.Skills[0].ProficiencyLevel);
        Assert.Equal("jane@example.com",  data.Contact.Email);
    }

    [Fact]
    public void Subsequent_calls_return_the_same_cached_instance()
    {
        File.WriteAllText(_tempFile, """{"personal":{"fullName":"Cached"}}""");
        var sut = new PortfolioService(_tempFile);

        var first  = sut.GetPortfolio();
        var second = sut.GetPortfolio();

        Assert.Same(first, second);
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile))
            File.Delete(_tempFile);
    }
}
