namespace PortfolioChatBot.Models
{
    /// <summary>
    /// Represents a single skill / technology the developer is
    /// proficient with (or actively learning).
    /// </summary>
    public class Skill
    {
        /// <summary>Display name of the skill (e.g., "C#", "ASP.NET Core").</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Category bucket used for grouping in the response
        /// (e.g., "Language", "Framework", "Tool", "Soft Skill").
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Self-rated proficiency on a 1–5 scale, used to sort
        /// skills when presenting them to the user.
        /// </summary>
        public int ProficiencyLevel { get; set; } = 3;

        /// <summary>True when the skill is still being learned.</summary>
        public bool InProgress { get; set; }
    }
}
