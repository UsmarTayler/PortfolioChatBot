using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PortfolioChatBot.Models;
using PortfolioChatBot.Services;

namespace PortfolioChatBot.Forms
{
    /// <summary>
    /// Main chat window. The form is deliberately thin — all real
    /// work lives in the <see cref="IChatService"/> so the UI stays
    /// easy to swap or test.
    /// </summary>
    public partial class MainForm : Form
    {
        // ─── Theme ────────────────────────────────────────────────
        private static readonly Color C_Background    = Color.FromArgb(26, 26, 46);   // --dark
        private static readonly Color C_Panel         = Color.FromArgb(22, 33, 62);   // --dark2
        private static readonly Color C_PanelLight    = Color.FromArgb(15, 52, 96);   // --dark3
        private static readonly Color C_Text          = Color.FromArgb(224, 224, 224);
        private static readonly Color C_TextMuted     = Color.FromArgb(170, 170, 190);
        private static readonly Color C_Accent        = Color.FromArgb(72, 219, 251); // --c3 cyan
        private static readonly Color C_AccentPink    = Color.FromArgb(255, 107, 107);// --c1
        private static readonly Color C_AccentYellow  = Color.FromArgb(254, 202, 87); // --c2
        private static readonly Color C_User          = Color.FromArgb(255, 159, 243);// --c4 pink

        private readonly IChatService    _chat;
        private readonly IPortfolioService _portfolio;
        private readonly IActivityLogger _logger;

        /// <summary>
        /// Creates the main form and renders the opening greeting.
        /// </summary>
        public MainForm(IChatService chat, IPortfolioService portfolio, IActivityLogger logger)
        {
            _chat      = chat      ?? throw new ArgumentNullException(nameof(chat));
            _portfolio = portfolio ?? throw new ArgumentNullException(nameof(portfolio));
            _logger    = logger    ?? throw new ArgumentNullException(nameof(logger));

            InitializeComponent();
            ApplyTheme();
            BindHeader();
            RenderMessage(_chat.GetGreeting());
        }

        // ─── Theme & header ───────────────────────────────────────

        private void ApplyTheme()
        {
            BackColor        = C_Background;
            ForeColor        = C_Text;
            lblHeaderName.ForeColor    = C_Text;
            lblHeaderTag.ForeColor     = C_Accent;
            lblHeaderSub.ForeColor     = C_TextMuted;
            pnlHeader.BackColor        = C_Panel;
            pnlSidebar.BackColor       = C_Panel;
            pnlComposer.BackColor      = C_Panel;
            rtbChat.BackColor          = C_PanelLight;
            rtbChat.ForeColor          = C_Text;
            txtInput.BackColor         = C_PanelLight;
            txtInput.ForeColor         = C_Text;
            txtInput.BorderStyle       = BorderStyle.FixedSingle;

            StyleButton(btnSend,        C_AccentPink, Color.White);
            StyleButton(btnAbout,       C_PanelLight, C_Text);
            StyleButton(btnSkills,      C_PanelLight, C_Text);
            StyleButton(btnProjects,    C_PanelLight, C_Text);
            StyleButton(btnContact,     C_PanelLight, C_Text);
            StyleButton(btnHelp,        C_PanelLight, C_Text);
            StyleButton(btnCopyEmail,   C_AccentYellow, Color.Black);
            StyleButton(btnOpenGitHub,  C_PanelLight, C_Text);
            StyleButton(btnOpenLinkedIn,C_PanelLight, C_Text);
            StyleButton(btnShowLog,     C_PanelLight, C_TextMuted);
            StyleButton(btnClearChat,   C_PanelLight, C_TextMuted);
        }

        private static void StyleButton(Button b, Color back, Color fore)
        {
            b.FlatStyle                       = FlatStyle.Flat;
            b.FlatAppearance.BorderSize       = 0;
            b.BackColor                       = back;
            b.ForeColor                       = fore;
            b.Cursor                          = Cursors.Hand;
            b.Font                            = new Font("Segoe UI Semibold", 9.5f);
        }

        private void BindHeader()
        {
            var p = _portfolio.GetPortfolio().Personal;
            lblHeaderName.Text = string.IsNullOrWhiteSpace(p.FullName) ? "Portfolio ChatBot" : p.FullName;
            lblHeaderSub.Text  = string.Join(" · ",
                new[] { p.Headline, p.CurrentRole, p.Location }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
            lblHeaderTag.Text  = string.IsNullOrWhiteSpace(p.Tagline) ? "● Ready" : "● " + p.Tagline;
            Text               = $"{p.FullName} — Portfolio ChatBot";
        }

        // ─── Rendering ────────────────────────────────────────────

        private void RenderMessage(ChatMessage message)
        {
            if (message is null) return;

            Color headerColor = message.Sender switch
            {
                MessageSender.Bot    => C_Accent,
                MessageSender.User   => C_User,
                MessageSender.System => C_TextMuted,
                _                    => C_Text
            };

            string prefix = message.Sender switch
            {
                MessageSender.Bot    => "Bot",
                MessageSender.User   => "You",
                MessageSender.System => "System",
                _                    => "?"
            };

            Append($"{prefix}  ·  {message.TimestampUtc.ToLocalTime():HH:mm}\n",
                   headerColor, new Font("Segoe UI Semibold", 9f));
            Append(message.Content + "\n\n", C_Text, new Font("Segoe UI", 10f));

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.ScrollToCaret();
        }

        private void Append(string text, Color color, Font font)
        {
            rtbChat.SelectionStart  = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor  = color;
            rtbChat.SelectionFont   = font;
            rtbChat.AppendText(text);
        }

        // ─── Event handlers ───────────────────────────────────────

        private void btnSend_Click(object? sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;

            RenderMessage(new ChatMessage(MessageSender.User, input));
            RenderMessage(_chat.Respond(input));
            txtInput.Clear();
            txtInput.Focus();
        }

        private void txtInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                btnSend_Click(sender, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }

        private void QuickAction(Intent intent)
        {
            RenderMessage(_chat.GetResponseFor(intent));
        }

        private void btnAbout_Click   (object? s, EventArgs e) => QuickAction(Intent.About);
        private void btnSkills_Click  (object? s, EventArgs e) => QuickAction(Intent.Skills);
        private void btnProjects_Click(object? s, EventArgs e) => QuickAction(Intent.Projects);
        private void btnContact_Click (object? s, EventArgs e) => QuickAction(Intent.Contact);
        private void btnHelp_Click    (object? s, EventArgs e) => QuickAction(Intent.Help);

        private void btnCopyEmail_Click(object? sender, EventArgs e)
        {
            var email = _portfolio.GetPortfolio().Contact.Email;
            if (string.IsNullOrWhiteSpace(email))
            {
                RenderMessage(new ChatMessage(MessageSender.System, "No email on file."));
                return;
            }
            try { Clipboard.SetText(email); }
            catch { /* Clipboard access can throw in some hosts — ignore. */ }
            RenderMessage(new ChatMessage(MessageSender.System, $"📋  Copied {email} to clipboard."));
        }

        private void btnOpenGitHub_Click(object? s, EventArgs e)
            => OpenUrl(_portfolio.GetPortfolio().Contact.GitHub, "GitHub");

        private void btnOpenLinkedIn_Click(object? s, EventArgs e)
            => OpenUrl(_portfolio.GetPortfolio().Contact.LinkedIn, "LinkedIn");

        private void OpenUrl(string url, string label)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                RenderMessage(new ChatMessage(MessageSender.System, $"No {label} link on file."));
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                RenderMessage(new ChatMessage(MessageSender.System, $"🔗  Opening {label}…"));
            }
            catch (Exception ex)
            {
                RenderMessage(new ChatMessage(MessageSender.System, $"Couldn't open {label}: {ex.Message}"));
            }
        }

        private void btnShowLog_Click(object? sender, EventArgs e)
        {
            var entries = _logger.GetEntries();
            string body = entries.Count == 0
                ? "📭  The activity log is empty."
                : string.Join(Environment.NewLine, entries);

            MessageBox.Show(body, "Activity Log", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClearChat_Click(object? sender, EventArgs e)
        {
            rtbChat.Clear();
            RenderMessage(_chat.GetGreeting());
        }
    }
}
