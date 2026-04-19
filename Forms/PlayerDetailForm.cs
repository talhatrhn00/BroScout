using BroScout.Data;
using BroScout.Data.Models;

namespace BroScout.Forms;

public class PlayerDetailForm : Form
{
    private readonly DatabaseManager _db;
    private readonly long _playerId;
    private Player? _player;

    // Left panel controls
    private PictureBox picPlayer = null!;
    private Label lblPlayerName = null!;
    private Label lblPlayerInfo = null!;

    // Tab control
    private TabControl tabControl = null!;
    private DataGridView dgvStats = null!;
    private DataGridView dgvTransfers = null!;
    private DataGridView dgvInjuries = null!;
    private DataGridView dgvSuspensions = null!;
    private DataGridView dgvMarketValues = null!;

    // General info labels
    private Label lblFullName = null!;
    private Label lblDob = null!;
    private Label lblNationality = null!;
    private Label lblHeight = null!;
    private Label lblWeight = null!;
    private Label lblFoot = null!;
    private Label lblPosition = null!;
    private Label lblClub = null!;
    private Label lblContractSince = null!;
    private Label lblContractExpiry = null!;
    private Label lblShirtNumber = null!;
    private Label lblMarketValue = null!;
    private Label lblAgent = null!;
    private Label lblPlaceOfBirth = null!;

    public PlayerDetailForm(DatabaseManager db, long playerId)
    {
        _db = db;
        _playerId = playerId;
        InitializeComponent();
        LoadPlayerData();
    }

    private void InitializeComponent()
    {
        this.Text = "Oyuncu Detayı";
        this.Size = new Size(1050, 700);
        this.MinimumSize = new Size(850, 550);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9F);
        this.BackColor = Color.FromArgb(240, 240, 240);
        this.KeyPreview = true;
        this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

        // ===== LEFT PANEL (Player Photo + Summary) =====
        var leftPanel = new Panel
        {
            Location = new Point(8, 8),
            Size = new Size(250, this.ClientSize.Height - 60),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        picPlayer = new PictureBox
        {
            Location = new Point(25, 12),
            Size = new Size(195, 220),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(230, 230, 240),
            BorderStyle = BorderStyle.FixedSingle
        };

        lblPlayerName = new Label
        {
            Location = new Point(5, 240),
            Size = new Size(238, 35),
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(30, 40, 60)
        };

        lblPlayerInfo = new Label
        {
            Location = new Point(5, 278),
            Size = new Size(238, 20),
            Font = new Font("Segoe UI", 9F),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Gray
        };

        // Summary stats panel
        var statsSummaryPanel = new Panel
        {
            Location = new Point(10, 310),
            Size = new Size(228, 130),
            BackColor = Color.FromArgb(245, 248, 255),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblStatsTitle = new Label { Text = "📊 Kariyer Toplamı", Location = new Point(5, 5), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
        var lblTotalApps = new Label { Text = "Maç: -", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 10F), Name = "lblTotalApps" };
        var lblTotalGoals = new Label { Text = "Gol: -", Location = new Point(15, 55), AutoSize = true, Font = new Font("Segoe UI", 10F), Name = "lblTotalGoals" };
        var lblTotalAssists = new Label { Text = "Asist: -", Location = new Point(15, 80), AutoSize = true, Font = new Font("Segoe UI", 10F), Name = "lblTotalAssists" };
        var lblLastUpdate = new Label { Text = "Son Güncelleme: -", Location = new Point(5, 105), AutoSize = true, Font = new Font("Segoe UI", 7.5F), ForeColor = Color.Gray, Name = "lblLastUpdate" };

        statsSummaryPanel.Controls.AddRange(new Control[] { lblStatsTitle, lblTotalApps, lblTotalGoals, lblTotalAssists, lblLastUpdate });
        leftPanel.Controls.AddRange(new Control[] { picPlayer, lblPlayerName, lblPlayerInfo, statsSummaryPanel });
        this.Controls.Add(leftPanel);

        // ===== RIGHT PANEL (TabControl) =====
        tabControl = new TabControl
        {
            Location = new Point(265, 8),
            Size = new Size(this.ClientSize.Width - 275, this.ClientSize.Height - 60),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Font = new Font("Segoe UI", 9F)
        };

        // --- Tab 1: General Info ---
        var tabGeneral = new TabPage("📋 Genel Bilgiler");
        tabGeneral.BackColor = Color.White;
        tabGeneral.Padding = new Padding(10);

        var generalPanel = CreateInfoPanel();
        tabGeneral.Controls.Add(generalPanel);

        // --- Tab 2: Season Stats ---
        var tabStats = new TabPage("📊 Sezon İstatistikleri");
        dgvStats = CreateDataGridView();
        dgvStats.Columns.Add("colSeason", "Sezon");
        dgvStats.Columns.Add("colComp", "Müsabaka");
        dgvStats.Columns.Add("colClub", "Kulüp");
        dgvStats.Columns.Add("colApps", "Maç");
        dgvStats.Columns.Add("colGoals", "Gol");
        dgvStats.Columns.Add("colAssists", "Asist");
        dgvStats.Columns.Add("colYellow", "Sarı K.");
        dgvStats.Columns.Add("col2ndYellow", "2. Sarı");
        dgvStats.Columns.Add("colRed", "Kırmızı K.");
        dgvStats.Columns.Add("colMinutes", "Dakika");
        dgvStats.Columns.Add("colSubOn", "Girdi");
        dgvStats.Columns.Add("colSubOff", "Çıktı");
        dgvStats.Columns.Add("colPens", "Penaltı");
        dgvStats.Columns.Add("colOG", "K.K. Gol");
        tabStats.Controls.Add(dgvStats);

        // --- Tab 3: Transfers ---
        var tabTransfers = new TabPage("🔄 Transfer Geçmişi");
        dgvTransfers = CreateDataGridView();
        dgvTransfers.Columns.Add("colDate", "Tarih");
        dgvTransfers.Columns.Add("colFrom", "Gönderen Kulüp");
        dgvTransfers.Columns.Add("colTo", "Alan Kulüp");
        dgvTransfers.Columns.Add("colFee", "Transfer Bedeli");
        dgvTransfers.Columns.Add("colType", "Tür");
        tabTransfers.Controls.Add(dgvTransfers);

        // --- Tab 4: Injuries ---
        var tabInjuries = new TabPage("🏥 Sakatlık Geçmişi");
        dgvInjuries = CreateDataGridView();
        dgvInjuries.Columns.Add("colType", "Sakatlık Türü");
        dgvInjuries.Columns.Add("colStart", "Başlangıç");
        dgvInjuries.Columns.Add("colEnd", "Bitiş");
        dgvInjuries.Columns.Add("colDays", "Gün");
        dgvInjuries.Columns.Add("colGames", "Kaçırılan Maç");
        tabInjuries.Controls.Add(dgvInjuries);

        // --- Tab 5: Suspensions ---
        var tabSuspensions = new TabPage("⛔ Cezalar");
        dgvSuspensions = CreateDataGridView();
        dgvSuspensions.Columns.Add("colReason", "Sebep");
        dgvSuspensions.Columns.Add("colComp", "Müsabaka");
        dgvSuspensions.Columns.Add("colStart", "Başlangıç");
        dgvSuspensions.Columns.Add("colEnd", "Bitiş");
        dgvSuspensions.Columns.Add("colMatches", "Cezalı Maç");
        tabSuspensions.Controls.Add(dgvSuspensions);

        // --- Tab 6: Market Value ---
        var tabValue = new TabPage("💰 Piyasa Değeri");
        dgvMarketValues = CreateDataGridView();
        dgvMarketValues.Columns.Add("colDate", "Tarih");
        dgvMarketValues.Columns.Add("colValue", "Değer");
        dgvMarketValues.Columns.Add("colClub", "Kulüp");
        tabValue.Controls.Add(dgvMarketValues);

        tabControl.TabPages.AddRange(new[] { tabGeneral, tabStats, tabTransfers, tabInjuries, tabSuspensions, tabValue });
        this.Controls.Add(tabControl);

        // ===== BOTTOM BUTTONS =====
        var btnEdit = new Button
        {
            Text = "✏ Düzenle",
            Size = new Size(100, 32),
            Location = new Point(this.ClientSize.Width - 530, this.ClientSize.Height - 43),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnEdit.FlatAppearance.BorderSize = 0;
        btnEdit.Click += (s, e) => EditPlayer();

        var btnOnlineUpdate = new Button
        {
            Text = "🌐 İnternetten Güncelle",
            Size = new Size(170, 32),
            Location = new Point(this.ClientSize.Width - 420, this.ClientSize.Height - 43),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(0, 150, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOnlineUpdate.FlatAppearance.BorderSize = 0;
        btnOnlineUpdate.Click += async (s, e) => await UpdateFromOnline();

        var btnDelete = new Button
        {
            Text = "🗑 Sil",
            Size = new Size(80, 32),
            Location = new Point(this.ClientSize.Width - 240, this.ClientSize.Height - 43),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Click += (s, e) => DeletePlayer();

        var btnClose = new Button
        {
            Text = "Kapat (Esc)",
            Size = new Size(110, 32),
            Location = new Point(this.ClientSize.Width - 150, this.ClientSize.Height - 43),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            BackColor = Color.FromArgb(100, 100, 100),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (s, e) => Close();

        this.Controls.AddRange(new Control[] { btnEdit, btnOnlineUpdate, btnDelete, btnClose });
    }

    private Panel CreateInfoPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.White
        };

        int y = 10;
        int labelWidth = 140;

        lblFullName = AddInfoRow(panel, "Tam Adı:", ref y, labelWidth);
        lblDob = AddInfoRow(panel, "Doğum Tarihi:", ref y, labelWidth);
        lblPlaceOfBirth = AddInfoRow(panel, "Doğum Yeri:", ref y, labelWidth);
        lblNationality = AddInfoRow(panel, "Uyruk:", ref y, labelWidth);
        lblHeight = AddInfoRow(panel, "Boy:", ref y, labelWidth);
        lblWeight = AddInfoRow(panel, "Kilo:", ref y, labelWidth);
        lblFoot = AddInfoRow(panel, "Ayak:", ref y, labelWidth);
        lblPosition = AddInfoRow(panel, "Pozisyon:", ref y, labelWidth);
        y += 10; // Spacer
        lblClub = AddInfoRow(panel, "Kulüp:", ref y, labelWidth);
        lblShirtNumber = AddInfoRow(panel, "Forma No:", ref y, labelWidth);
        lblContractSince = AddInfoRow(panel, "Kulübe Katılım:", ref y, labelWidth);
        lblContractExpiry = AddInfoRow(panel, "Kontrat Bitiş:", ref y, labelWidth);
        lblMarketValue = AddInfoRow(panel, "Piyasa Değeri:", ref y, labelWidth);
        lblAgent = AddInfoRow(panel, "Menajer:", ref y, labelWidth);

        // Notes section
        y += 15;
        var lblNotesHeader = new Label
        {
            Text = "📝 Notlar:",
            Location = new Point(10, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        panel.Controls.Add(lblNotesHeader);

        y += 25;
        var txtNotes = new TextBox
        {
            Name = "txtNotes",
            Location = new Point(10, y),
            Size = new Size(500, 80),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 9F)
        };
        panel.Controls.Add(txtNotes);

        // Transfermarkt link
        y += 90;
        var linkTm = new LinkLabel
        {
            Text = "🔗 Transfermarkt Profili",
            Location = new Point(10, y),
            AutoSize = true,
            Name = "linkTm",
            Font = new Font("Segoe UI", 9F)
        };
        linkTm.LinkClicked += (s, e) =>
        {
            if (_player?.TransfermarktUrl != null)
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = _player.TransfermarktUrl,
                    UseShellExecute = true
                });
            }
        };
        panel.Controls.Add(linkTm);

        return panel;
    }

    private Label AddInfoRow(Panel panel, string labelText, ref int y, int labelWidth)
    {
        var lbl = new Label
        {
            Text = labelText,
            Location = new Point(10, y),
            Size = new Size(labelWidth, 20),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(80, 80, 80)
        };

        var val = new Label
        {
            Text = "-",
            Location = new Point(labelWidth + 15, y),
            Size = new Size(400, 20),
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Color.FromArgb(30, 30, 30)
        };

        panel.Controls.Add(lbl);
        panel.Controls.Add(val);
        y += 26;
        return val;
    }

    private DataGridView CreateDataGridView()
    {
        return new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            GridColor = Color.FromArgb(200, 200, 200),
            BorderStyle = BorderStyle.None,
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
            RowTemplate = { Height = 26 }
        };
    }

    private void LoadPlayerData()
    {
        _player = _db.GetPlayer(_playerId);
        if (_player == null)
        {
            MessageBox.Show("Oyuncu bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        this.Text = $"Oyuncu Detayı - {_player.ShortName ?? _player.FullName}";

        // Photo
        if (_player.PhotoData != null && _player.PhotoData.Length > 0)
        {
            try
            {
                using var ms = new MemoryStream(_player.PhotoData);
                picPlayer.Image = Image.FromStream(ms);
            }
            catch { picPlayer.Image = null; }
        }
        else
        {
            picPlayer.Image = null;
            // Draw placeholder text
            var bmp = new Bitmap(195, 220);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(230, 230, 240));
                g.DrawString("📷\nFotoğraf Yok", new Font("Segoe UI", 11F), Brushes.Gray, new RectangleF(30, 70, 140, 80), 
                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            }
            picPlayer.Image = bmp;
        }

        // Name and summary
        lblPlayerName.Text = _player.ShortName ?? _player.FullName;
        lblPlayerInfo.Text = $"{_player.Position} | {_player.CurrentClub} | {_player.Nationality}";

        // Stats summary
        var stats = _db.GetPlayerTotalStats(_playerId);
        var summaryPanel = this.Controls[0]; // left panel
        var statsPanel = summaryPanel.Controls[3]; // stats summary panel
        foreach (Control c in statsPanel.Controls)
        {
            if (c.Name == "lblTotalApps") c.Text = $"⚽ Maç: {stats.totalApps}";
            if (c.Name == "lblTotalGoals") c.Text = $"🥅 Gol: {stats.totalGoals}";
            if (c.Name == "lblTotalAssists") c.Text = $"👟 Asist: {stats.totalAssists}";
            if (c.Name == "lblLastUpdate") c.Text = $"Son Güncelleme: {_player.LastUpdated ?? "-"}";
        }

        // General info tab
        lblFullName.Text = _player.FullName;
        lblDob.Text = _player.DateOfBirth != null ? $"{_player.DateOfBirth} ({_player.Age} yaş)" : "-";
        lblPlaceOfBirth.Text = _player.PlaceOfBirth ?? "-";
        lblNationality.Text = (_player.Nationality ?? "-") + (_player.SecondNationality != null ? $" / {_player.SecondNationality}" : "");
        lblHeight.Text = _player.Height.HasValue ? $"{_player.Height} cm" : "-";
        lblWeight.Text = _player.Weight.HasValue ? $"{_player.Weight} kg" : "-";
        lblFoot.Text = _player.PreferredFoot ?? "-";
        lblPosition.Text = $"{_player.Position}" + (_player.DetailedPosition != null ? $" ({_player.DetailedPosition})" : "");
        lblClub.Text = _player.CurrentClub ?? "-";
        lblShirtNumber.Text = _player.ShirtNumber?.ToString() ?? "-";
        lblContractSince.Text = _player.CurrentClubSince ?? "-";
        lblContractExpiry.Text = _player.ContractExpiry ?? "-";
        lblMarketValue.Text = _player.MarketValue ?? "-";
        lblAgent.Text = _player.AgentName ?? "-";

        // Notes
        var notesBox = tabControl.TabPages[0].Controls[0].Controls.Find("txtNotes", true);
        if (notesBox.Length > 0 && notesBox[0] is TextBox txt)
            txt.Text = _player.Notes ?? "";

        // Load season stats
        LoadSeasonStats();
        LoadTransfers();
        LoadInjuries();
        LoadSuspensions();
        LoadMarketValues();
    }

    private void LoadSeasonStats()
    {
        dgvStats.Rows.Clear();
        var stats = _db.GetSeasonStats(_playerId);
        foreach (var s in stats)
        {
            dgvStats.Rows.Add(
                s.Season, s.Competition, s.Club,
                s.Appearances, s.Goals, s.Assists,
                s.YellowCards, s.SecondYellowCards, s.RedCards,
                s.MinutesPlayed, s.SubstitutionsOn, s.SubstitutionsOff,
                s.PenaltiesScored, s.OwnGoals
            );
        }
    }

    private void LoadTransfers()
    {
        dgvTransfers.Rows.Clear();
        var transfers = _db.GetTransfers(_playerId);
        foreach (var t in transfers)
            dgvTransfers.Rows.Add(t.TransferDate, t.FromClub, t.ToClub, t.TransferFee, t.TransferType);
    }

    private void LoadInjuries()
    {
        dgvInjuries.Rows.Clear();
        var injuries = _db.GetInjuries(_playerId);
        foreach (var i in injuries)
            dgvInjuries.Rows.Add(i.InjuryType, i.StartDate, i.EndDate, i.DaysMissed, i.GamesMissed);
    }

    private void LoadSuspensions()
    {
        dgvSuspensions.Rows.Clear();
        var suspensions = _db.GetSuspensions(_playerId);
        foreach (var s in suspensions)
            dgvSuspensions.Rows.Add(s.Reason, s.Competition, s.StartDate, s.EndDate, s.MatchesSuspended);
    }

    private void LoadMarketValues()
    {
        dgvMarketValues.Rows.Clear();
        var values = _db.GetMarketValues(_playerId);
        foreach (var v in values)
            dgvMarketValues.Rows.Add(v.Date, v.Value, v.Club);
    }

    private void EditPlayer()
    {
        var editForm = new AddEditPlayerForm(_db, _player);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadPlayerData();
        }
    }

    private async Task UpdateFromOnline()
    {
        if (_player?.TransfermarktUrl == null)
        {
            MessageBox.Show("Bu oyuncunun Transfermarkt bağlantısı yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var progress = new Progress<string>(msg => this.Text = $"Oyuncu Detayı - {msg}");

        try
        {
            this.Cursor = Cursors.WaitCursor;
            var scraper = new Scraping.TransfermarktScraper();

            // Get updated player info
            var updatedPlayer = await scraper.GetPlayerDetailsAsync(_player.TransfermarktUrl, progress);
            if (updatedPlayer != null)
            {
                updatedPlayer.Id = _player.Id;
                updatedPlayer.Notes = _player.Notes;
                _db.UpdatePlayer(updatedPlayer);

                // Get updated stats
                _db.DeleteSeasonStats(_playerId);
                var stats = await scraper.GetSeasonStatsAsync(_player.TransfermarktUrl, _playerId, progress);
                foreach (var s in stats) _db.InsertSeasonStat(s);
            }

            LoadPlayerData();
            MessageBox.Show("Oyuncu bilgileri güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Güncelleme hatası:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            this.Cursor = Cursors.Default;
            this.Text = $"Oyuncu Detayı - {_player?.ShortName ?? _player?.FullName}";
        }
    }

    private void DeletePlayer()
    {
        if (MessageBox.Show($"\"{_player?.FullName}\" silinsin mi?\n\nBu işlem geri alınamaz!",
            "Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _db.DeletePlayer(_playerId);
            Close();
        }
    }
}
