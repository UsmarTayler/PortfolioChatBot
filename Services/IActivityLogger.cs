using System.Collections.Generic;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Appends time-stamped diagnostic entries that can be displayed
    /// to the user via the "Activity Log" menu.
    /// </summary>
    public interface IActivityLogger
    {
        /// <summary>Records a single activity entry.</summary>
        void Log(string entry);

        /// <summary>Returns a read-only snapshot of every entry logged so far.</summary>
        IReadOnlyList<string> GetEntries();

        /// <summary>Clears the activity log.</summary>
        void Clear();
    }
}
