namespace PortfolioChatBot.Models
{
    /// <summary>
    /// Personal information about the developer that the bot
    /// uses when answering "Who are you?", "Tell me about yourself", etc.
    /// </summary>
    public class PersonalInfo
    {
        /// <summary>Full display name (e.g., "Tayler Usmar").</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Short professional headline (e.g., "Application &amp; Web Developer").</summary>
        public string Headline { get; set; } = string.Empty;

        /// <summary>City / country (e.g., "Johannesburg, South Africa").</summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>Current education or role (e.g., "3rd-Year BCAD Student").</summary>
        public string CurrentRole { get; set; } = string.Empty;

        /// <summary>1–3 sentence biography used in the "About" response.</summary>
        public string Bio { get; set; } = string.Empty;

        /// <summary>What kind of opportunities the developer is looking for.</summary>
        public string CareerGoal { get; set; } = string.Empty;

        /// <summary>Short tagline shown in the chat header (e.g., "Open to opportunities").</summary>
        public string Tagline { get; set; } = string.Empty;
    }
}
