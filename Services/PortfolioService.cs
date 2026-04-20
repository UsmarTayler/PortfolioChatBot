using System;
using System.IO;
using System.Text.Json;
using PortfolioChatBot.Models;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Loads <see cref="PortfolioData"/> from a JSON file on disk.
    /// The default location is <c>Data/portfolio.json</c> inside the app directory.
    /// </summary>
    public sealed class PortfolioService : IPortfolioService
    {
        private readonly string _dataFilePath;
        private PortfolioData? _cached;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        /// <summary>
        /// Creates a new <see cref="PortfolioService"/>.
        /// </summary>
        /// <param name="dataFilePath">
        /// Absolute or relative path to the JSON file. When null, defaults to
        /// <c>Data/portfolio.json</c> under <see cref="AppContext.BaseDirectory"/>.
        /// </param>
        public PortfolioService(string? dataFilePath = null)
        {
            _dataFilePath = dataFilePath
                ?? Path.Combine(AppContext.BaseDirectory, "Data", "portfolio.json");
        }

        /// <inheritdoc/>
        public PortfolioData GetPortfolio()
        {
            if (_cached is not null)
                return _cached;

            if (!File.Exists(_dataFilePath))
            {
                // Fail soft — return an empty model so the UI can still render.
                _cached = new PortfolioData();
                return _cached;
            }

            try
            {
                string json = File.ReadAllText(_dataFilePath);
                _cached = JsonSerializer.Deserialize<PortfolioData>(json, JsonOptions)
                          ?? new PortfolioData();
            }
            catch (JsonException)
            {
                // Corrupt JSON — degrade gracefully rather than crashing the bot.
                _cached = new PortfolioData();
            }

            return _cached;
        }
    }
}
