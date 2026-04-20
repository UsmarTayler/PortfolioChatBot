namespace PortfolioChatBot.Models
{
    /// <summary>
    /// Contact details exposed by the bot when the user asks
    /// how to get in touch.
    /// </summary>
    public class ContactInfo
    {
        /// <summary>Primary email address.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>LinkedIn profile URL.</summary>
        public string LinkedIn { get; set; } = string.Empty;

        /// <summary>GitHub profile URL.</summary>
        public string GitHub { get; set; } = string.Empty;

        /// <summary>Personal portfolio website (optional).</summary>
        public string? Website { get; set; }
    }
}
