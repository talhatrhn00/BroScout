using BroScout.Data.Models;

namespace BroScout.Data;

public static class DatabaseInitializer
{
    public static void Initialize(DatabaseManager db)
    {
        CreateTables(db);
        SeedData(db);
    }

    private static void CreateTables(DatabaseManager db)
    {
        var sql = @"
        CREATE TABLE IF NOT EXISTS Players (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FullName TEXT NOT NULL,
            ShortName TEXT,
            DateOfBirth TEXT,
            Nationality TEXT,
            SecondNationality TEXT,
            PlaceOfBirth TEXT,
            Height INTEGER,
            Weight INTEGER,
            PreferredFoot TEXT,
            Position TEXT,
            DetailedPosition TEXT,
            CurrentClub TEXT,
            CurrentClubSince TEXT,
            ContractExpiry TEXT,
            ShirtNumber INTEGER,
            MarketValue TEXT,
            AgentName TEXT,
            TransfermarktUrl TEXT,
            PhotoData BLOB,
            LastUpdated TEXT,
            Notes TEXT
        );

        CREATE TABLE IF NOT EXISTS SeasonStats (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PlayerId INTEGER NOT NULL,
            Season TEXT NOT NULL,
            Competition TEXT,
            Club TEXT,
            Appearances INTEGER DEFAULT 0,
            Goals INTEGER DEFAULT 0,
            Assists INTEGER DEFAULT 0,
            YellowCards INTEGER DEFAULT 0,
            SecondYellowCards INTEGER DEFAULT 0,
            RedCards INTEGER DEFAULT 0,
            MinutesPlayed INTEGER DEFAULT 0,
            SubstitutionsOn INTEGER DEFAULT 0,
            SubstitutionsOff INTEGER DEFAULT 0,
            PenaltiesScored INTEGER DEFAULT 0,
            CleanSheets INTEGER DEFAULT 0,
            GoalsConceded INTEGER DEFAULT 0,
            OwnGoals INTEGER DEFAULT 0,
            IsCurrent INTEGER DEFAULT 0,
            FOREIGN KEY (PlayerId) REFERENCES Players(Id)
        );

        CREATE TABLE IF NOT EXISTS Transfers (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PlayerId INTEGER NOT NULL,
            TransferDate TEXT,
            FromClub TEXT,
            ToClub TEXT,
            TransferFee TEXT,
            TransferType TEXT,
            FOREIGN KEY (PlayerId) REFERENCES Players(Id)
        );

        CREATE TABLE IF NOT EXISTS Injuries (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PlayerId INTEGER NOT NULL,
            InjuryType TEXT,
            StartDate TEXT,
            EndDate TEXT,
            DaysMissed INTEGER DEFAULT 0,
            GamesMissed INTEGER DEFAULT 0,
            FOREIGN KEY (PlayerId) REFERENCES Players(Id)
        );

        CREATE TABLE IF NOT EXISTS MarketValueHistory (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PlayerId INTEGER NOT NULL,
            Date TEXT,
            Value TEXT,
            Club TEXT,
            FOREIGN KEY (PlayerId) REFERENCES Players(Id)
        );

        CREATE TABLE IF NOT EXISTS Suspensions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PlayerId INTEGER NOT NULL,
            Reason TEXT,
            Competition TEXT,
            StartDate TEXT,
            EndDate TEXT,
            MatchesSuspended INTEGER DEFAULT 0,
            FOREIGN KEY (PlayerId) REFERENCES Players(Id)
        );

        CREATE INDEX IF NOT EXISTS idx_players_name ON Players(FullName);
        CREATE INDEX IF NOT EXISTS idx_players_club ON Players(CurrentClub);
        CREATE INDEX IF NOT EXISTS idx_players_nationality ON Players(Nationality);
        CREATE INDEX IF NOT EXISTS idx_seasonstats_player ON SeasonStats(PlayerId);
        CREATE INDEX IF NOT EXISTS idx_transfers_player ON Transfers(PlayerId);
        CREATE INDEX IF NOT EXISTS idx_injuries_player ON Injuries(PlayerId);
        ";

        db.ExecuteSql(sql);
    }

    private static void SeedData(DatabaseManager db)
    {
        // Only seed if database is empty
        if (db.GetPlayerCount() > 0) return;

        // ===== MESSI =====
        var messi = new Player
        {
            FullName = "Lionel Andrés Messi Cuccittini",
            ShortName = "L. Messi",
            DateOfBirth = "1987-06-24",
            Nationality = "Arjantin",
            SecondNationality = "İspanya",
            PlaceOfBirth = "Rosario, Arjantin",
            Height = 170,
            Weight = 72,
            PreferredFoot = "Sol",
            Position = "Forvet",
            DetailedPosition = "Sağ Kanat",
            CurrentClub = "Inter Miami CF",
            CurrentClubSince = "2023-07-15",
            ContractExpiry = "2025-12-31",
            ShirtNumber = 10,
            MarketValue = "€25.00m",
            AgentName = "Jorge Messi",
            TransfermarktUrl = "https://www.transfermarkt.com/lionel-messi/profil/spieler/28003",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var messiId = db.InsertPlayer(messi);

        db.InsertSeasonStat(new SeasonStat { PlayerId = messiId, Season = "2024/2025", Competition = "MLS", Club = "Inter Miami CF", Appearances = 18, Goals = 14, Assists = 9, YellowCards = 2, MinutesPlayed = 1520, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = messiId, Season = "2023/2024", Competition = "MLS", Club = "Inter Miami CF", Appearances = 19, Goals = 20, Assists = 16, YellowCards = 1, MinutesPlayed = 1640 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = messiId, Season = "2022/2023", Competition = "Ligue 1", Club = "Paris Saint-Germain", Appearances = 32, Goals = 16, Assists = 16, YellowCards = 4, MinutesPlayed = 2570 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = messiId, Season = "2021/2022", Competition = "Ligue 1", Club = "Paris Saint-Germain", Appearances = 26, Goals = 6, Assists = 14, YellowCards = 4, MinutesPlayed = 2100 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = messiId, Season = "2020/2021", Competition = "La Liga", Club = "FC Barcelona", Appearances = 35, Goals = 30, Assists = 9, YellowCards = 5, MinutesPlayed = 3010 });

        db.InsertTransfer(new Transfer { PlayerId = messiId, TransferDate = "2023-07-15", FromClub = "Paris Saint-Germain", ToClub = "Inter Miami CF", TransferFee = "Serbest Transfer", TransferType = "Serbest" });
        db.InsertTransfer(new Transfer { PlayerId = messiId, TransferDate = "2021-08-10", FromClub = "FC Barcelona", ToClub = "Paris Saint-Germain", TransferFee = "Serbest Transfer", TransferType = "Serbest" });

        db.InsertMarketValue(new MarketValue { PlayerId = messiId, Date = "2025-01-01", Value = "€25.00m", Club = "Inter Miami CF" });
        db.InsertMarketValue(new MarketValue { PlayerId = messiId, Date = "2023-06-01", Value = "€40.00m", Club = "Paris Saint-Germain" });
        db.InsertMarketValue(new MarketValue { PlayerId = messiId, Date = "2021-06-01", Value = "€80.00m", Club = "FC Barcelona" });

        // ===== RONALDO =====
        var ronaldo = new Player
        {
            FullName = "Cristiano Ronaldo dos Santos Aveiro",
            ShortName = "Cristiano Ronaldo",
            DateOfBirth = "1985-02-05",
            Nationality = "Portekiz",
            PlaceOfBirth = "Funchal, Portekiz",
            Height = 187,
            Weight = 83,
            PreferredFoot = "Sağ",
            Position = "Forvet",
            DetailedPosition = "Santrafor",
            CurrentClub = "Al-Nassr FC",
            CurrentClubSince = "2023-01-01",
            ContractExpiry = "2025-06-30",
            ShirtNumber = 7,
            MarketValue = "€15.00m",
            AgentName = "Jorge Mendes",
            TransfermarktUrl = "https://www.transfermarkt.com/cristiano-ronaldo/profil/spieler/8198",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var ronaldoId = db.InsertPlayer(ronaldo);

        db.InsertSeasonStat(new SeasonStat { PlayerId = ronaldoId, Season = "2024/2025", Competition = "Saudi Pro League", Club = "Al-Nassr FC", Appearances = 25, Goals = 18, Assists = 4, YellowCards = 3, RedCards = 0, MinutesPlayed = 2200, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = ronaldoId, Season = "2023/2024", Competition = "Saudi Pro League", Club = "Al-Nassr FC", Appearances = 31, Goals = 35, Assists = 11, YellowCards = 6, RedCards = 1, MinutesPlayed = 2750 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = ronaldoId, Season = "2022/2023", Competition = "Premier League", Club = "Manchester United", Appearances = 16, Goals = 3, Assists = 2, YellowCards = 2, MinutesPlayed = 900 });

        db.InsertTransfer(new Transfer { PlayerId = ronaldoId, TransferDate = "2023-01-01", FromClub = "Manchester United", ToClub = "Al-Nassr FC", TransferFee = "Serbest Transfer", TransferType = "Serbest" });
        db.InsertTransfer(new Transfer { PlayerId = ronaldoId, TransferDate = "2021-08-27", FromClub = "Juventus FC", ToClub = "Manchester United", TransferFee = "€15.00m", TransferType = "Transfer" });
        db.InsertTransfer(new Transfer { PlayerId = ronaldoId, TransferDate = "2018-07-10", FromClub = "Real Madrid", ToClub = "Juventus FC", TransferFee = "€117.00m", TransferType = "Transfer" });

        // ===== HAALAND =====
        var haaland = new Player
        {
            FullName = "Erling Braut Haaland",
            ShortName = "E. Haaland",
            DateOfBirth = "2000-07-21",
            Nationality = "Norveç",
            PlaceOfBirth = "Leeds, İngiltere",
            Height = 194,
            Weight = 88,
            PreferredFoot = "Sol",
            Position = "Forvet",
            DetailedPosition = "Santrafor",
            CurrentClub = "Manchester City",
            CurrentClubSince = "2022-07-01",
            ContractExpiry = "2027-06-30",
            ShirtNumber = 9,
            MarketValue = "€180.00m",
            AgentName = "Rafaela Pimenta",
            TransfermarktUrl = "https://www.transfermarkt.com/erling-haaland/profil/spieler/418560",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var haalandId = db.InsertPlayer(haaland);

        db.InsertSeasonStat(new SeasonStat { PlayerId = haalandId, Season = "2024/2025", Competition = "Premier League", Club = "Manchester City", Appearances = 28, Goals = 22, Assists = 5, YellowCards = 3, MinutesPlayed = 2450, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = haalandId, Season = "2023/2024", Competition = "Premier League", Club = "Manchester City", Appearances = 31, Goals = 27, Assists = 5, YellowCards = 4, MinutesPlayed = 2650 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = haalandId, Season = "2022/2023", Competition = "Premier League", Club = "Manchester City", Appearances = 35, Goals = 36, Assists = 8, YellowCards = 5, MinutesPlayed = 2960 });

        db.InsertTransfer(new Transfer { PlayerId = haalandId, TransferDate = "2022-07-01", FromClub = "Borussia Dortmund", ToClub = "Manchester City", TransferFee = "€60.00m", TransferType = "Transfer" });
        db.InsertTransfer(new Transfer { PlayerId = haalandId, TransferDate = "2020-01-01", FromClub = "RB Salzburg", ToClub = "Borussia Dortmund", TransferFee = "€20.00m", TransferType = "Transfer" });

        db.InsertInjury(new Injury { PlayerId = haalandId, InjuryType = "Ayak Yaralanması", StartDate = "2024-01-15", EndDate = "2024-02-10", DaysMissed = 26, GamesMissed = 4 });

        // ===== MBAPPÉ =====
        var mbappe = new Player
        {
            FullName = "Kylian Mbappé Lottin",
            ShortName = "K. Mbappé",
            DateOfBirth = "1998-12-20",
            Nationality = "Fransa",
            SecondNationality = "Kamerun",
            PlaceOfBirth = "Paris, Fransa",
            Height = 178,
            Weight = 73,
            PreferredFoot = "Sağ",
            Position = "Forvet",
            DetailedPosition = "Sol Kanat",
            CurrentClub = "Real Madrid",
            CurrentClubSince = "2024-07-01",
            ContractExpiry = "2029-06-30",
            ShirtNumber = 9,
            MarketValue = "€180.00m",
            TransfermarktUrl = "https://www.transfermarkt.com/kylian-mbappe/profil/spieler/342229",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var mbappeId = db.InsertPlayer(mbappe);

        db.InsertSeasonStat(new SeasonStat { PlayerId = mbappeId, Season = "2024/2025", Competition = "La Liga", Club = "Real Madrid", Appearances = 30, Goals = 18, Assists = 8, YellowCards = 4, MinutesPlayed = 2600, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = mbappeId, Season = "2023/2024", Competition = "Ligue 1", Club = "Paris Saint-Germain", Appearances = 29, Goals = 27, Assists = 7, YellowCards = 3, MinutesPlayed = 2450 });

        db.InsertTransfer(new Transfer { PlayerId = mbappeId, TransferDate = "2024-07-01", FromClub = "Paris Saint-Germain", ToClub = "Real Madrid", TransferFee = "Serbest Transfer", TransferType = "Serbest" });

        // ===== VINICIUS JR =====
        var vini = new Player
        {
            FullName = "Vinícius José Paixão de Oliveira Júnior",
            ShortName = "Vinícius Jr.",
            DateOfBirth = "2000-07-12",
            Nationality = "Brezilya",
            PlaceOfBirth = "São Gonçalo, Brezilya",
            Height = 176,
            Weight = 73,
            PreferredFoot = "Sağ",
            Position = "Forvet",
            DetailedPosition = "Sol Kanat",
            CurrentClub = "Real Madrid",
            CurrentClubSince = "2018-07-01",
            ContractExpiry = "2027-06-30",
            ShirtNumber = 7,
            MarketValue = "€150.00m",
            TransfermarktUrl = "https://www.transfermarkt.com/vinicius-junior/profil/spieler/371998",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var viniId = db.InsertPlayer(vini);

        db.InsertSeasonStat(new SeasonStat { PlayerId = viniId, Season = "2024/2025", Competition = "La Liga", Club = "Real Madrid", Appearances = 22, Goals = 12, Assists = 7, YellowCards = 6, RedCards = 1, MinutesPlayed = 1850, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = viniId, Season = "2023/2024", Competition = "La Liga", Club = "Real Madrid", Appearances = 24, Goals = 15, Assists = 5, YellowCards = 7, RedCards = 0, MinutesPlayed = 1950 });

        db.InsertTransfer(new Transfer { PlayerId = viniId, TransferDate = "2018-07-01", FromClub = "CR Flamengo", ToClub = "Real Madrid", TransferFee = "€45.00m", TransferType = "Transfer" });

        db.InsertSuspension(new Suspension { PlayerId = viniId, Reason = "Kırmızı Kart - Hakem'e İtiraz", Competition = "La Liga", StartDate = "2025-01-15", EndDate = "2025-01-29", MatchesSuspended = 2 });

        // ===== ARDA GÜLER =====
        var arda = new Player
        {
            FullName = "Arda Güler",
            ShortName = "A. Güler",
            DateOfBirth = "2005-02-25",
            Nationality = "Türkiye",
            PlaceOfBirth = "Ankara, Türkiye",
            Height = 176,
            Weight = 70,
            PreferredFoot = "Sol",
            Position = "Orta Saha",
            DetailedPosition = "Ofansif Orta Saha",
            CurrentClub = "Real Madrid",
            CurrentClubSince = "2023-07-04",
            ContractExpiry = "2029-06-30",
            ShirtNumber = 15,
            MarketValue = "€50.00m",
            TransfermarktUrl = "https://www.transfermarkt.com/arda-guler/profil/spieler/986553",
            LastUpdated = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
        var ardaId = db.InsertPlayer(arda);

        db.InsertSeasonStat(new SeasonStat { PlayerId = ardaId, Season = "2024/2025", Competition = "La Liga", Club = "Real Madrid", Appearances = 18, Goals = 5, Assists = 3, YellowCards = 1, MinutesPlayed = 980, IsCurrent = true });
        db.InsertSeasonStat(new SeasonStat { PlayerId = ardaId, Season = "2023/2024", Competition = "La Liga", Club = "Real Madrid", Appearances = 12, Goals = 6, Assists = 1, YellowCards = 0, MinutesPlayed = 560 });
        db.InsertSeasonStat(new SeasonStat { PlayerId = ardaId, Season = "2022/2023", Competition = "Süper Lig", Club = "Fenerbahçe SK", Appearances = 26, Goals = 3, Assists = 5, YellowCards = 3, MinutesPlayed = 1600 });

        db.InsertTransfer(new Transfer { PlayerId = ardaId, TransferDate = "2023-07-04", FromClub = "Fenerbahçe SK", ToClub = "Real Madrid", TransferFee = "€20.00m", TransferType = "Transfer" });

        db.InsertMarketValue(new MarketValue { PlayerId = ardaId, Date = "2025-01-01", Value = "€50.00m", Club = "Real Madrid" });
        db.InsertMarketValue(new MarketValue { PlayerId = ardaId, Date = "2023-06-01", Value = "€10.00m", Club = "Fenerbahçe SK" });
    }
}
