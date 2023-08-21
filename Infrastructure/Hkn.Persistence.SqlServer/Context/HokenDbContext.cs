using Hkn.Application.Common;
using Hkn.Domain.Notes;
using Hkn.Domain.Projet;
using Hkn.Domain.Taches;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Reflection;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext : DbContext, IHokenDbContext
{
    public DatabaseFacade DatabaseFacade => Database;

    public HokenDbContext(DbContextOptions<HokenDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    Task<int> IHokenDbContext.SaveChangesAsync(CancellationToken ct) => base.SaveChangesAsync(ct);
}
