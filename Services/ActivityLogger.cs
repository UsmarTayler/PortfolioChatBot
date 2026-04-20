using System;
using System.Collections.Generic;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Thread-safe in-memory implementation of <see cref="IActivityLogger"/>.
    /// </summary>
    public sealed class ActivityLogger : IActivityLogger
    {
        private readonly List<string> _entries = new();
        private readonly object _gate = new();

        /// <inheritdoc/>
        public void Log(string entry)
        {
            if (string.IsNullOrWhiteSpace(entry)) return;
            var stamped = $"[{DateTime.Now:HH:mm:ss}]  {entry}";
            lock (_gate) { _entries.Add(stamped); }
        }

        /// <inheritdoc/>
        public IReadOnlyList<string> GetEntries()
        {
            lock (_gate) { return _entries.ToArray(); }
        }

        /// <inheritdoc/>
        public void Clear()
        {
            lock (_gate) { _entries.Clear(); }
        }
    }
}
