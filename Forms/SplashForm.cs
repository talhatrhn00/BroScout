namespace BroScout.Forms;

public class SplashForm : Form
{
    public SplashForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Form settings
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Size = new Size(480, 300);
        this.BackColor = Color.FromArgb(25, 35, 55);
        this.ShowInTaskbar = false;
        this.TopMost = true;
        this.DoubleBuffered = true;

        // Main panel with border effect
        var borderPanel = new Panel
        {
            Location = new Point(0, 0),
            Size = this.ClientSize,
            BackColor = Color.FromArgb(25, 35, 55)
        };

        // Accent line at top
        var accentLine = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(this.Width, 3),
            BackColor = Color.FromArgb(0, 150, 255)
        };
        borderPanel.Controls.Add(accentLine);

        // Football emoji
        var lblIcon = new Label
        {
            Text = "⚽",
            Font = new Font("Segoe UI Emoji", 42F),
            ForeColor = Color.White,
            Location = new Point(0, 35),
            Size = new Size(this.Width, 70),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblIcon);

        // App name
        var lblTitle = new Label
        {
            Text = "BroScout",
            Font = new Font("Segoe UI", 32F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(0, 110),
            Size = new Size(this.Width, 50),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblTitle);

        // Subtitle
        var lblSubtitle = new Label
        {
            Text = "Futbol Veritabanı Yönetim Sistemi",
            Font = new Font("Segoe UI", 11F),
            ForeColor = Color.FromArgb(150, 170, 200),
            Location = new Point(0, 160),
            Size = new Size(this.Width, 25),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblSubtitle);

        // Version
        var lblVersion = new Label
        {
            Text = $"v{Program.GetVersion()}",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(100, 120, 150),
            Location = new Point(0, 188),
            Size = new Size(this.Width, 20),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblVersion);

        // Loading bar background
        var loadingBg = new Panel
        {
            Location = new Point(120, 230),
            Size = new Size(240, 3),
            BackColor = Color.FromArgb(50, 65, 90)
        };
        borderPanel.Controls.Add(loadingBg);

        // Loading bar animated
        var loadingBar = new Panel
        {
            Location = new Point(120, 230),
            Size = new Size(0, 3),
            BackColor = Color.FromArgb(0, 150, 255)
        };
        borderPanel.Controls.Add(loadingBar);

        // Loading text
        var lblLoading = new Label
        {
            Text = "Veritabanı yükleniyor...",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(100, 120, 150),
            Location = new Point(0, 242),
            Size = new Size(this.Width, 18),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblLoading);

        // Copyright
        var lblCopyright = new Label
        {
            Text = "© 2025 BroScout. Tüm hakları saklıdır.",
            Font = new Font("Segoe UI", 7.5F),
            ForeColor = Color.FromArgb(70, 85, 110),
            Location = new Point(0, this.Height - 25),
            Size = new Size(this.Width, 18),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent
        };
        borderPanel.Controls.Add(lblCopyright);

        this.Controls.Add(borderPanel);

        // Animate loading bar
        var timer = new System.Windows.Forms.Timer { Interval = 20 };
        timer.Tick += (s, e) =>
        {
            if (loadingBar.Width < 240)
            {
                loadingBar.Width += 3;
            }
            else
            {
                timer.Stop();
            }
        };
        timer.Start();

        this.ResumeLayout(false);
    }

    // Allow dragging the splash screen
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left)
        {
            this.Capture = false;
            var msg = Message.Create(this.Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
            this.WndProc(ref msg);
        }
    }
}
