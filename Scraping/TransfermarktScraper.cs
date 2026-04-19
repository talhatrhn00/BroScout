using HtmlAgilityPack;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using BroScout.Data.Models;

namespace BroScout.Scraping;

public class TransfermarktScraper
{
    private const string BaseUrl = "https://www.transfermarkt.com";

    /// <summary>
    /// Searches for players on Transfermarkt by name
    /// </summary>
    public async Task<List<PlayerSearchResult>> SearchPlayersAsync(string playerName, IProgress<string>? progress = null)
    {
        var results = new List<PlayerSearchResult>();

        progress?.Report("Transfermarkt'ta aranıyor...");
        var searchUrl = $"{BaseUrl}/schnellsuche/ergebnis/schnellsuche?query={Uri.EscapeDataString(playerName)}";
        var html = await ScrapingHelper.GetPageHtmlAsync(searchUrl);

        if (string.IsNullOrEmpty(html))
        {
            progress?.Report("Bağlantı kurulamadı!");
            return results;
        }

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Find player results table
        var playerTable = doc.DocumentNode.SelectNodes("//div[contains(@class,'box')]//table[contains(@class,'items')]");
        if (playerTable == null)
        {
            // Try alternate selector
            var rows = doc.DocumentNode.SelectNodes("//table[@class='items']//tbody//tr");
            if (rows == null)
            {
                progress?.Report("Sonuç bulunamadı.");
                return results;
            }

            foreach (var row in rows.Take(15))
            {
                var result = ParseSearchRow(row);
                if (result != null) results.Add(result);
            }
        }
        else
        {
            foreach (var table in playerTable)
            {
                var rows = table.SelectNodes(".//tbody//tr");
                if (rows == null) continue;

                foreach (var row in rows.Take(15))
                {
                    var result = ParseSearchRow(row);
                    if (result != null) results.Add(result);
                }
            }
        }

        progress?.Report($"{results.Count} oyuncu bulundu.");
        return results;
    }

    /// <summary>
    /// Extracts all player profile URLs from a given Transfermarkt page (e.g. a club's squad page)
    /// </summary>
    public async Task<List<string>> GetPlayerLinksFromPageAsync(string pageUrl, IProgress<string>? progress = null)
    {
        var links = new HashSet<string>();
        progress?.Report("Sayfa yükleniyor...");
        var html = await ScrapingHelper.GetPageHtmlAsync(pageUrl);

        if (string.IsNullOrEmpty(html))
        {
            progress?.Report("Bağlantı kurulamadı!");
            return links.ToList();
        }

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Find all player links in the typical tables used for squads
        var nodes = doc.DocumentNode.SelectNodes("//td[contains(@class,'hauptlink')]//a[contains(@href, '/profil/spieler/')]");
        if (nodes != null)
        {
            foreach (var node in nodes)
            {
                var href = node.GetAttributeValue("href", "");
                if (!string.IsNullOrEmpty(href))
                {
                    var fullUrl = href.StartsWith("http") ? href : BaseUrl + href;
                    // Clean up URL parameters
                    if (fullUrl.Contains("?")) fullUrl = fullUrl.Split('?')[0];
                    links.Add(fullUrl);
                }
            }
        }
        
        // Also check alternative generic profile tooltip links
        var tooltipNodes = doc.DocumentNode.SelectNodes("//a[contains(@class,'spielprofil_tooltip') and contains(@href, '/profil/spieler/')]");
        if (tooltipNodes != null)
        {
            foreach (var node in tooltipNodes)
            {
                var href = node.GetAttributeValue("href", "");
                if (!string.IsNullOrEmpty(href))
                {
                    var fullUrl = href.StartsWith("http") ? href : BaseUrl + href;
                    if (fullUrl.Contains("?")) fullUrl = fullUrl.Split('?')[0];
                    links.Add(fullUrl);
                }
            }
        }

        progress?.Report($"{links.Count} oyuncu bağlantısı bulundu.");
        return links.ToList();
    }

    /// <summary>
    /// Fetches detailed player data from their Transfermarkt profile page
    /// </summary>
    public async Task<Player?> GetPlayerDetailsAsync(string profileUrl, IProgress<string>? progress = null)
    {
        progress?.Report("Oyuncu profili yükleniyor...");
        var html = await ScrapingHelper.GetPageHtmlAsync(profileUrl);
        if (string.IsNullOrEmpty(html)) return null;

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var player = new Player
        {
            TransfermarktUrl = profileUrl,
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        // Parse header - player name
        var nameNode = doc.DocumentNode.SelectSingleNode("//h1[@class='data-header__headline-wrapper']") 
            ?? doc.DocumentNode.SelectSingleNode("//h1[contains(@class,'data-header')]");
        if (nameNode != null)
        {
            player.FullName = ScrapingHelper.CleanText(nameNode.InnerText);
            // Remove shirt number from name if present
            var shirtNode = nameNode.SelectSingleNode(".//span[@class='data-header__shirt-number']");
            if (shirtNode != null)
            {
                var shirtText = ScrapingHelper.CleanText(shirtNode.InnerText).Replace("#", "");
                player.FullName = player.FullName.Replace(shirtNode.InnerText, "").Trim();
                if (int.TryParse(shirtText, out int num))
                    player.ShirtNumber = num;
            }
        }

        // Parse player data from info table
        var infoItems = doc.DocumentNode.SelectNodes("//div[contains(@class,'info-table')]//span[contains(@class,'info-table__content')]");
        if (infoItems == null)
        {
            // Try alternate: detail data
            infoItems = doc.DocumentNode.SelectNodes("//div[@class='detail-position__content']//span") 
                ?? doc.DocumentNode.SelectNodes("//table[@class='auflistung']//td");
        }

        ParsePlayerInfo(doc, player);

        // Try to get player image
        progress?.Report("Fotoğraf indiriliyor...");
        var imgNode = doc.DocumentNode.SelectSingleNode("//img[@class='data-header__profile-image']") 
            ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class,'data-header__profile-container')]//img");
        if (imgNode != null)
        {
            var imgUrl = imgNode.GetAttributeValue("src", "");
            if (!string.IsNullOrEmpty(imgUrl) && !imgUrl.Contains("default.jpg"))
            {
                player.PhotoData = await ScrapingHelper.DownloadImageAsync(imgUrl);
            }
        }

        await ScrapingHelper.RateLimitDelay();
        return player;
    }

    /// <summary>
    /// Fetches season statistics for a player
    /// </summary>
    public async Task<List<SeasonStat>> GetSeasonStatsAsync(string profileUrl, long playerId, IProgress<string>? progress = null)
    {
        var stats = new List<SeasonStat>();
        progress?.Report("Sezon istatistikleri çekiliyor...");

        // Navigate to the stats page
        var statsUrl = profileUrl.Replace("/profil/", "/leistungsdatendetails/");
        var html = await ScrapingHelper.GetPageHtmlAsync(statsUrl);
        if (string.IsNullOrEmpty(html)) return stats;

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Try to find performance data table
        var tables = doc.DocumentNode.SelectNodes("//div[contains(@class,'box')]//table[contains(@class,'items')]");
        if (tables == null) return stats;

        foreach (var table in tables)
        {
            var rows = table.SelectNodes(".//tbody//tr");
            if (rows == null) continue;

            foreach (var row in rows)
            {
                var cells = row.SelectNodes(".//td");
                if (cells == null || cells.Count < 5) continue;

                var stat = new SeasonStat { PlayerId = playerId };

                // Try to parse season, competition, appearances, goals, assists, etc.
                try
                {
                    stat.Season = ScrapingHelper.CleanText(cells[0]?.InnerText);
                    if (string.IsNullOrEmpty(stat.Season)) continue;

                    // Competition name (may have an image/link)
                    var compLink = cells[1]?.SelectSingleNode(".//a");
                    stat.Competition = ScrapingHelper.CleanText(compLink?.GetAttributeValue("title", "") ?? cells[1]?.InnerText);

                    stat.Club = ScrapingHelper.CleanText(cells[2]?.SelectSingleNode(".//a")?.GetAttributeValue("title", "") ?? cells[2]?.InnerText);

                    // Parse numeric fields
                    int idx = 3;
                    if (cells.Count > idx) int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int apps); 
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.Appearances = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.Goals = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.Assists = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.YellowCards = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.SecondYellowCards = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0"), out int val); stat.RedCards = val; idx++; }
                    if (cells.Count > idx) { int.TryParse(ScrapingHelper.CleanText(cells[idx]?.InnerText).Replace("-", "0").Replace(".", "").Replace("'", ""), out int val); stat.MinutesPlayed = val; }

                    stats.Add(stat);
                }
                catch { /* skip malformed rows */ }
            }
        }

        progress?.Report($"{stats.Count} sezon istatistiği çekildi.");
        return stats;
    }

    /// <summary>
    /// Fetches transfer history for a player
    /// </summary>
    public async Task<List<Transfer>> GetTransferHistoryAsync(string profileUrl, long playerId, IProgress<string>? progress = null)
    {
        var transfers = new List<Transfer>();
        progress?.Report("Transfer geçmişi çekiliyor...");

        var transferUrl = profileUrl.Replace("/profil/", "/transfers/");
        var html = await ScrapingHelper.GetPageHtmlAsync(transferUrl);
        if (string.IsNullOrEmpty(html)) return transfers;

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var rows = doc.DocumentNode.SelectNodes("//div[contains(@class,'box')]//table[contains(@class,'items')]//tbody//tr");
        if (rows == null) return transfers;

        foreach (var row in rows)
        {
            var cells = row.SelectNodes(".//td");
            if (cells == null || cells.Count < 5) continue;

            try
            {
                var transfer = new Transfer
                {
                    PlayerId = playerId,
                    TransferDate = ScrapingHelper.CleanText(cells[0]?.InnerText),
                    FromClub = ScrapingHelper.CleanText(cells[1]?.SelectSingleNode(".//a")?.GetAttributeValue("title", "") ?? cells[1]?.InnerText),
                    ToClub = ScrapingHelper.CleanText(cells[2]?.SelectSingleNode(".//a")?.GetAttributeValue("title", "") ?? cells[2]?.InnerText),
                    TransferFee = ScrapingHelper.CleanText(cells[cells.Count - 1]?.InnerText)
                };

                // Determine transfer type
                var fee = transfer.TransferFee?.ToLower() ?? "";
                if (fee.Contains("loan") || fee.Contains("kiralık")) transfer.TransferType = "Kiralık";
                else if (fee.Contains("free") || fee.Contains("serbest") || fee == "-") transfer.TransferType = "Serbest";
                else if (fee.Contains("€") || fee.Contains("$")) transfer.TransferType = "Transfer";
                else transfer.TransferType = "Diğer";

                transfers.Add(transfer);
            }
            catch { /* skip malformed rows */ }
        }

        progress?.Report($"{transfers.Count} transfer kaydı çekildi.");
        return transfers;
    }

    /// <summary>
    /// Fetches injury history for a player
    /// </summary>
    public async Task<List<Injury>> GetInjuryHistoryAsync(string profileUrl, long playerId, IProgress<string>? progress = null)
    {
        var injuries = new List<Injury>();
        progress?.Report("Sakatlık geçmişi çekiliyor...");

        var injuryUrl = profileUrl.Replace("/profil/", "/verletzungen/");
        var html = await ScrapingHelper.GetPageHtmlAsync(injuryUrl);
        if (string.IsNullOrEmpty(html)) return injuries;

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        var rows = doc.DocumentNode.SelectNodes("//div[contains(@class,'box')]//table[contains(@class,'items')]//tbody//tr");
        if (rows == null) return injuries;

        foreach (var row in rows)
        {
            var cells = row.SelectNodes(".//td");
            if (cells == null || cells.Count < 4) continue;

            try
            {
                var injury = new Injury
                {
                    PlayerId = playerId,
                    InjuryType = ScrapingHelper.CleanText(cells[0]?.InnerText),
                    StartDate = ScrapingHelper.CleanText(cells[1]?.InnerText),
                    EndDate = ScrapingHelper.CleanText(cells[2]?.InnerText)
                };

                if (cells.Count > 3)
                    int.TryParse(ScrapingHelper.CleanText(cells[3]?.InnerText).Replace(" days", "").Replace(" gün", ""), out int days);
                if (cells.Count > 4)
                    int.TryParse(ScrapingHelper.CleanText(cells[4]?.InnerText).Replace("-", "0"), out int games);

                injuries.Add(injury);
            }
            catch { /* skip malformed rows */ }
        }

        progress?.Report($"{injuries.Count} sakatlık kaydı çekildi.");
        return injuries;
    }

    // ==================== PRIVATE HELPERS ====================

    private PlayerSearchResult? ParseSearchRow(HtmlNode row)
    {
        try
        {
            var result = new PlayerSearchResult();

            // Name and profile URL
            var nameLink = row.SelectSingleNode(".//td[@class='hauptlink']//a") 
                ?? row.SelectSingleNode(".//a[contains(@class,'spielprofil_tooltip')]");
            if (nameLink == null) return null;

            result.Name = ScrapingHelper.CleanText(nameLink.InnerText);
            var href = nameLink.GetAttributeValue("href", "");
            result.ProfileUrl = href.StartsWith("http") ? href : BaseUrl + href;

            // Position
            var posNode = row.SelectSingleNode(".//td[contains(@class,'zentriert')]");
            if (posNode != null)
                result.Position = ScrapingHelper.CleanText(posNode.InnerText);

            // Club
            var clubNode = row.SelectSingleNode(".//td[@class='zentriert']//img[@class='tiny_wappen']")
                ?? row.SelectSingleNode(".//td[contains(@class,'zentriert')]//a[@class='vereinprofil_tooltip']");
            if (clubNode != null)
                result.Club = clubNode.GetAttributeValue("title", "") ?? clubNode.GetAttributeValue("alt", "");

            // Try other club selectors
            if (string.IsNullOrEmpty(result.Club))
            {
                var clubLinks = row.SelectNodes(".//a[contains(@class,'vereinprofil_tooltip')]");
                if (clubLinks != null && clubLinks.Count > 0)
                    result.Club = clubLinks.Last().GetAttributeValue("title", ScrapingHelper.CleanText(clubLinks.Last().InnerText));
            }

            // Nationality flag
            var flagNode = row.SelectSingleNode(".//img[contains(@class,'flaggenrahmen')]");
            if (flagNode != null)
                result.Nationality = flagNode.GetAttributeValue("title", "");

            // Age
            var ageCells = row.SelectNodes(".//td[contains(@class,'zentriert')]");
            if (ageCells != null && ageCells.Count >= 2)
                result.Age = ScrapingHelper.CleanText(ageCells[ageCells.Count - 1]?.InnerText);

            // Market value
            var valueNode = row.SelectSingleNode(".//td[contains(@class,'rechts')]");
            if (valueNode != null)
                result.MarketValue = ScrapingHelper.CleanText(valueNode.InnerText);

            // Player photo
            var imgNode = row.SelectSingleNode(".//img[contains(@class,'bilderrahmen')]") 
                ?? row.SelectSingleNode(".//td[@class='suche-table-bild']//img");
            if (imgNode != null)
                result.ImageUrl = imgNode.GetAttributeValue("src", "");

            return result;
        }
        catch
        {
            return null;
        }
    }

    private void ParsePlayerInfo(HtmlDocument doc, Player player)
    {
        // Try to get structured info from the player data items
        var infoItems = doc.DocumentNode.SelectNodes("//div[contains(@class,'info-table')]//span");
        if (infoItems != null)
        {
            for (int i = 0; i < infoItems.Count - 1; i++)
            {
                var label = ScrapingHelper.CleanText(infoItems[i].InnerText).ToLower();
                var value = ScrapingHelper.CleanText(infoItems[i + 1].InnerText);

                MapPlayerField(player, label, value);
            }
        }

        // Try alternate layout - table-based info
        var tableRows = doc.DocumentNode.SelectNodes("//table[@class='auflistung']//tr");
        if (tableRows != null)
        {
            foreach (var row in tableRows)
            {
                var th = row.SelectSingleNode(".//th");
                var td = row.SelectSingleNode(".//td");
                if (th == null || td == null) continue;

                var label = ScrapingHelper.CleanText(th.InnerText).ToLower();
                var value = ScrapingHelper.CleanText(td.InnerText);

                MapPlayerField(player, label, value);
            }
        }

        // Get current club from header
        var clubNode = doc.DocumentNode.SelectSingleNode("//span[contains(@class,'data-header__club')]//a");
        if (clubNode != null && string.IsNullOrEmpty(player.CurrentClub))
        {
            player.CurrentClub = ScrapingHelper.CleanText(clubNode.InnerText);
        }

        // Get market value from header
        var mvNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class,'data-header__market-value')]");
        if (mvNode != null)
        {
            player.MarketValue = ScrapingHelper.CleanText(mvNode.InnerText);
        }

        // Get position detail
        var posNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class,'data-header__label')]") 
            ?? doc.DocumentNode.SelectSingleNode("//div[contains(@class,'detail-position__box')]");
        if (posNode != null && string.IsNullOrEmpty(player.DetailedPosition))
        {
            player.DetailedPosition = ScrapingHelper.CleanText(posNode.InnerText);
        }
    }

    private void MapPlayerField(Player player, string label, string value)
    {
        if (string.IsNullOrEmpty(value) || value == "N/A" || value == "-") return;

        if (label.Contains("date of birth") || label.Contains("doğum tarihi") || label.Contains("geb"))
        {
            // Try to parse date
            player.DateOfBirth = value;
        }
        else if (label.Contains("place of birth") || label.Contains("doğum yeri"))
        {
            player.PlaceOfBirth = value;
        }
        else if (label.Contains("height") || label.Contains("boy"))
        {
            var numStr = new string(value.Where(c => char.IsDigit(c)).ToArray());
            if (int.TryParse(numStr, out int h))
                player.Height = h > 100 ? h : h * 100; // normalize to cm
        }
        else if (label.Contains("citizenship") || label.Contains("uyruk") || label.Contains("nationality"))
        {
            if (string.IsNullOrEmpty(player.Nationality))
                player.Nationality = value;
            else
                player.SecondNationality = value;
        }
        else if (label.Contains("position") || label.Contains("pozisyon"))
        {
            player.DetailedPosition = value;
            // Map to general position
            var lower = value.ToLower();
            if (lower.Contains("goalkeeper") || lower.Contains("kaleci") || lower.Contains("keeper"))
                player.Position = "Kaleci";
            else if (lower.Contains("back") || lower.Contains("defans") || lower.Contains("defender"))
                player.Position = "Defans";
            else if (lower.Contains("midfield") || lower.Contains("orta saha") || lower.Contains("midfielder"))
                player.Position = "Orta Saha";
            else
                player.Position = "Forvet";
        }
        else if (label.Contains("foot") || label.Contains("ayak"))
        {
            player.PreferredFoot = value.ToLower().Contains("left") || value.ToLower().Contains("sol") ? "Sol" 
                : value.ToLower().Contains("both") || value.ToLower().Contains("her") ? "Her İkisi" : "Sağ";
        }
        else if (label.Contains("agent") || label.Contains("menajer"))
        {
            player.AgentName = value;
        }
        else if (label.Contains("joined") || label.Contains("katılma"))
        {
            player.CurrentClubSince = value;
        }
        else if (label.Contains("contract") || label.Contains("sözleşme") || label.Contains("kontrat"))
        {
            player.ContractExpiry = value;
        }
        else if (label.Contains("name in home country") || label.Contains("tam ad"))
        {
            if (!string.IsNullOrEmpty(value))
                player.FullName = value;
        }
    }
}
