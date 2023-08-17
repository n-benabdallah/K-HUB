using Hkn.Application.Common;
using Hkn.Domain.Notes;
using Hkn.Domain.Projet;
using Hkn.Domain.Taches;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Hkn.Persistence.SqlServer.Context;

public class HokenDbContext : DbContext, IHokenDbContext
{
    public DbSet<NoteEntity> Notes => Set<NoteEntity>();

    public DbSet<ProcedureEntity> Procedures => Set<ProcedureEntity>();

    public DbSet<ProjetEntity> Projets => Set<ProjetEntity>();

    public DbSet<TacheEntity> Taches => Set<TacheEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();

    public DatabaseFacade DatabaseFacade => Database;

    public HokenDbContext(DbContextOptions<HokenDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Entity<NoteEntity>().Property(x => x.Statut).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<NoteEntity>().Property(x => x.Severity).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<NoteEntity>().Property(x => x.AccessLevel).HasConversion<string>().HasMaxLength(50);

        _ = modelBuilder.Entity<TacheEntity>()
            .HasOne(x => x.AffectationUtilisateur)
            .WithMany(x => x.Taches)
            .HasForeignKey(x => x.AffectationUtilisateurId);

        _ = modelBuilder.Entity<TacheEntity>().Property(x => x.Statut).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<TacheEntity>().Property(x => x.Severity).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<TacheEntity>().Property(x => x.AccessLevel).HasConversion<string>().HasMaxLength(50);

        _ = modelBuilder.Entity<ProcedureEntity>().Property(x => x.Statut).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<ProcedureEntity>().Property(x => x.Severity).HasConversion<string>().HasMaxLength(50);
        _ = modelBuilder.Entity<ProcedureEntity>().Property(x => x.AccessLevel).HasConversion<string>().HasMaxLength(50);

        _ = modelBuilder.Entity<NoteEntity>().HasQueryFilter(x => !x.IsDeleted);
        _ = modelBuilder.Entity<ProcedureEntity>().HasQueryFilter(x => !x.IsDeleted);
        _ = modelBuilder.Entity<TacheEntity>().HasQueryFilter(x => !x.IsDeleted);

        base.OnModelCreating(modelBuilder);
    }

    Task<int> IHokenDbContext.SaveChangesAsync(CancellationToken ct) => base.SaveChangesAsync(ct);
}
