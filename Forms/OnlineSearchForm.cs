using BroScout.Data;
using BroScout.Data.Models;
using BroScout.Scraping;

namespace BroScout.Forms;

public class OnlineSearchForm : Form
{
    private readonly DatabaseManager _db;
    private readonly TransfermarktScraper _scraper;
    private List<PlayerSearchResult> _results = new();

    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private DataGridView dgvResults = null!;
    private Button btnAddToDB = null!;
    private ProgressBar progressBar = null!;
    private Label lblProgress = null!;
    private Button btnClose = null!;

    public OnlineSearchForm(DatabaseManager db)
    {
        _db = db;
        _scraper = new TransfermarktScraper();
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "🌐 İnternetten Oyuncu Ara - Transfermarkt";
        this.Size = new Size(850, 550);
        this.MinimumSize = new Size(700, 450);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9F);
        this.BackColor = Color.FromArgb(240, 240, 240);
        this.KeyPreview = true;
        this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        // ===== SEARCH BOX =====
        var grpSearch = new GroupBox
        {
            Text = " Transfermarkt'ta Oyuncu Ara ",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(10, 10),
            Size = new Size(this.ClientSize.Width - 20, 65),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.FromArgb(245, 248, 255)
        };

        var lblSearch = new Label { Text = "Oyuncu Adı:", Location = new Point(12, 28), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        txtSearch = new TextBox { Location = new Point(95, 25), Size = new Size(350, 23), Font = new Font("Segoe UI", 10F) };
        txtSearch.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { await SearchOnline(); e.SuppressKeyPress = true; } };

        btnSearch = new Button
        {
            Text = "🔍 Transfermarkt'ta Ara",
            Location = new Point(460, 23),
            Size = new Size(180, 28),
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Click += async (s, e) => await SearchOnline();

        grpSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });
        this.Controls.Add(grpSearch);

        // ===== RESULTS GRID =====
        dgvResults = new DataGridView
        {
            Location = new Point(10, 85),
            Size = new Size(this.ClientSize.Width - 20, this.ClientSize.Height - 170),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            GridColor = Color.FromArgb(200, 200, 200),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9F),
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 255) },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(50, 60, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 30,
            RowTemplate = { Height = 28 }
        };

        dgvResults.Columns.Add("colName", "İsim");
        dgvResults.Columns.Add("colPosition", "Pozisyon");
        dgvResults.Columns.Add("colClub", "Kulüp");
        dgvResults.Columns.Add("colNat", "Uyruk");
        dgvResults.Columns.Add("colAge", "Yaş");
        dgvResults.Columns.Add("colValue", "Piyasa Değeri");

        dgvResults.Columns["colName"]!.FillWeight = 25;
        dgvResults.Columns["colClub"]!.FillWeight = 20;

        this.Controls.Add(dgvResults);

        // ===== PROGRESS BAR =====
        progressBar = new ProgressBar
        {
            Location = new Point(10, this.ClientSize.Height - 75),
            Size = new Size(this.ClientSize.Width - 20, 20),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 30,
            Visible = false
        };
        this.Controls.Add(progressBar);

        lblProgress = new Label
        {
            Text = "",
            Location = new Point(10, this.ClientSize.Height - 50),
            Size = new Size(400, 20),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(0, 120, 215)
        };
        this.Controls.Add(lblProgress);

        // ===== BUTTONS =====
        btnAddToDB = new Button
        {
            Text = "✅ Seçilen Oyuncuyu Veritabanına Ekle",
            Size = new Size(280, 34),
            Location = new Point(this.ClientSize.Width - 460, this.ClientSize.Height - 53),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(0, 150, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Enabled = false
        };
        btnAddToDB.FlatAppearance.BorderSize = 0;
        btnAddToDB.Click += async (s, e) => await AddSelectedToDB();
        this.Controls.Add(btnAddToDB);

        btnClose = new Button
        {
            Text = "Kapat",
            Size = new Size(90, 34),
            Location = new Point(this.ClientSize.Width - 170, this.ClientSize.Height - 53),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(100, 100, 100),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => Close();
        this.Controls.Add(btnClose);

        dgvResults.SelectionChanged += (s, e) => btnAddToDB.Enabled = dgvResults.SelectedRows.Count > 0;
    }

    private async Task SearchOnline()
    {
        if (string.IsNullOrWhiteSpace(txtSearch.Text))
        {
            MessageBox.Show("Lütfen bir oyuncu adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetLoading(true);
        dgvResults.Rows.Clear();
        _results.Clear();

        try
        {
            var progress = new Progress<string>(msg => lblProgress.Text = msg);
            _results = await _scraper.SearchPlayersAsync(txtSearch.Text, progress);

            foreach (var r in _results)
            {
                dgvResults.Rows.Add(r.Name, r.Position, r.Club, r.Nationality, r.Age, r.MarketValue);
            }

            if (_results.Count == 0)
            {
                lblProgress.Text = "Sonuç bulunamadı. Farklı bir isim deneyin.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Arama hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblProgress.Text = "Hata oluştu!";
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async Task AddSelectedToDB()
    {
        if (dgvResults.SelectedRows.Count == 0) return;
        var rowIndex = dgvResults.SelectedRows[0].Index;
        if (rowIndex >= _results.Count) return;

        var selected = _results[rowIndex];
        if (string.IsNullOrEmpty(selected.ProfileUrl))
        {
            MessageBox.Show("Bu oyuncunun profil bağlantısı bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetLoading(true);
        lblProgress.Text = "Oyuncu detayları çekiliyor...";

        try
        {
            var progress = new Progress<string>(msg => lblProgress.Text = msg);

            // Get full player details
            var player = await _scraper.GetPlayerDetailsAsync(selected.ProfileUrl, progress);
            if (player == null)
            {
                MessageBox.Show("Oyuncu bilgileri çekilemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // If scraper couldn't get the name, use search result name
            if (string.IsNullOrEmpty(player.FullName))
                player.FullName = selected.Name;

            // Insert player into database
            var playerId = _db.InsertPlayer(player);

            // Try to get season stats
            await ScrapingHelper.RateLimitDelay();
            var stats = await _scraper.GetSeasonStatsAsync(selected.ProfileUrl, playerId, progress);
            foreach (var s in stats) _db.InsertSeasonStat(s);

            // Try to get transfer history
            await ScrapingHelper.RateLimitDelay();
            var transfers = await _scraper.GetTransferHistoryAsync(selected.ProfileUrl, playerId, progress);
            foreach (var t in transfers) _db.InsertTransfer(t);

            // Try to get injury history
            await ScrapingHelper.RateLimitDelay();
            var injuries = await _scraper.GetInjuryHistoryAsync(selected.ProfileUrl, playerId, progress);
            foreach (var i in injuries) _db.InsertInjury(i);

            lblProgress.Text = $"✓ {player.FullName} veritabanına eklendi!";
            MessageBox.Show(
                $"✅ Oyuncu başarıyla eklendi!\n\n" +
                $"İsim: {player.FullName}\n" +
                $"Kulüp: {player.CurrentClub}\n" +
                $"İstatistik: {stats.Count} sezon\n" +
                $"Transfer: {transfers.Count} kayıt\n" +
                $"Sakatlık: {injuries.Count} kayıt",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ekleme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void SetLoading(bool loading)
    {
        progressBar.Visible = loading;
        btnSearch.Enabled = !loading;
        btnAddToDB.Enabled = !loading && dgvResults.SelectedRows.Count > 0;
        txtSearch.Enabled = !loading;
        this.Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
    }
}
