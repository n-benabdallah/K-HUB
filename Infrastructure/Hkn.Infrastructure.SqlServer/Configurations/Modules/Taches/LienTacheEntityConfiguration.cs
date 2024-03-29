using Hkn.Domain.Application.LienTaches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Modules.Taches;
public class LienTacheEntityConfiguration : IEntityTypeConfiguration<LienTacheEntity>
{
    public void Configure(EntityTypeBuilder<LienTacheEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ModuleId)
            .IsRequired();

        _ = builder.Property(x => x.Module)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CreateurId)
            .IsRequired();

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();
    }
}
