using System.Collections.Generic;

namespace PortfolioChatBot.Models
{
    /// <summary>
    /// Represents a single portfolio project the bot can describe in detail.
    /// </summary>
    public class Project
    {
        /// <summary>Project name (e.g., "TaskFlow").</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Short tagline (one sentence).</summary>
        public string Tagline { get; set; } = string.Empty;

        /// <summary>Long-form description used when the user asks for details.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Status badge shown next to the project (e.g., "In Progress", "Shipped").</summary>
        public string Status { get; set; } = "Completed";

        /// <summary>Technologies / libraries used in the project.</summary>
        public List<string> TechStack { get; set; } = new();

        /// <summary>Public repository URL (optional).</summary>
        public string? GitHubUrl { get; set; }

        /// <summary>Live demo URL (optional).</summary>
        public string? LiveUrl { get; set; }

        /// <summary>Standout features the bot can call out as bullet points.</summary>
        public List<string> Highlights { get; set; } = new();
    }
}
