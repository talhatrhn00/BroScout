using Microsoft.Data.Sqlite;
using BroScout.Data.Models;

namespace BroScout.Data;

public class DatabaseManager : IDisposable
{
    private readonly string _connectionString;
    private SqliteConnection? _connection;

    public DatabaseManager(string dbPath = "broscout.db")
    {
        // Veritabanını kullanıcının AppData klasörüne kaydet (Program Files'a yazılamaz)
        var appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BroScout");
        Directory.CreateDirectory(appDataDir);
        var fullPath = Path.Combine(appDataDir, dbPath);
        _connectionString = $"Data Source={fullPath}";
    }

    private SqliteConnection GetConnection()
    {
        if (_connection == null || _connection.State != System.Data.ConnectionState.Open)
        {
            _connection = new SqliteConnection(_connectionString);
            _connection.Open();
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "PRAGMA journal_mode=WAL; PRAGMA foreign_keys=ON;";
            cmd.ExecuteNonQuery();
        }
        return _connection;
    }

    // ==================== PLAYER CRUD ====================

    public List<Player> SearchPlayers(string? name = null, string? position = null, 
        string? club = null, string? nationality = null)
    {
        var players = new List<Player>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();

        var conditions = new List<string>();
        if (!string.IsNullOrWhiteSpace(name))
        {
            conditions.Add("(FullName LIKE @name OR ShortName LIKE @name)");
            cmd.Parameters.AddWithValue("@name", $"%{name}%");
        }
        if (!string.IsNullOrWhiteSpace(position) && position != "Tümü")
        {
            conditions.Add("(Position = @position OR DetailedPosition = @position)");
            cmd.Parameters.AddWithValue("@position", position);
        }
        if (!string.IsNullOrWhiteSpace(club) && club != "Tümü")
        {
            conditions.Add("CurrentClub LIKE @club");
            cmd.Parameters.AddWithValue("@club", $"%{club}%");
        }
        if (!string.IsNullOrWhiteSpace(nationality) && nationality != "Tümü")
        {
            conditions.Add("(Nationality = @nationality OR SecondNationality = @nationality)");
            cmd.Parameters.AddWithValue("@nationality", nationality);
        }

        var whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";
        cmd.CommandText = $"SELECT * FROM Players {whereClause} ORDER BY FullName";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            players.Add(ReadPlayer(reader));
        }
        return players;
    }

    public Player? GetPlayer(long id)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Players WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadPlayer(reader) : null;
    }

    public long InsertPlayer(Player player)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Players 
            (FullName, ShortName, DateOfBirth, Nationality, SecondNationality, PlaceOfBirth,
             Height, Weight, PreferredFoot, Position, DetailedPosition, CurrentClub,
             CurrentClubSince, ContractExpiry, ShirtNumber, MarketValue, AgentName,
             TransfermarktUrl, PhotoData, LastUpdated, Notes)
            VALUES 
            (@FullName, @ShortName, @DateOfBirth, @Nationality, @SecondNationality, @PlaceOfBirth,
             @Height, @Weight, @PreferredFoot, @Position, @DetailedPosition, @CurrentClub,
             @CurrentClubSince, @ContractExpiry, @ShirtNumber, @MarketValue, @AgentName,
             @TransfermarktUrl, @PhotoData, @LastUpdated, @Notes);
            SELECT last_insert_rowid();";

        AddPlayerParams(cmd, player);
        return (long)cmd.ExecuteScalar()!;
    }

    public void UpdatePlayer(Player player)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Players SET
            FullName=@FullName, ShortName=@ShortName, DateOfBirth=@DateOfBirth,
            Nationality=@Nationality, SecondNationality=@SecondNationality, PlaceOfBirth=@PlaceOfBirth,
            Height=@Height, Weight=@Weight, PreferredFoot=@PreferredFoot,
            Position=@Position, DetailedPosition=@DetailedPosition, CurrentClub=@CurrentClub,
            CurrentClubSince=@CurrentClubSince, ContractExpiry=@ContractExpiry,
            ShirtNumber=@ShirtNumber, MarketValue=@MarketValue, AgentName=@AgentName,
            TransfermarktUrl=@TransfermarktUrl, PhotoData=@PhotoData,
            LastUpdated=@LastUpdated, Notes=@Notes
            WHERE Id=@Id";

        cmd.Parameters.AddWithValue("@Id", player.Id);
        AddPlayerParams(cmd, player);
        cmd.ExecuteNonQuery();
    }

    public void DeletePlayer(long id)
    {
        var conn = GetConnection();
        // Delete related data first
        foreach (var table in new[] { "SeasonStats", "Transfers", "Injuries", "MarketValueHistory", "Suspensions" })
        {
            using var delCmd = conn.CreateCommand();
            delCmd.CommandText = $"DELETE FROM {table} WHERE PlayerId = @id";
            delCmd.Parameters.AddWithValue("@id", id);
            delCmd.ExecuteNonQuery();
        }
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Players WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    // ==================== SEASON STATS ====================

    public List<SeasonStat> GetSeasonStats(long playerId)
    {
        var stats = new List<SeasonStat>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM SeasonStats WHERE PlayerId = @pid ORDER BY Season DESC, Competition";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            stats.Add(new SeasonStat
            {
                Id = reader.GetInt64(0),
                PlayerId = reader.GetInt64(1),
                Season = reader.GetString(2),
                Competition = reader.IsDBNull(3) ? null : reader.GetString(3),
                Club = reader.IsDBNull(4) ? null : reader.GetString(4),
                Appearances = reader.GetInt32(5),
                Goals = reader.GetInt32(6),
                Assists = reader.GetInt32(7),
                YellowCards = reader.GetInt32(8),
                SecondYellowCards = reader.GetInt32(9),
                RedCards = reader.GetInt32(10),
                MinutesPlayed = reader.GetInt32(11),
                SubstitutionsOn = reader.GetInt32(12),
                SubstitutionsOff = reader.GetInt32(13),
                PenaltiesScored = reader.GetInt32(14),
                CleanSheets = reader.GetInt32(15),
                GoalsConceded = reader.GetInt32(16),
                OwnGoals = reader.GetInt32(17),
                IsCurrent = reader.GetInt32(18) == 1
            });
        }
        return stats;
    }

    public void InsertSeasonStat(SeasonStat stat)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO SeasonStats 
            (PlayerId, Season, Competition, Club, Appearances, Goals, Assists,
             YellowCards, SecondYellowCards, RedCards, MinutesPlayed,
             SubstitutionsOn, SubstitutionsOff, PenaltiesScored,
             CleanSheets, GoalsConceded, OwnGoals, IsCurrent)
            VALUES 
            (@PlayerId, @Season, @Competition, @Club, @Appearances, @Goals, @Assists,
             @YellowCards, @SecondYellowCards, @RedCards, @MinutesPlayed,
             @SubstitutionsOn, @SubstitutionsOff, @PenaltiesScored,
             @CleanSheets, @GoalsConceded, @OwnGoals, @IsCurrent)";

        cmd.Parameters.AddWithValue("@PlayerId", stat.PlayerId);
        cmd.Parameters.AddWithValue("@Season", stat.Season);
        cmd.Parameters.AddWithValue("@Competition", (object?)stat.Competition ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Club", (object?)stat.Club ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Appearances", stat.Appearances);
        cmd.Parameters.AddWithValue("@Goals", stat.Goals);
        cmd.Parameters.AddWithValue("@Assists", stat.Assists);
        cmd.Parameters.AddWithValue("@YellowCards", stat.YellowCards);
        cmd.Parameters.AddWithValue("@SecondYellowCards", stat.SecondYellowCards);
        cmd.Parameters.AddWithValue("@RedCards", stat.RedCards);
        cmd.Parameters.AddWithValue("@MinutesPlayed", stat.MinutesPlayed);
        cmd.Parameters.AddWithValue("@SubstitutionsOn", stat.SubstitutionsOn);
        cmd.Parameters.AddWithValue("@SubstitutionsOff", stat.SubstitutionsOff);
        cmd.Parameters.AddWithValue("@PenaltiesScored", stat.PenaltiesScored);
        cmd.Parameters.AddWithValue("@CleanSheets", stat.CleanSheets);
        cmd.Parameters.AddWithValue("@GoalsConceded", stat.GoalsConceded);
        cmd.Parameters.AddWithValue("@OwnGoals", stat.OwnGoals);
        cmd.Parameters.AddWithValue("@IsCurrent", stat.IsCurrent ? 1 : 0);
        cmd.ExecuteNonQuery();
    }

    public void DeleteSeasonStats(long playerId)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM SeasonStats WHERE PlayerId = @pid";
        cmd.Parameters.AddWithValue("@pid", playerId);
        cmd.ExecuteNonQuery();
    }

    // ==================== TRANSFERS ====================

    public List<Transfer> GetTransfers(long playerId)
    {
        var transfers = new List<Transfer>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Transfers WHERE PlayerId = @pid ORDER BY TransferDate DESC";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            transfers.Add(new Transfer
            {
                Id = reader.GetInt64(0),
                PlayerId = reader.GetInt64(1),
                TransferDate = reader.IsDBNull(2) ? null : reader.GetString(2),
                FromClub = reader.IsDBNull(3) ? null : reader.GetString(3),
                ToClub = reader.IsDBNull(4) ? null : reader.GetString(4),
                TransferFee = reader.IsDBNull(5) ? null : reader.GetString(5),
                TransferType = reader.IsDBNull(6) ? null : reader.GetString(6)
            });
        }
        return transfers;
    }

    public void InsertTransfer(Transfer transfer)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Transfers (PlayerId, TransferDate, FromClub, ToClub, TransferFee, TransferType)
            VALUES (@PlayerId, @TransferDate, @FromClub, @ToClub, @TransferFee, @TransferType)";
        cmd.Parameters.AddWithValue("@PlayerId", transfer.PlayerId);
        cmd.Parameters.AddWithValue("@TransferDate", (object?)transfer.TransferDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@FromClub", (object?)transfer.FromClub ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ToClub", (object?)transfer.ToClub ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@TransferFee", (object?)transfer.TransferFee ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@TransferType", (object?)transfer.TransferType ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    // ==================== INJURIES ====================

    public List<Injury> GetInjuries(long playerId)
    {
        var injuries = new List<Injury>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Injuries WHERE PlayerId = @pid ORDER BY StartDate DESC";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            injuries.Add(new Injury
            {
                Id = reader.GetInt64(0),
                PlayerId = reader.GetInt64(1),
                InjuryType = reader.IsDBNull(2) ? null : reader.GetString(2),
                StartDate = reader.IsDBNull(3) ? null : reader.GetString(3),
                EndDate = reader.IsDBNull(4) ? null : reader.GetString(4),
                DaysMissed = reader.GetInt32(5),
                GamesMissed = reader.GetInt32(6)
            });
        }
        return injuries;
    }

    public void InsertInjury(Injury injury)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Injuries (PlayerId, InjuryType, StartDate, EndDate, DaysMissed, GamesMissed)
            VALUES (@PlayerId, @InjuryType, @StartDate, @EndDate, @DaysMissed, @GamesMissed)";
        cmd.Parameters.AddWithValue("@PlayerId", injury.PlayerId);
        cmd.Parameters.AddWithValue("@InjuryType", (object?)injury.InjuryType ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@StartDate", (object?)injury.StartDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@EndDate", (object?)injury.EndDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DaysMissed", injury.DaysMissed);
        cmd.Parameters.AddWithValue("@GamesMissed", injury.GamesMissed);
        cmd.ExecuteNonQuery();
    }

    // ==================== MARKET VALUE ====================

    public List<MarketValue> GetMarketValues(long playerId)
    {
        var values = new List<MarketValue>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM MarketValueHistory WHERE PlayerId = @pid ORDER BY Date DESC";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            values.Add(new MarketValue
            {
                Id = reader.GetInt64(0),
                PlayerId = reader.GetInt64(1),
                Date = reader.IsDBNull(2) ? null : reader.GetString(2),
                Value = reader.IsDBNull(3) ? null : reader.GetString(3),
                Club = reader.IsDBNull(4) ? null : reader.GetString(4)
            });
        }
        return values;
    }

    public void InsertMarketValue(MarketValue mv)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO MarketValueHistory (PlayerId, Date, Value, Club)
            VALUES (@PlayerId, @Date, @Value, @Club)";
        cmd.Parameters.AddWithValue("@PlayerId", mv.PlayerId);
        cmd.Parameters.AddWithValue("@Date", (object?)mv.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Value", (object?)mv.Value ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Club", (object?)mv.Club ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    // ==================== SUSPENSIONS ====================

    public List<Suspension> GetSuspensions(long playerId)
    {
        var suspensions = new List<Suspension>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Suspensions WHERE PlayerId = @pid ORDER BY StartDate DESC";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            suspensions.Add(new Suspension
            {
                Id = reader.GetInt64(0),
                PlayerId = reader.GetInt64(1),
                Reason = reader.IsDBNull(2) ? null : reader.GetString(2),
                Competition = reader.IsDBNull(3) ? null : reader.GetString(3),
                StartDate = reader.IsDBNull(4) ? null : reader.GetString(4),
                EndDate = reader.IsDBNull(5) ? null : reader.GetString(5),
                MatchesSuspended = reader.GetInt32(6)
            });
        }
        return suspensions;
    }

    public void InsertSuspension(Suspension suspension)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Suspensions (PlayerId, Reason, Competition, StartDate, EndDate, MatchesSuspended)
            VALUES (@PlayerId, @Reason, @Competition, @StartDate, @EndDate, @MatchesSuspended)";
        cmd.Parameters.AddWithValue("@PlayerId", suspension.PlayerId);
        cmd.Parameters.AddWithValue("@Reason", (object?)suspension.Reason ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Competition", (object?)suspension.Competition ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@StartDate", (object?)suspension.StartDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@EndDate", (object?)suspension.EndDate ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@MatchesSuspended", suspension.MatchesSuspended);
        cmd.ExecuteNonQuery();
    }

    // ==================== TABLE MANAGEMENT ====================

    public void ExecuteSql(string sql)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }

    // ==================== UTILITY ====================

    public List<string> GetDistinctClubs()
    {
        var clubs = new List<string>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT DISTINCT CurrentClub FROM Players WHERE CurrentClub IS NOT NULL ORDER BY CurrentClub";
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) clubs.Add(reader.GetString(0));
        return clubs;
    }

    public List<string> GetDistinctNationalities()
    {
        var nations = new List<string>();
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT DISTINCT Nationality FROM Players WHERE Nationality IS NOT NULL ORDER BY Nationality";
        using var reader = cmd.ExecuteReader();
        while (reader.Read()) nations.Add(reader.GetString(0));
        return nations;
    }

    public int GetPlayerCount()
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Players";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    // Get total stats for a player (sum of all seasons)
    public (int totalGoals, int totalAssists, int totalApps) GetPlayerTotalStats(long playerId)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"SELECT COALESCE(SUM(Goals),0), COALESCE(SUM(Assists),0), COALESCE(SUM(Appearances),0)
                           FROM SeasonStats WHERE PlayerId = @pid";
        cmd.Parameters.AddWithValue("@pid", playerId);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));
        return (0, 0, 0);
    }
    // ==================== BULK SCRAPING HELPERS ====================

    /// <summary>
    /// Check if a player with this Transfermarkt URL already exists and was updated recently
    /// </summary>
    public bool IsPlayerRecentlyUpdated(string transfermarktUrl, int withinDays = 30)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT LastUpdated FROM Players WHERE TransfermarktUrl = @url";
        cmd.Parameters.AddWithValue("@url", transfermarktUrl);
        var result = cmd.ExecuteScalar();
        if (result == null || result == DBNull.Value) return false;

        var lastUpdated = result.ToString();
        if (DateTime.TryParse(lastUpdated, out var dt))
        {
            return (DateTime.Now - dt).TotalDays <= withinDays;
        }
        return false;
    }

    /// <summary>
    /// Get the player ID by Transfermarkt URL, or -1 if not found
    /// </summary>
    public long GetPlayerIdByUrl(string transfermarktUrl)
    {
        var conn = GetConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id FROM Players WHERE TransfermarktUrl = @url";
        cmd.Parameters.AddWithValue("@url", transfermarktUrl);
        var result = cmd.ExecuteScalar();
        return result != null && result != DBNull.Value ? (long)result : -1;
    }

    // ==================== PRIVATE HELPERS ====================

    private void AddPlayerParams(SqliteCommand cmd, Player p)
    {
        cmd.Parameters.AddWithValue("@FullName", p.FullName);
        cmd.Parameters.AddWithValue("@ShortName", (object?)p.ShortName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DateOfBirth", (object?)p.DateOfBirth ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Nationality", (object?)p.Nationality ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@SecondNationality", (object?)p.SecondNationality ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@PlaceOfBirth", (object?)p.PlaceOfBirth ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Height", (object?)p.Height ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Weight", (object?)p.Weight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@PreferredFoot", (object?)p.PreferredFoot ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Position", (object?)p.Position ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@DetailedPosition", (object?)p.DetailedPosition ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CurrentClub", (object?)p.CurrentClub ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CurrentClubSince", (object?)p.CurrentClubSince ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ContractExpiry", (object?)p.ContractExpiry ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ShirtNumber", (object?)p.ShirtNumber ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@MarketValue", (object?)p.MarketValue ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@AgentName", (object?)p.AgentName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@TransfermarktUrl", (object?)p.TransfermarktUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@PhotoData", (object?)p.PhotoData ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@LastUpdated", (object?)p.LastUpdated ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Notes", (object?)p.Notes ?? DBNull.Value);
    }

    private Player ReadPlayer(SqliteDataReader reader)
    {
        return new Player
        {
            Id = reader.GetInt64(0),
            FullName = reader.GetString(1),
            ShortName = reader.IsDBNull(2) ? null : reader.GetString(2),
            DateOfBirth = reader.IsDBNull(3) ? null : reader.GetString(3),
            Nationality = reader.IsDBNull(4) ? null : reader.GetString(4),
            SecondNationality = reader.IsDBNull(5) ? null : reader.GetString(5),
            PlaceOfBirth = reader.IsDBNull(6) ? null : reader.GetString(6),
            Height = reader.IsDBNull(7) ? null : (int?)reader.GetInt32(7),
            Weight = reader.IsDBNull(8) ? null : (int?)reader.GetInt32(8),
            PreferredFoot = reader.IsDBNull(9) ? null : reader.GetString(9),
            Position = reader.IsDBNull(10) ? null : reader.GetString(10),
            DetailedPosition = reader.IsDBNull(11) ? null : reader.GetString(11),
            CurrentClub = reader.IsDBNull(12) ? null : reader.GetString(12),
            CurrentClubSince = reader.IsDBNull(13) ? null : reader.GetString(13),
            ContractExpiry = reader.IsDBNull(14) ? null : reader.GetString(14),
            ShirtNumber = reader.IsDBNull(15) ? null : (int?)reader.GetInt32(15),
            MarketValue = reader.IsDBNull(16) ? null : reader.GetString(16),
            AgentName = reader.IsDBNull(17) ? null : reader.GetString(17),
            TransfermarktUrl = reader.IsDBNull(18) ? null : reader.GetString(18),
            PhotoData = reader.IsDBNull(19) ? null : (byte[])reader.GetValue(19),
            LastUpdated = reader.IsDBNull(20) ? null : reader.GetString(20),
            Notes = reader.IsDBNull(21) ? null : reader.GetString(21)
        };
    }

    public void Dispose()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}
