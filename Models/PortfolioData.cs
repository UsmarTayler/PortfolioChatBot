using System.Collections.Generic;

namespace PortfolioChatBot.Models
{
    /// <summary>
    /// Root data model that mirrors the structure of <c>Data/portfolio.json</c>.
    /// All portfolio content shown by the chatbot is loaded into an instance
    /// of this class on startup, allowing the UI to be content-agnostic.
    /// </summary>
    public class PortfolioData
    {
        /// <summary>Personal information block (name, bio, role, etc.).</summary>
        public PersonalInfo Personal { get; set; } = new();

        /// <summary>Skills the developer wants to highlight, grouped by category.</summary>
        public List<Skill> Skills { get; set; } = new();

        /// <summary>Portfolio projects shown when the user asks about projects.</summary>
        public List<Project> Projects { get; set; } = new();

        /// <summary>Contact details and links (email, GitHub, LinkedIn, etc.).</summary>
        public ContactInfo Contact { get; set; } = new();

        /// <summary>Short, punchy facts the bot can volunteer (e.g., career goals).</summary>
        public List<string> FunFacts { get; set; } = new();
    }
}
