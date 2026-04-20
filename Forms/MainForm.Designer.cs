using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PortfolioChatBot.Forms
{
    partial class MainForm
    {
        private IContainer components = null!;

        // Header
        private Panel    pnlHeader = null!;
        private Label    lblHeaderName = null!;
        private Label    lblHeaderSub = null!;
        private Label    lblHeaderTag = null!;

        // Chat area
        private RichTextBox rtbChat = null!;

        // Composer
        private Panel   pnlComposer = null!;
        private TextBox txtInput = null!;
        private Button  btnSend = null!;

        // Sidebar
        private Panel  pnlSidebar = null!;
        private Label  lblQuickActions = null!;
        private Button btnAbout = null!;
        private Button btnSkills = null!;
        private Button btnProjects = null!;
        private Button btnContact = null!;
        private Button btnHelp = null!;
        private Label  lblLinks = null!;
        private Button btnCopyEmail = null!;
        private Button btnOpenGitHub = null!;
        private Button btnOpenLinkedIn = null!;
        private Label  lblUtilities = null!;
        private Button btnShowLog = null!;
        private Button btnClearChat = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            SuspendLayout();

            // ─── Header ───────────────────────────────────────────
            pnlHeader = new Panel
            {
                Dock   = DockStyle.Top,
                Height = 72
            };

            lblHeaderName = new Label
            {
                Text      = "Portfolio ChatBot",
                Font      = new Font("Segoe UI Semibold", 16f),
                AutoSize  = true,
                Location  = new Point(24, 10)
            };

            lblHeaderSub = new Label
            {
                Text     = "",
                Font     = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(25, 40)
            };

            lblHeaderTag = new Label
            {
                Text      = "● Ready",
                Font      = new Font("Segoe UI Semibold", 9f),
                AutoSize  = true,
                Location  = new Point(25, 55)
            };

            pnlHeader.Controls.Add(lblHeaderName);
            pnlHeader.Controls.Add(lblHeaderSub);
            pnlHeader.Controls.Add(lblHeaderTag);

            // ─── Sidebar ──────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock    = DockStyle.Right,
                Width   = 220,
                Padding = new Padding(16)
            };

            lblQuickActions = new Label
            {
                Text     = "QUICK ACTIONS",
                Font     = new Font("Segoe UI Semibold", 8f),
                AutoSize = true,
                Location = new Point(16, 16)
            };

            btnAbout    = MakeSidebarButton("👤   About Me",        40);
            btnSkills   = MakeSidebarButton("🛠️   Skills",           78);
            btnProjects = MakeSidebarButton("📁   Projects",         116);
            btnContact  = MakeSidebarButton("📬   Contact",          154);
            btnHelp     = MakeSidebarButton("❓   Help",             192);

            lblLinks = new Label
            {
                Text     = "LINKS",
                Font     = new Font("Segoe UI Semibold", 8f),
                AutoSize = true,
                Location = new Point(16, 240)
            };

            btnCopyEmail    = MakeSidebarButton("✉   Copy Email",   264);
            btnOpenGitHub   = MakeSidebarButton("⌨   Open GitHub",  302);
            btnOpenLinkedIn = MakeSidebarButton("in  Open LinkedIn", 340);

            lblUtilities = new Label
            {
                Text     = "UTILITIES",
                Font     = new Font("Segoe UI Semibold", 8f),
                AutoSize = true,
                Location = new Point(16, 388)
            };

            btnShowLog   = MakeSidebarButton("📒   Activity Log",   412);
            btnClearChat = MakeSidebarButton("🗑   Clear Chat",     450);

            btnAbout.Click       += btnAbout_Click;
            btnSkills.Click      += btnSkills_Click;
            btnProjects.Click    += btnProjects_Click;
            btnContact.Click     += btnContact_Click;
            btnHelp.Click        += btnHelp_Click;
            btnCopyEmail.Click   += btnCopyEmail_Click;
            btnOpenGitHub.Click  += btnOpenGitHub_Click;
            btnOpenLinkedIn.Click += btnOpenLinkedIn_Click;
            btnShowLog.Click     += btnShowLog_Click;
            btnClearChat.Click   += btnClearChat_Click;

            pnlSidebar.Controls.Add(lblQuickActions);
            pnlSidebar.Controls.Add(btnAbout);
            pnlSidebar.Controls.Add(btnSkills);
            pnlSidebar.Controls.Add(btnProjects);
            pnlSidebar.Controls.Add(btnContact);
            pnlSidebar.Controls.Add(btnHelp);
            pnlSidebar.Controls.Add(lblLinks);
            pnlSidebar.Controls.Add(btnCopyEmail);
            pnlSidebar.Controls.Add(btnOpenGitHub);
            pnlSidebar.Controls.Add(btnOpenLinkedIn);
            pnlSidebar.Controls.Add(lblUtilities);
            pnlSidebar.Controls.Add(btnShowLog);
            pnlSidebar.Controls.Add(btnClearChat);

            // ─── Composer ─────────────────────────────────────────
            pnlComposer = new Panel
            {
                Dock    = DockStyle.Bottom,
                Height  = 64,
                Padding = new Padding(16, 12, 16, 12)
            };

            txtInput = new TextBox
            {
                Dock  = DockStyle.Fill,
                Font  = new Font("Segoe UI", 11f),
                Multiline = false
            };
            txtInput.KeyDown += txtInput_KeyDown;

            btnSend = new Button
            {
                Text   = "Send  ➤",
                Dock   = DockStyle.Right,
                Width  = 120,
                Font   = new Font("Segoe UI Semibold", 10f)
            };
            btnSend.Click += btnSend_Click;

            pnlComposer.Controls.Add(txtInput);
            pnlComposer.Controls.Add(btnSend);

            // ─── Chat (fills remaining space) ────────────────────
            rtbChat = new RichTextBox
            {
                Dock          = DockStyle.Fill,
                ReadOnly      = true,
                BorderStyle   = BorderStyle.None,
                Font          = new Font("Segoe UI", 10f),
                DetectUrls    = true,
                Margin        = new Padding(16)
            };

            // ─── Main Form ───────────────────────────────────────
            AutoScaleDimensions = new SizeF(7f, 15f);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(980, 640);
            MinimumSize         = new Size(820, 520);
            StartPosition       = FormStartPosition.CenterScreen;
            Text                = "Portfolio ChatBot";

            Controls.Add(rtbChat);       // fills centre
            Controls.Add(pnlSidebar);    // right
            Controls.Add(pnlComposer);   // bottom
            Controls.Add(pnlHeader);     // top

            ResumeLayout(false);
        }

        private static Button MakeSidebarButton(string text, int y)
        {
            return new Button
            {
                Text      = text,
                Location  = new Point(16, y),
                Size      = new Size(188, 34),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(10, 0, 0, 0)
            };
        }
    }
}
