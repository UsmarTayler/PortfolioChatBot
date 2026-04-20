using System;
using System.Linq;
using PortfolioChatBot.Models;
using PortfolioChatBot.Services;
using Xunit;

namespace PortfolioChatBot.Tests;

/// <summary>
/// Exercises <see cref="ChatService"/> with fake collaborators so each intent
/// handler can be asserted independently.
/// </summary>
public class ChatServiceTests
{
    private readonly FakePortfolioService _portfolio = new();
    private readonly FakeIntentRecognizer _recognizer = new();
    private readonly FakeActivityLogger  _logger = new();
    private readonly ChatService _sut;

    public ChatServiceTests()
    {
        _portfolio.Portfolio = new PortfolioData
        {
            Personal = new PersonalInfo
            {
                FullName    = "Test User",
                Headline    = "Test Headline",
                CurrentRole = "Test Role",
                Location    = "Test Location",
                Bio         = "Test bio content.",
                CareerGoal  = "Test career goal.",
                Tagline     = "Open to opportunities"
            },
            Skills =
            {
                new Skill { Name = "C#",   Category = "Language", ProficiencyLevel = 4 },
                new Skill { Name = "Java", Category = "Language", ProficiencyLevel = 4 }
            },
            Projects =
            {
                new Project
                {
                    Name     = "TaskFlow",
                    Tagline  = "task management",
                    Status   = "Shipped",
                    TechStack = { "C#", "ASP.NET Core" }
                }
            },
            Contact = new ContactInfo
            {
                Email    = "test@example.com",
                GitHub   = "https://github.com/testuser",
                LinkedIn = "https://linkedin.com/in/testuser"
            },
            FunFacts = { "Fact A", "Fact B" }
        };

        _sut = new ChatService(_portfolio, _recognizer, _logger);
    }

    // ─── Constructor guards ───────────────────────────────────────

    [Fact]
    public void Constructor_rejects_null_portfolio()
        => Assert.Throws<ArgumentNullException>(
            () => new ChatService(null!, _recognizer, _logger));

    [Fact]
    public void Constructor_rejects_null_recognizer()
        => Assert.Throws<ArgumentNullException>(
            () => new ChatService(_portfolio, null!, _logger));

    [Fact]
    public void Constructor_rejects_null_logger()
        => Assert.Throws<ArgumentNullException>(
            () => new ChatService(_portfolio, _recognizer, null!));

    // ─── Greeting ────────────────────────────────────────────────

    [Fact]
    public void Greeting_is_sent_by_bot_and_contains_full_name()
    {
        var msg = _sut.GetGreeting();
        Assert.Equal(MessageSender.Bot, msg.Sender);
        Assert.Contains("Test User", msg.Content);
    }

    // ─── Per-intent content ──────────────────────────────────────

    [Fact]
    public void About_response_includes_bio_and_career_goal()
    {
        var msg = _sut.GetResponseFor(Intent.About);
        Assert.Contains("Test bio content.", msg.Content);
        Assert.Contains("Test career goal.", msg.Content);
    }

    [Fact]
    public void Skills_response_includes_every_skill_name()
    {
        var msg = _sut.GetResponseFor(Intent.Skills);
        Assert.Contains("C#",       msg.Content);
        Assert.Contains("Java",     msg.Content);
        Assert.Contains("Language", msg.Content);
    }

    [Fact]
    public void Projects_response_includes_name_and_status()
    {
        var msg = _sut.GetResponseFor(Intent.Projects);
        Assert.Contains("TaskFlow", msg.Content);
        Assert.Contains("Shipped",  msg.Content);
    }

    [Fact]
    public void Contact_response_includes_all_links()
    {
        var msg = _sut.GetResponseFor(Intent.Contact);
        Assert.Contains("test@example.com",                msg.Content);
        Assert.Contains("https://github.com/testuser",     msg.Content);
        Assert.Contains("https://linkedin.com/in/testuser", msg.Content);
    }

    [Fact]
    public void Hiring_response_includes_tagline_and_email()
    {
        var msg = _sut.GetResponseFor(Intent.Hiring);
        Assert.Contains("Open to opportunities", msg.Content);
        Assert.Contains("test@example.com",      msg.Content);
    }

    [Fact]
    public void FunFact_response_returns_one_of_known_facts()
    {
        var msg = _sut.GetResponseFor(Intent.FunFact);
        Assert.True(
            msg.Content.Contains("Fact A") || msg.Content.Contains("Fact B"),
            $"Expected 'Fact A' or 'Fact B' but was: {msg.Content}");
    }

    [Fact]
    public void Unknown_intent_returns_helpful_fallback()
    {
        var msg = _sut.GetResponseFor(Intent.Unknown);
        Assert.Contains("not sure", msg.Content, StringComparison.OrdinalIgnoreCase);
    }

    // ─── Respond(): recognizer + logger integration ──────────────

    [Fact]
    public void Respond_classifies_via_recognizer()
    {
        _recognizer.NextIntent = Intent.About;
        var msg = _sut.Respond("anything");
        Assert.Contains("Test bio content.", msg.Content);
    }

    [Fact]
    public void Respond_logs_user_input_and_intent()
    {
        _recognizer.NextIntent = Intent.Projects;
        _sut.Respond("what have you built");
        Assert.Contains(_logger.GetEntries(), e => e.Contains("User: what have you built"));
        Assert.Contains(_logger.GetEntries(), e => e.Contains("Intent: Projects"));
    }

    [Fact]
    public void Respond_skips_recognizer_for_empty_input()
    {
        _recognizer.NextIntent = Intent.About;  // would otherwise return About
        var msg = _sut.Respond("   ");
        Assert.DoesNotContain("Test bio content.", msg.Content);
    }
}
