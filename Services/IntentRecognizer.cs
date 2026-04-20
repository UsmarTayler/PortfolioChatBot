using System;
using System.Collections.Generic;
using System.Linq;

namespace PortfolioChatBot.Services
{
    /// <summary>
    /// Lightweight, dependency-free intent recogniser.
    /// Scores each intent by counting how many of its trigger phrases
    /// appear in the user's input and returns the highest scorer.
    /// </summary>
    /// <remarks>
    /// This is intentionally simple — a production bot would use an ML
    /// classifier, but for a WinForms portfolio demo a keyword scorer
    /// is transparent, testable, and easy for a reviewer to reason about.
    /// </remarks>
    public sealed class IntentRecognizer : IIntentRecognizer
    {
        /// <summary>Maps each intent to the phrases that trigger it.</summary>
        private static readonly Dictionary<Intent, string[]> Triggers = new()
        {
            [Intent.Greeting] = new[] { "hi", "hello", "hey", "yo", "howdy", "greetings", "good morning", "good evening", "good afternoon" },
            [Intent.About]    = new[] { "about", "who are you", "who is", "tell me about", "your background", "your story", "yourself", "introduce", "bio" },
            [Intent.Skills]   = new[] { "skill", "skills", "tech", "stack", "language", "languages", "framework", "frameworks", "tool", "tools", "proficien", "know", "what do you use", "tech stack" },
            [Intent.Projects] = new[] { "project", "projects", "portfolio", "work", "built", "build", "made", "created", "repo", "repository", "github project", "taskflow", "budget" },
            [Intent.Contact]  = new[] { "contact", "email", "reach", "get in touch", "linkedin", "github", "social", "phone", "message you", "connect" },
            [Intent.Help]     = new[] { "help", "what can you do", "what do you do", "capabilities", "how does this work", "how do you work", "commands", "options", "menu" },
            [Intent.FunFact]  = new[] { "fun fact", "random fact", "interesting", "something cool", "tell me something", "surprise me" },
            [Intent.Hiring]   = new[] { "hiring", "hire", "opportunit", "available", "open to work", "looking for", "job", "role", "position", "internship" },
            [Intent.Thanks]   = new[] { "thank", "thanks", "cheers", "appreciate", "ty " },
            [Intent.Goodbye]  = new[] { "bye", "goodbye", "see you", "later", "cya", "farewell", "exit", "quit" }
        };

        /// <inheritdoc/>
        public Intent Recognize(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
                return Intent.Unknown;

            string normalised = " " + userInput.ToLowerInvariant().Trim() + " ";

            Intent best = Intent.Unknown;
            int bestScore = 0;

            foreach (var pair in Triggers)
            {
                int score = pair.Value.Count(kw => normalised.Contains(" " + kw) || normalised.Contains(kw));
                if (score > bestScore)
                {
                    bestScore = score;
                    best = pair.Key;
                }
            }

            return best;
        }
    }
}
