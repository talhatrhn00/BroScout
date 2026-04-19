using BroScout.Data;
using BroScout.Data.Models;
using BroScout.Scraping;

namespace BroScout.Forms;

public class BulkScrapingForm : Form
{
    private readonly DatabaseManager _db;
    private readonly TransfermarktScraper _scraper;
    private CancellationTokenSource? _cts;

    private TextBox txtUrl = null!;
    private Button btnStart = null!;
    private Button btnStop = null!;
    private ProgressBar progressBar = null!;
    private Label lblStatus = null!;
    private TextBox txtLog = null!;

    public BulkScrapingForm(DatabaseManager db)
    {
        _db = db;
        _scraper = new TransfermarktScraper();
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "📦 Toplu Oyuncu Çekme - Transfermarkt";
        this.Size = new Size(800, 500);
        this.MinimumSize = new Size(600, 400);
        this.StartPosition = FormStartPosition.CenterParent;
        this.Font = new Font("Segoe UI", 9F);
        this.BackColor = Color.FromArgb(240, 240, 240);

        var lblInfo = new Label
        {
            Text = "Transfermarkt'tan takım veya lig URL'si yapıştırın. Sistem o sayfadaki tüm oyuncuları bulup sırayla indirecektir.\nÖrnek: https://www.transfermarkt.com.tr/galatasaray-istanbul/kader/verein/141",
            Location = new Point(15, 15),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Italic)
        };
        this.Controls.Add(lblInfo);

        txtUrl = new TextBox
        {
            Location = new Point(15, 55),
            Size = new Size(600, 25),
            Font = new Font("Segoe UI", 10F),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        this.Controls.Add(txtUrl);

        btnStart = new Button
        {
            Text = "▶ Başlat",
            Location = new Point(this.ClientSize.Width - 170, 52),
            Size = new Size(80, 29),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.FromArgb(0, 150, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnStart.FlatAppearance.BorderSize = 0;
        btnStart.Click += async (s, e) => await StartScrapingAsync();
        this.Controls.Add(btnStart);

        btnStop = new Button
        {
            Text = "⏹ Durdur",
            Location = new Point(this.ClientSize.Width - 85, 52),
            Size = new Size(70, 29),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.FromArgb(180, 50, 50),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Enabled = false
        };
        btnStop.FlatAppearance.BorderSize = 0;
        btnStop.Click += (s, e) => { _cts?.Cancel(); btnStop.Enabled = false; };
        this.Controls.Add(btnStop);

        progressBar = new ProgressBar
        {
            Location = new Point(15, 95),
            Size = new Size(this.ClientSize.Width - 30, 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            Style = ProgressBarStyle.Continuous
        };
        this.Controls.Add(progressBar);

        lblStatus = new Label
        {
            Text = "Hazır",
            Location = new Point(15, 120),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        this.Controls.Add(lblStatus);

        txtLog = new TextBox
        {
            Location = new Point(15, 145),
            Size = new Size(this.ClientSize.Width - 30, this.ClientSize.Height - 160),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            ReadOnly = true,
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.LightGray,
            Font = new Font("Consolas", 9F)
        };
        this.Controls.Add(txtLog);
    }

    private void Log(string message)
    {
        if (txtLog.InvokeRequired)
        {
            txtLog.Invoke(() => Log(message));
            return;
        }

        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private async Task StartScrapingAsync()
    {
        var url = txtUrl.Text.Trim();
        if (string.IsNullOrEmpty(url))
        {
            MessageBox.Show("Lütfen bir URL yapıştırın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnStart.Enabled = false;
        btnStop.Enabled = true;
        txtUrl.Enabled = false;
        txtLog.Clear();
        _cts = new CancellationTokenSource();

        try
        {
            Log("Sayfa analiz ediliyor...");
            var progress = new Progress<string>(msg => lblStatus.Text = msg);
            
            var links = await _scraper.GetPlayerLinksFromPageAsync(url, progress);
            
            if (links.Count == 0)
            {
                Log("Bu sayfada oyuncu bulunamadı. Lütfen bir kulüp kadro sayfası (kader) girdiğinizden emin olun.");
                return;
            }

            Log($"Sayfada {links.Count} oyuncu bulundu. İndirme başlıyor...");
            progressBar.Maximum = links.Count;
            progressBar.Value = 0;

            int successCount = 0;
            int skipCount = 0;

            foreach (var link in links)
            {
                if (_cts.Token.IsCancellationRequested)
                {
                    Log("Kullanıcı tarafından iptal edildi.");
                    break;
                }

                // Clean URL from parameters before check
                var cleanUrl = link.Contains("?") ? link.Split('?')[0] : link;

                // CHECK 30 DAY CACHE
                if (_db.IsPlayerRecentlyUpdated(cleanUrl, 30))
                {
                    Log($"ATLANDI: Bu oyuncu son 30 gün içinde güncellenmiş. -> {cleanUrl}");
                    skipCount++;
                    progressBar.Value++;
                    continue;
                }

                Log($"İndiriliyor: {cleanUrl}");
                lblStatus.Text = $"{successCount + skipCount + 1} / {links.Count} işleniyor...";

                try
                {
                    // 1. Get Details
                    var player = await _scraper.GetPlayerDetailsAsync(cleanUrl, progress);
                    if (player == null || string.IsNullOrEmpty(player.FullName))
                    {
                        Log($"HATA: Profil çekilemedi ({cleanUrl})");
                        progressBar.Value++;
                        continue;
                    }

                    // Insert or Update player
                    var existingId = _db.GetPlayerIdByUrl(cleanUrl);
                    long playerId = existingId;
                    
                    if (existingId > 0)
                    {
                        player.Id = existingId;
                        _db.UpdatePlayer(player);
                        // Clean old stats to replace
                        _db.DeleteSeasonStats(existingId);
                        // Delete other relations could be done here, but let's stick to simplest update for now
                        Log($"  ✓ Oyuncu güncellendi: {player.FullName}");
                    }
                    else
                    {
                        playerId = _db.InsertPlayer(player);
                        Log($"  ✓ Oyuncu eklendi: {player.FullName}");
                    }

                    // 2. Stats
                    var stats = await _scraper.GetSeasonStatsAsync(cleanUrl, playerId, null);
                    foreach (var s in stats) _db.InsertSeasonStat(s);

                    // 3. Transfers
                    var transfers = await _scraper.GetTransferHistoryAsync(cleanUrl, playerId, null);
                    // Clear old transfers if updating
                    if (existingId > 0) _db.ExecuteSql($"DELETE FROM Transfers WHERE PlayerId = {playerId}");
                    foreach (var t in transfers) _db.InsertTransfer(t);

                    // 4. Injuries
                    var injuries = await _scraper.GetInjuryHistoryAsync(cleanUrl, playerId, null);
                    if (existingId > 0) _db.ExecuteSql($"DELETE FROM Injuries WHERE PlayerId = {playerId}");
                    foreach (var i in injuries) _db.InsertInjury(i);

                    successCount++;
                }
                catch (Exception ex)
                {
                    Log($"HATA: {ex.Message}");
                }

                progressBar.Value++;
            }

            Log($"İŞLEM TAMAMLANDI! {successCount} oyuncu çekildi/güncellendi. {skipCount} oyuncu (son 30 günde) atlandı.");
        }
        catch (TaskCanceledException)
        {
            Log("İşlem iptal edildi.");
        }
        catch (Exception ex)
        {
            Log($"BEKLENMEDİK HATA: {ex.Message}");
        }
        finally
        {
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtUrl.Enabled = true;
            lblStatus.Text = "Tamamlandı / Durduruldu";
            _cts?.Dispose();
        }
    }
}
