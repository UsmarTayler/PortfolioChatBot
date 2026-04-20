using PortfolioChatBot.Services;
using Xunit;

namespace PortfolioChatBot.Tests;

/// <summary>
/// Covers the keyword-scoring classifier in <see cref="IntentRecognizer"/>.
/// </summary>
public class IntentRecognizerTests
{
    private readonly IntentRecognizer _sut = new();

    [Theory]
    [InlineData("hi")]
    [InlineData("hello")]
    [InlineData("hey there")]
    [InlineData("good morning")]
    public void Greetings_are_recognised(string input)
        => Assert.Equal(Intent.Greeting, _sut.Recognize(input));

    [Theory]
    [InlineData("tell me about yourself")]
    [InlineData("who are you")]
    [InlineData("your background please")]
    [InlineData("what is your story")]
    public void About_questions_are_recognised(string input)
        => Assert.Equal(Intent.About, _sut.Recognize(input));

    [Theory]
    [InlineData("what skills do you have")]
    [InlineData("tell me about your tech stack")]
    [InlineData("which frameworks do you know")]
    [InlineData("what languages are you proficient in")]
    public void Skill_questions_are_recognised(string input)
        => Assert.Equal(Intent.Skills, _sut.Recognize(input));

    [Theory]
    [InlineData("show me your projects")]
    [InlineData("what have you built")]
    [InlineData("tell me about TaskFlow")]
    [InlineData("any portfolio projects")]
    public void Project_questions_are_recognised(string input)
        => Assert.Equal(Intent.Projects, _sut.Recognize(input));

    [Theory]
    [InlineData("how can I contact you")]
    [InlineData("what is your email")]
    [InlineData("are you on linkedin")]
    public void Contact_questions_are_recognised(string input)
        => Assert.Equal(Intent.Contact, _sut.Recognize(input));

    [Theory]
    [InlineData("bye")]
    [InlineData("goodbye")]
    [InlineData("see you later")]
    public void Farewells_are_recognised(string input)
        => Assert.Equal(Intent.Goodbye, _sut.Recognize(input));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_or_whitespace_input_returns_unknown(string input)
        => Assert.Equal(Intent.Unknown, _sut.Recognize(input));

    [Fact]
    public void Null_input_returns_unknown()
        => Assert.Equal(Intent.Unknown, _sut.Recognize(null!));

    [Fact]
    public void Random_gibberish_returns_unknown()
        => Assert.Equal(Intent.Unknown, _sut.Recognize("xyzzy plugh frobnicate"));

    [Fact]
    public void Classification_is_case_insensitive()
    {
        Assert.Equal(Intent.Projects, _sut.Recognize("SHOW ME YOUR PROJECTS"));
        Assert.Equal(Intent.Contact,  _sut.Recognize("What Is Your Email"));
    }
}
