using System;
using System.Windows.Forms;
using PortfolioChatBot.Forms;
using PortfolioChatBot.Services;

namespace PortfolioChatBot
{
    /// <summary>
    /// Application entry point. Acts as a minimal composition root —
    /// instantiates the services and wires them into the main form.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Runs the portfolio chat application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            // ─── Composition root ─────────────────────────────────
            IPortfolioService   portfolio  = new PortfolioService();
            IIntentRecognizer   recognizer = new IntentRecognizer();
            IActivityLogger     logger     = new ActivityLogger();
            IChatService        chat       = new ChatService(portfolio, recognizer, logger);

            Application.Run(new MainForm(chat, portfolio, logger));
        }
    }
}
