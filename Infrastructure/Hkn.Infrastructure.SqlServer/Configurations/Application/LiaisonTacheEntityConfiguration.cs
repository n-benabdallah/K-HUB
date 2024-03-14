using Hkn.Domain.Application.LiaisonsTaches.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Infrastructure.SqlServer.Configurations.Application;
public class LiaisonTacheEntityConfiguration : IEntityTypeConfiguration<LiaisonTacheEntity>
{
    public void Configure(EntityTypeBuilder<LiaisonTacheEntity> builder)
    {
        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.ExterneSystemeId)
            .IsRequired();

        _ = builder.Property(x => x.ExterneSysteme)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.UtilisateurId)
            .IsRequired();

        _ = builder.Property(x => x.CoucheMetier)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(50);

        _ = builder.Property(x => x.CoucheMetierId)
            .IsRequired();
    }
}
