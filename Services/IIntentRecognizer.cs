namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Recognises the user's intent from a free-text input.
    /// </summary>
    public interface IIntentRecognizer
    {
        /// <summary>
        /// Returns the highest-scoring <see cref="Intent"/> for the given input.
        /// If no keywords match with sufficient confidence the result is
        /// <see cref="Intent.Unknown"/>.
        /// </summary>
        /// <param name="userInput">Raw text typed by the user.</param>
        Intent Recognize(string userInput);
    }
}
