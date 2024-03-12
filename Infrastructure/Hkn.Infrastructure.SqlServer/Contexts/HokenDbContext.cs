using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Reflection;

namespace Hkn.Infrastructure.SqlServer;
public partial class HokenDbContext : DbContext, IHokenDbContext
{
    public DatabaseFacade DatabaseFacade => Database;

    //public DbSet<LiaisonNotesEntity> LiaisonsNotes => throw new NotImplementedException();

    public HokenDbContext(DbContextOptions<HokenDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    Task<int> IHokenDbContext.SaveChangesAsync(CancellationToken ct) {
        return base.SaveChangesAsync(ct);
    }
}

