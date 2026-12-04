using BoardGamesManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace BoardGamesManagement.Data;

public class BoardGamesContext : DbContext
{
    /// <summary>Файл БД спільний із застосунком BoardGamesAnalitycs (Dapper).</summary>
    public static string DefaultDbPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BoardGames", "boardgames.db");

    private readonly string _dbPath;

    public BoardGamesContext(string? dbPath = null)
    {
        _dbPath = dbPath ?? DefaultDbPath;
        Directory.CreateDirectory(Path.GetDirectoryName(_dbPath)!);
    }

    public DbSet<Game> Games => Set<Game>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<MemberSession> MembersSessions => Set<MemberSession>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlite($"Data Source={_dbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Games ----------
        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("Games", t =>
            {
                t.HasCheckConstraint("CK_Games_MinPlayers_Positive", "MinPlayers > 0");
                t.HasCheckConstraint("CK_Games_MaxPlayers_Positive", "MaxPlayers > 0");
                t.HasCheckConstraint("CK_Games_MinPlayers_LessOrEqual_MaxPlayers", "MinPlayers <= MaxPlayers");
            });

            entity.HasKey(g => g.Id);
            entity.Property(g => g.Title).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Genre).IsRequired().HasMaxLength(50);
            entity.Property(g => g.MinPlayers).IsRequired();
            entity.Property(g => g.MaxPlayers).IsRequired();

            // One-to-many: Game -> Sessions
            entity.HasMany(g => g.Sessions)
                  .WithOne(s => s.Game)
                  .HasForeignKey(s => s.GameId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ---------- Members ----------
        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("Members");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            entity.Property(m => m.JoinDate).IsRequired(); // DateTime
        });

        // ---------- Sessions ----------
        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("Sessions", t =>
                t.HasCheckConstraint("CK_Sessions_DurationMinutes_Positive", "DurationMinutes > 0"));
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Date).IsRequired(); // DateTime
            entity.Property(s => s.DurationMinutes).IsRequired();
        });

        // ---------- Many-to-many: Member <-> Session через MembersSessions (з власним Id) ----------
        modelBuilder.Entity<Member>()
            .HasMany(m => m.Sessions)
            .WithMany(s => s.Members)
            .UsingEntity<MemberSession>(
                right => right.HasOne(ms => ms.Session)
                              .WithMany(s => s.MemberSessions)
                              .HasForeignKey(ms => ms.SessionId)
                              .OnDelete(DeleteBehavior.Cascade),
                left => left.HasOne(ms => ms.Member)
                            .WithMany(m => m.MemberSessions)
                            .HasForeignKey(ms => ms.MemberId)
                            .OnDelete(DeleteBehavior.Cascade),
                join =>
                {
                    join.ToTable("MembersSessions");
                    join.HasKey(ms => ms.Id);
                    // один учасник не може бути двічі в одній сесії
                    join.HasIndex(ms => new { ms.MemberId, ms.SessionId }).IsUnique();
                });
    }
}
