using System;
using System.Linq;
using System.Text;
using PortfolioChatBot.Models;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Default <see cref="IChatService"/> implementation. Uses an
    /// <see cref="IIntentRecognizer"/> to classify input and an
    /// <see cref="IPortfolioService"/> to source content for responses.
    /// </summary>
    public sealed class ChatService : IChatService
    {
        private readonly IPortfolioService _portfolio;
        private readonly IIntentRecognizer _recognizer;
        private readonly IActivityLogger _logger;
        private readonly Random _random = new();

        /// <summary>
        /// Creates a new <see cref="ChatService"/>.
        /// </summary>
        public ChatService(
            IPortfolioService portfolio,
            IIntentRecognizer recognizer,
            IActivityLogger logger)
        {
            _portfolio  = portfolio  ?? throw new ArgumentNullException(nameof(portfolio));
            _recognizer = recognizer ?? throw new ArgumentNullException(nameof(recognizer));
            _logger     = logger     ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <inheritdoc/>
        public ChatMessage GetGreeting()
        {
            var p = _portfolio.GetPortfolio().Personal;
            var name = string.IsNullOrWhiteSpace(p.FullName) ? "your host" : p.FullName;

            var text = new StringBuilder()
                .AppendLine($"👋  Hi! I'm the portfolio chatbot for {name}.")
                .AppendLine($"{p.Headline} · {p.Location}")
                .AppendLine()
                .AppendLine("Ask me anything — About · Skills · Projects · Contact — or use the buttons on the right.")
                .ToString()
                .TrimEnd();

            _logger.Log("Session started.");
            return new ChatMessage(MessageSender.Bot, text);
        }

        /// <inheritdoc/>
        public ChatMessage GetHelp() => GetResponseFor(Intent.Help);

        /// <inheritdoc/>
        public ChatMessage Respond(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return new ChatMessage(MessageSender.Bot, "Hmm — I didn't catch that. Try asking about my skills, projects, or how to contact me.");

            _logger.Log($"User: {userInput}");
            var intent = _recognizer.Recognize(userInput);
            _logger.Log($"Intent: {intent}");
            return GetResponseFor(intent);
        }

        /// <inheritdoc/>
        public ChatMessage GetResponseFor(Intent intent)
        {
            var data = _portfolio.GetPortfolio();

            return intent switch
            {
                Intent.Greeting => new ChatMessage(MessageSender.Bot,
                    $"Hey there! 👋 I'm {data.Personal.FullName}'s chatbot. Ask me about my background, skills, or projects."),

                Intent.About    => BuildAbout(data),
                Intent.Skills   => BuildSkills(data),
                Intent.Projects => BuildProjects(data),
                Intent.Contact  => BuildContact(data),
                Intent.Hiring   => BuildHiring(data),
                Intent.FunFact  => BuildFunFact(data),

                Intent.Thanks   => new ChatMessage(MessageSender.Bot, "Anytime! 🙌 Let me know if you'd like to dig into any project in more detail."),
                Intent.Goodbye  => new ChatMessage(MessageSender.Bot, "Thanks for stopping by — you can close the window whenever. 👋"),

                Intent.Help     => BuildHelp(data),

                _ => BuildUnknown()
            };
        }

        // ─── Response builders ───────────────────────────────────────

        private static ChatMessage BuildAbout(PortfolioData data)
        {
            var p = data.Personal;
            var sb = new StringBuilder()
                .AppendLine($"🧑‍💻  {p.FullName}")
                .AppendLine($"{p.Headline} · {p.CurrentRole} · {p.Location}")
                .AppendLine()
                .AppendLine(p.Bio);

            if (!string.IsNullOrWhiteSpace(p.CareerGoal))
                sb.AppendLine().AppendLine($"🎯  {p.CareerGoal}");

            return new ChatMessage(MessageSender.Bot, sb.ToString().TrimEnd());
        }

        private static ChatMessage BuildSkills(PortfolioData data)
        {
            if (data.Skills.Count == 0)
                return new ChatMessage(MessageSender.Bot, "No skills on record yet — check back soon!");

            var sb = new StringBuilder().AppendLine("🛠️  Skills & Tech Stack").AppendLine();

            foreach (var group in data.Skills
                         .OrderByDescending(s => s.ProficiencyLevel)
                         .GroupBy(s => string.IsNullOrWhiteSpace(s.Category) ? "Other" : s.Category))
            {
                sb.AppendLine($"· {group.Key}");
                foreach (var skill in group)
                {
                    var stars  = new string('★', skill.ProficiencyLevel) + new string('☆', 5 - skill.ProficiencyLevel);
                    var suffix = skill.InProgress ? "  (in progress)" : string.Empty;
                    sb.AppendLine($"   – {skill.Name}  {stars}{suffix}");
                }
                sb.AppendLine();
            }

            return new ChatMessage(MessageSender.Bot, sb.ToString().TrimEnd());
        }

        private static ChatMessage BuildProjects(PortfolioData data)
        {
            if (data.Projects.Count == 0)
                return new ChatMessage(MessageSender.Bot, "No projects on record yet.");

            var sb = new StringBuilder().AppendLine("📁  Featured Projects").AppendLine();

            int i = 1;
            foreach (var project in data.Projects)
            {
                sb.AppendLine($"{i++:D2}.  {project.Name}   [{project.Status}]");
                if (!string.IsNullOrWhiteSpace(project.Tagline))
                    sb.AppendLine($"     {project.Tagline}");
                if (project.TechStack.Count > 0)
                    sb.AppendLine($"     Tech: {string.Join(" · ", project.TechStack)}");
                if (!string.IsNullOrWhiteSpace(project.GitHubUrl))
                    sb.AppendLine($"     GitHub: {project.GitHubUrl}");
                sb.AppendLine();
            }

            sb.AppendLine("Want details on any one? Just type the project name.");
            return new ChatMessage(MessageSender.Bot, sb.ToString().TrimEnd());
        }

        private static ChatMessage BuildContact(PortfolioData data)
        {
            var c = data.Contact;
            var sb = new StringBuilder().AppendLine("📬  Let's connect").AppendLine();
            if (!string.IsNullOrWhiteSpace(c.Email))    sb.AppendLine($"· Email:    {c.Email}");
            if (!string.IsNullOrWhiteSpace(c.LinkedIn)) sb.AppendLine($"· LinkedIn: {c.LinkedIn}");
            if (!string.IsNullOrWhiteSpace(c.GitHub))   sb.AppendLine($"· GitHub:   {c.GitHub}");
            if (!string.IsNullOrWhiteSpace(c.Website))  sb.AppendLine($"· Website:  {c.Website}");
            sb.AppendLine().AppendLine("💡  Tip: use the quick-action buttons to copy any of these to your clipboard.");
            return new ChatMessage(MessageSender.Bot, sb.ToString().TrimEnd());
        }

        private static ChatMessage BuildHiring(PortfolioData data)
        {
            var p = data.Personal;
            var goal = string.IsNullOrWhiteSpace(p.CareerGoal)
                ? "I'm open to junior developer opportunities."
                : p.CareerGoal;

            return new ChatMessage(MessageSender.Bot,
                $"🟢  {p.Tagline}\n\n{goal}\n\nThe fastest way to reach me is by email at {data.Contact.Email}.");
        }

        private ChatMessage BuildFunFact(PortfolioData data)
        {
            if (data.FunFacts.Count == 0)
                return new ChatMessage(MessageSender.Bot, "No fun facts stored yet.");

            var fact = data.FunFacts[_random.Next(data.FunFacts.Count)];
            return new ChatMessage(MessageSender.Bot, $"🎲  Fun fact: {fact}");
        }

        private static ChatMessage BuildHelp(PortfolioData data)
        {
            var sb = new StringBuilder()
                .AppendLine("🤖  What you can ask me")
                .AppendLine()
                .AppendLine("· \"Tell me about yourself\"        → bio & background")
                .AppendLine("· \"What are your skills?\"          → tech stack & languages")
                .AppendLine("· \"Show me your projects\"          → portfolio highlights")
                .AppendLine("· \"How can I contact you?\"         → email, GitHub, LinkedIn")
                .AppendLine("· \"Are you open to opportunities?\" → hiring status")
                .AppendLine("· \"Give me a fun fact\"             → random fact")
                .AppendLine()
                .AppendLine("Or just use the quick-action buttons on the right.");

            return new ChatMessage(MessageSender.Bot, sb.ToString().TrimEnd());
        }

        private static ChatMessage BuildUnknown()
        {
            return new ChatMessage(MessageSender.Bot,
                "🤔  I'm not sure how to answer that yet.\n" +
                "Try asking about my background, skills, projects, or how to contact me — or click Help.");
        }
    }
}
