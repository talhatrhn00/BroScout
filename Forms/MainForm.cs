using BroScout.Data;
using BroScout.Data.Models;

namespace BroScout.Forms;

public partial class MainForm : Form
{
    private DatabaseManager _db = null!;

    // Controls
    private MenuStrip menuStrip = null!;
    private DataGridView dgvPlayers = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripStatusLabel lblCount = null!;

    // Search controls
    private TextBox txtSearch = null!;
    private ComboBox cmbPosition = null!;
    private ComboBox cmbClub = null!;
    private ComboBox cmbNationality = null!;
    private Button btnSearch = null!;
    private Button btnOnlineSearch = null!;
    private Button btnClear = null!;
    private Button btnAddPlayer = null!;

    public MainForm()
    {
        InitializeComponent();
        InitializeDatabase();
        LoadPlayers();
        RefreshFilters();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Form settings
        this.Text = $"BroScout ⚽ - Futbol Veritabanı v{Program.GetVersion()}";
        this.Size = new Size(1200, 750);
        this.MinimumSize = new Size(900, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9F);
        this.BackColor = Color.FromArgb(240, 240, 240);
        this.KeyPreview = true;
        this.KeyDown += MainForm_KeyDown;

        // ===== MENU STRIP =====
        menuStrip = new MenuStrip();
        menuStrip.BackColor = Color.FromArgb(230, 230, 230);

        var fileMenu = new ToolStripMenuItem("Dosya");
        fileMenu.DropDownItems.Add("Yeni Oyuncu Ekle (Ctrl+N)", null, (s, e) => OpenAddPlayerForm());
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("CSV'ye Aktar", null, (s, e) => ExportToCsv());
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("Çıkış", null, (s, e) => Close());

        var playerMenu = new ToolStripMenuItem("Oyuncular");
        playerMenu.DropDownItems.Add("Tüm Oyuncuları Listele", null, (s, e) => { txtSearch.Clear(); LoadPlayers(); });
        playerMenu.DropDownItems.Add("İnternetten Sorgula (F5)", null, (s, e) => OpenOnlineSearch());
        playerMenu.DropDownItems.Add(new ToolStripSeparator());
        playerMenu.DropDownItems.Add("Seçili Oyuncuyu Sil", null, (s, e) => DeleteSelectedPlayer());

        var toolsMenu = new ToolStripMenuItem("Araçlar");
        toolsMenu.DropDownItems.Add("Veritabanını Yenile", null, (s, e) => { LoadPlayers(); RefreshFilters(); });
        toolsMenu.DropDownItems.Add("İstatistikleri Göster", null, (s, e) => ShowStats());
        toolsMenu.DropDownItems.Add(new ToolStripSeparator());
        toolsMenu.DropDownItems.Add("Toplu Oyuncu Çek", null, (s, e) => OpenBulkScraping());

        var helpMenu = new ToolStripMenuItem("Yardım");
        helpMenu.DropDownItems.Add("Kısayol Tuşları", null, (s, e) => ShowShortcuts());
        helpMenu.DropDownItems.Add("Hakkında", null, (s, e) => ShowAbout());

        menuStrip.Items.AddRange(new[] { fileMenu, playerMenu, toolsMenu, helpMenu });
        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);

        // ===== SEARCH PANEL (GroupBox - Classic Style) =====
        var grpSearch = new GroupBox
        {
            Text = " 🔍 Oyuncu Arama ",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Location = new Point(8, 30),
            Size = new Size(this.ClientSize.Width - 16, 115),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.FromArgb(245, 245, 250)
        };

        var lblName = new Label { Text = "Oyuncu Adı:", Location = new Point(12, 25), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        txtSearch = new TextBox { Location = new Point(95, 22), Size = new Size(220, 23), Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { LoadPlayers(); e.SuppressKeyPress = true; } };

        var lblPosition = new Label { Text = "Pozisyon:", Location = new Point(330, 25), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        cmbPosition = new ComboBox { Location = new Point(395, 22), Size = new Size(140, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        cmbPosition.Items.AddRange(new object[] { "Tümü", "Kaleci", "Defans", "Orta Saha", "Forvet" });
        cmbPosition.SelectedIndex = 0;

        var lblClub = new Label { Text = "Kulüp:", Location = new Point(12, 58), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        cmbClub = new ComboBox { Location = new Point(95, 55), Size = new Size(220, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };

        var lblNat = new Label { Text = "Uyruk:", Location = new Point(330, 58), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };
        cmbNationality = new ComboBox { Location = new Point(395, 55), Size = new Size(140, 23), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F, FontStyle.Regular) };

        // Buttons
        btnSearch = new Button
        {
            Text = "🔍 Ara (F2)",
            Location = new Point(560, 20),
            Size = new Size(110, 28),
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.Click += (s, e) => LoadPlayers();

        btnOnlineSearch = new Button
        {
            Text = "🌐 İnternetten Sorgula (F5)",
            Location = new Point(560, 53),
            Size = new Size(195, 28),
            BackColor = Color.FromArgb(0, 150, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOnlineSearch.FlatAppearance.BorderSize = 0;
        btnOnlineSearch.Click += (s, e) => OpenOnlineSearch();

        btnClear = new Button
        {
            Text = "✕ Temizle",
            Location = new Point(680, 20),
            Size = new Size(80, 28),
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.Click += (s, e) => ClearSearch();

        btnAddPlayer = new Button
        {
            Text = "➕ Yeni Oyuncu (Ctrl+N)",
            Location = new Point(770, 20),
            Size = new Size(170, 28),
            BackColor = Color.FromArgb(100, 50, 150),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAddPlayer.FlatAppearance.BorderSize = 0;
        btnAddPlayer.Click += (s, e) => OpenAddPlayerForm();

        var btnBulkScrape = new Button
        {
            Text = "📦 Toplu Çekme",
            Location = new Point(770, 53),
            Size = new Size(170, 28),
            BackColor = Color.FromArgb(200, 100, 0),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnBulkScrape.FlatAppearance.BorderSize = 0;
        btnBulkScrape.Click += (s, e) => OpenBulkScraping();

        // Info label
        var lblInfo = new Label
        {
            Text = "💡 İpucu: Oyuncuya çift tıklayarak detaylı bilgi sayfasına gidin.",
            Location = new Point(12, 88),
            AutoSize = true,
            Font = new Font("Segoe UI", 8F, FontStyle.Italic),
            ForeColor = Color.Gray
        };

        grpSearch.Controls.AddRange(new Control[] { lblName, txtSearch, lblPosition, cmbPosition, lblClub, cmbClub, lblNat, cmbNationality, btnSearch, btnOnlineSearch, btnClear, btnAddPlayer, btnBulkScrape, lblInfo });
        this.Controls.Add(grpSearch);

        // ===== DATA GRID VIEW =====
        dgvPlayers = new DataGridView
        {
            Location = new Point(8, 150),
            Size = new Size(this.ClientSize.Width - 16, this.ClientSize.Height - 200),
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
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(245, 248, 255) },
            DefaultCellStyle = new DataGridViewCellStyle { SelectionBackColor = Color.FromArgb(0, 120, 215), SelectionForeColor = Color.White },
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(50, 60, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter
            },
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeight = 32,
            RowTemplate = { Height = 28 }
        };

        // Columns
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", Width = 40, FillWeight = 5 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "Oyuncu Adı", FillWeight = 25 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPosition", HeaderText = "Pozisyon", FillWeight = 12 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDetailPos", HeaderText = "Detaylı Pozisyon", FillWeight = 13 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colClub", HeaderText = "Kulüp", FillWeight = 15 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colNationality", HeaderText = "Uyruk", FillWeight = 10 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAge", HeaderText = "Yaş", Width = 45, FillWeight = 5 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colValue", HeaderText = "Piyasa Değeri", FillWeight = 10 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colApps", HeaderText = "Maç", Width = 50, FillWeight = 5 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colGoals", HeaderText = "Gol", Width = 50, FillWeight = 5 });
        dgvPlayers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colAssists", HeaderText = "Asist", Width = 50, FillWeight = 5 });

        dgvPlayers.CellDoubleClick += DgvPlayers_CellDoubleClick;
        dgvPlayers.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter && dgvPlayers.SelectedRows.Count > 0) { OpenPlayerDetail(); e.Handled = true; } };

        this.Controls.Add(dgvPlayers);

        // ===== STATUS STRIP =====
        statusStrip = new StatusStrip();
        statusStrip.BackColor = Color.FromArgb(50, 60, 80);
        lblStatus = new ToolStripStatusLabel("Hazır") { ForeColor = Color.White, Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        lblCount = new ToolStripStatusLabel("Toplam: 0 oyuncu") { ForeColor = Color.LightGray, TextAlign = ContentAlignment.MiddleRight };
        var lblVersion = new ToolStripStatusLabel("BroScout v1.0") { ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleRight };
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblCount, lblVersion });
        this.Controls.Add(statusStrip);

        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void InitializeDatabase()
    {
        try
        {
            _db = new DatabaseManager();
            DatabaseInitializer.Initialize(_db);
            lblStatus.Text = "✓ Veritabanı başarıyla yüklendi.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veritabanı başlatılamadı:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "✕ Veritabanı hatası!";
        }
    }

    private void LoadPlayers()
    {
        try
        {
            dgvPlayers.Rows.Clear();

            var players = _db.SearchPlayers(
                txtSearch.Text,
                cmbPosition.SelectedItem?.ToString(),
                cmbClub.SelectedItem?.ToString(),
                cmbNationality.SelectedItem?.ToString()
            );

            foreach (var p in players)
            {
                var stats = _db.GetPlayerTotalStats(p.Id);
                dgvPlayers.Rows.Add(
                    p.Id,
                    p.ShortName ?? p.FullName,
                    p.Position ?? "-",
                    p.DetailedPosition ?? "-",
                    p.CurrentClub ?? "-",
                    p.Nationality ?? "-",
                    p.Age > 0 ? p.Age.ToString() : "-",
                    p.MarketValue ?? "-",
                    stats.totalApps,
                    stats.totalGoals,
                    stats.totalAssists
                );
            }

            lblCount.Text = $"Toplam: {players.Count} oyuncu";
            lblStatus.Text = $"✓ {players.Count} oyuncu listelendi. ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"✕ Hata: {ex.Message}";
        }
    }

    private void RefreshFilters()
    {
        cmbClub.Items.Clear();
        cmbClub.Items.Add("Tümü");
        foreach (var club in _db.GetDistinctClubs())
            cmbClub.Items.Add(club);
        cmbClub.SelectedIndex = 0;

        cmbNationality.Items.Clear();
        cmbNationality.Items.Add("Tümü");
        foreach (var nat in _db.GetDistinctNationalities())
            cmbNationality.Items.Add(nat);
        cmbNationality.SelectedIndex = 0;
    }

    private void ClearSearch()
    {
        txtSearch.Clear();
        cmbPosition.SelectedIndex = 0;
        cmbClub.SelectedIndex = 0;
        cmbNationality.SelectedIndex = 0;
        LoadPlayers();
    }

    private void DgvPlayers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        OpenPlayerDetail();
    }

    private void OpenPlayerDetail()
    {
        if (dgvPlayers.SelectedRows.Count == 0) return;
        var playerId = (long)dgvPlayers.SelectedRows[0].Cells["colId"].Value;
        var detailForm = new PlayerDetailForm(_db, playerId);
        detailForm.ShowDialog(this);
        LoadPlayers(); // Refresh after closing detail form
        RefreshFilters();
    }

    private void OpenAddPlayerForm()
    {
        var addForm = new AddEditPlayerForm(_db, null);
        if (addForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadPlayers();
            RefreshFilters();
        }
    }

    private void OpenOnlineSearch()
    {
        var onlineForm = new OnlineSearchForm(_db);
        onlineForm.ShowDialog(this);
        LoadPlayers();
        RefreshFilters();
    }

    private void OpenBulkScraping()
    {
        var bulkForm = new BulkScrapingForm(_db);
        bulkForm.ShowDialog(this);
        LoadPlayers();
        RefreshFilters();
    }

    private void DeleteSelectedPlayer()
    {
        if (dgvPlayers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen silinecek oyuncuyu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var name = dgvPlayers.SelectedRows[0].Cells["colName"].Value?.ToString();
        var id = (long)dgvPlayers.SelectedRows[0].Cells["colId"].Value;
        if (MessageBox.Show($"\"{name}\" adlı oyuncuyu silmek istediğinize emin misiniz?\n\nTüm istatistikleri, transfer geçmişi ve sakatlık kayıtları da silinecektir.",
            "Oyuncu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _db.DeletePlayer(id);
            LoadPlayers();
            RefreshFilters();
            lblStatus.Text = $"✓ \"{name}\" silindi.";
        }
    }

    private void ExportToCsv()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV Dosyası (*.csv)|*.csv",
            FileName = $"BroScout_Export_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using var writer = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8);
                // Header
                var headers = new List<string>();
                foreach (DataGridViewColumn col in dgvPlayers.Columns)
                    headers.Add(col.HeaderText);
                writer.WriteLine(string.Join(";", headers));

                // Rows
                foreach (DataGridViewRow row in dgvPlayers.Rows)
                {
                    var values = new List<string>();
                    foreach (DataGridViewCell cell in row.Cells)
                        values.Add(cell.Value?.ToString()?.Replace(";", ",") ?? "");
                    writer.WriteLine(string.Join(";", values));
                }

                lblStatus.Text = $"✓ {dgvPlayers.Rows.Count} kayıt CSV'ye aktarıldı.";
                MessageBox.Show($"Dosya başarıyla kaydedildi:\n{sfd.FileName}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dışa aktarma hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void ShowStats()
    {
        var count = _db.GetPlayerCount();
        MessageBox.Show(
            $"📊 Veritabanı İstatistikleri\n\n" +
            $"Toplam Oyuncu: {count}\n" +
            $"Veritabanı: broscout.db\n" +
            $"Son Güncelleme: {DateTime.Now:dd.MM.yyyy HH:mm}",
            "İstatistikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowShortcuts()
    {
        MessageBox.Show(
            "⌨ Kısayol Tuşları\n\n" +
            "F2       →  Ara\n" +
            "F5       →  İnternetten Sorgula\n" +
            "Ctrl+N   →  Yeni Oyuncu Ekle\n" +
            "Enter    →  Seçili Oyuncu Detayı\n" +
            "Delete   →  Seçili Oyuncuyu Sil\n" +
            "Esc      →  Çıkış",
            "Kısayol Tuşları", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowAbout()
    {
        MessageBox.Show(
            $"⚽ BroScout - Futbol Veritabanı v{Program.GetVersion()}\n\n" +
            "Kapsamlı futbol oyuncu veritabanı yönetim sistemi.\n" +
            "Transfermarkt entegrasyonu ile online oyuncu arama.\n" +
            "Otomatik güncelleme desteği.\n\n" +
            $"Versiyon: {Program.GetVersion()}\n" +
            $"Platform: .NET {Environment.Version}\n\n" +
            "© 2025 BroScout. Tüm hakları saklıdır.",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.F2:
                LoadPlayers();
                e.Handled = true;
                break;
            case Keys.F5:
                OpenOnlineSearch();
                e.Handled = true;
                break;
            case Keys.N when e.Control:
                OpenAddPlayerForm();
                e.Handled = true;
                break;
            case Keys.Delete:
                DeleteSelectedPlayer();
                e.Handled = true;
                break;
            case Keys.Escape:
                Close();
                e.Handled = true;
                break;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _db?.Dispose();
        base.OnFormClosed(e);
    }
}
