using System.Collections.Generic;
using PortfolioChatBot.Models;
using PortfolioChatBot.Services;

namespace PortfolioChatBot.Tests;

/// <summary>
/// Minimal in-memory <see cref="IPortfolioService"/> used by ChatService tests.
/// </summary>
internal sealed class FakePortfolioService : IPortfolioService
{
    public PortfolioData Portfolio { get; set; } = new();
    public PortfolioData GetPortfolio() => Portfolio;
}

/// <summary>
/// Deterministic <see cref="IIntentRecognizer"/> — always returns <see cref="NextIntent"/>.
/// </summary>
internal sealed class FakeIntentRecognizer : IIntentRecognizer
{
    public Intent NextIntent { get; set; } = Intent.Unknown;
    public Intent Recognize(string userInput) => NextIntent;
}

/// <summary>
/// Captures log entries in a list so tests can assert on them.
/// </summary>
internal sealed class FakeActivityLogger : IActivityLogger
{
    private readonly List<string> _entries = new();

    public IReadOnlyList<string> GetEntries() => _entries;
    public void Log(string entry) => _entries.Add(entry);
    public void Clear() => _entries.Clear();
}
