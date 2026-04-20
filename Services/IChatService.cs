using PortfolioChatBot.Models;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Orchestrates chat turns: takes raw user input and returns a
    /// <see cref="ChatMessage"/> containing the bot's reply.
    /// </summary>
    public interface IChatService
    {
        /// <summary>Greets the user with the bot's opening message.</summary>
        ChatMessage GetGreeting();

        /// <summary>Returns a help message describing what the bot can do.</summary>
        ChatMessage GetHelp();

        /// <summary>Returns a direct response for a given intent (used by quick-action buttons).</summary>
        ChatMessage GetResponseFor(Intent intent);

        /// <summary>Routes the user's free-text input through the intent recogniser and returns a reply.</summary>
        ChatMessage Respond(string userInput);
    }
}
