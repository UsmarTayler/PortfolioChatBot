namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Enumerates every intent the chatbot is able to recognise.
    /// Extending the bot is as simple as adding a new value here and
    /// wiring a handler in <see cref="ChatService"/>.
    /// </summary>
    public enum Intent
    {
        /// <summary>Fallback when no intent confidently matches.</summary>
        Unknown,

        /// <summary>Greeting — "hi", "hello", "hey".</summary>
        Greeting,

        /// <summary>"Who are you" / bio / about me question.</summary>
        About,

        /// <summary>Question about skills, tech stack, languages, frameworks.</summary>
        Skills,

        /// <summary>Question about projects / portfolio work.</summary>
        Projects,

        /// <summary>Contact details request (email, GitHub, LinkedIn).</summary>
        Contact,

        /// <summary>"What can you do?" — capabilities / help.</summary>
        Help,

        /// <summary>Request for a fun fact.</summary>
        FunFact,

        /// <summary>Hiring / opportunity questions ("are you looking for work?").</summary>
        Hiring,

        /// <summary>Thanks / politeness signals.</summary>
        Thanks,

        /// <summary>Goodbye.</summary>
        Goodbye
    }
}
