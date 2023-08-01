using Hkn.Domain.Notes;
using Hkn.Domain.Projet;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Domain;

public class HokenDbContext : DbContext
{
    public DbSet<NoteEntity> Notes { get; set; }

    public DbSet<ProjetEntity> Projets { get; set; }

    public DbSet<UserEntity> Users { get; set; }

    public HokenDbContext(DbContextOptions<HokenDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NoteEntity>().Property(x => x.Statut).HasConversion<string>().HasMaxLength(50);
        modelBuilder.Entity<NoteEntity>().Property(x => x.Severity).HasConversion<string>().HasMaxLength(50);
        modelBuilder.Entity<NoteEntity>().Property(x => x.AccessLevel).HasConversion<string>().HasMaxLength(50);

        base.OnModelCreating(modelBuilder);
    }
}
