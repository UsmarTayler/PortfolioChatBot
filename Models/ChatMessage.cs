using System;

namespace PortfolioChatBot.Models
{
    /// <summary>Identifies who authored a chat message.</summary>
    public enum MessageSender
    {
        /// <summary>Message produced by the bot.</summary>
        Bot,

        /// <summary>Message typed by the end user.</summary>
        User,

        /// <summary>System message (errors, hints, status info).</summary>
        System
    }

    /// <summary>
    /// Immutable record of a single chat exchange — used for rendering
    /// in the UI and for persisting an activity log.
    /// </summary>
    public class ChatMessage
    {
        /// <summary>Who sent the message.</summary>
        public MessageSender Sender { get; }

        /// <summary>Plain-text content of the message.</summary>
        public string Content { get; }

        /// <summary>UTC timestamp the message was created.</summary>
        public DateTime TimestampUtc { get; }

        /// <summary>
        /// Creates a new chat message.
        /// </summary>
        /// <param name="sender">The author of the message.</param>
        /// <param name="content">Plain-text body of the message.</param>
        public ChatMessage(MessageSender sender, string content)
        {
            Sender = sender;
            Content = content ?? string.Empty;
            TimestampUtc = DateTime.UtcNow;
        }
    }
}
