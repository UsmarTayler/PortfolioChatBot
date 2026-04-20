using PortfolioChatBot.Models;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Exposes the loaded portfolio data to the rest of the application.
    /// </summary>
    public interface IPortfolioService
    {
        /// <summary>
        /// Returns the in-memory portfolio data. Implementations should
        /// load this from a data file on first access and cache the result.
        /// </summary>
        PortfolioData GetPortfolio();
    }
}
