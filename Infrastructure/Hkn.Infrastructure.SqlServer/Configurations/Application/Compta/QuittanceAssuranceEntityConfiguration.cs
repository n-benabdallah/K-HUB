using Hkn.Application.Common.Interfaces;
using Hkn.Domain.Application.CoucheCompta.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application.Compta;

public class QuittanceAssuranceEntityConfiguration : IEntityTypeConfiguration<QuittanceAssuranceEntity>
{
    public void Configure(EntityTypeBuilder<QuittanceAssuranceEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.QuittancesAssurance), HokenDbContext._schemaCoucheCompta);

        _ = builder.Property(x => x.CompagnieHT)
            .IsRequired();

        _ = builder.Property(x => x.CompagnieTTC)
            .IsRequired();

        _ = builder.Property(x => x.HokenCommission)
            .IsRequired();

        _ = builder.Property(x => x.CourtierHonoraires)
            .IsRequired();
    }
}
