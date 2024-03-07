using Hkn.Application.Common;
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

    public HokenDbContext(DbContextOptions<HokenDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    private static void TrimFieldValue(PropertyEntry property)
    {
        string? currentValue = property.CurrentValue?.ToString();

        if (string.IsNullOrWhiteSpace(currentValue))
            return;

        property.CurrentValue = currentValue.Trim();
    }

    Task<int> IHokenDbContext.SaveChangesAsync(CancellationToken ct) {

        foreach (EntityEntry entity in this.ChangeTracker.Entries())
        {
            foreach (PropertyEntry property in entity.Properties.ToList()
                .Where(o => !o.Metadata.IsKey()
                    && o.Metadata.PropertyInfo != null
                    && o.Metadata.PropertyInfo.PropertyType == typeof(string)))
            {
                TrimFieldValue(property);
            }
        }

        foreach (EntityEntry<IAuditableEntity> entry in ChangeTracker.Entries<IAuditableEntity>().Where(e => e.State is EntityState.Modified or EntityState.Added or EntityState.Deleted))
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreationDate = DateTimeOffset.Now;
                    entry.Entity.ModificationDate = DateTimeOffset.Now;
                    break;

                case EntityState.Modified:
                    entry.Entity.ModificationDate = DateTimeOffset.Now;
                    break;

                case EntityState.Deleted:
                    entry.Entity.ModificationDate = DateTimeOffset.Now;
                    break;
            }
        }

        foreach (EntityEntry<ISupprimableEntity> entry in ChangeTracker.Entries<ISupprimableEntity>().Where(e => e.State is EntityState.Deleted))
        {
            switch (entry.State)
            {
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.EstSupprime = true;
                    entry.Entity.SuppressionDate = DateTimeOffset.Now;
                    break;
            }
        }

        return base.SaveChangesAsync(ct);
    }
}

