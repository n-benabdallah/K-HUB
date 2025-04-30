using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Modules.Transactions.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Hkn.Infrastructure.SqlServer.Configurations.Common;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Transactions;

public class MandatEntityConfiguration : IEntityTypeConfiguration<MandatEntity>
{
    public void Configure(EntityTypeBuilder<MandatEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Mandats), HokenDbContext._schemaModuleTransactions);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.RumId)
            .IsRequired();

        _ = builder.Property(x => x.ICS)
            .IsRequired();

        _ = builder.Property(x => x.DossierId)
            .IsRequired();

        _ = builder.Property(x => x.HokenRibId)
            .IsRequired();

        _ = builder.Property(x => x.ClientRibId)
            .IsRequired();

        _ = builder.Property(x => x.DernierPrelevementDate);

        _ = builder.ConfigureAuditableEntity();

        _ = builder.ConfigureBornableEntity();
    }
}
