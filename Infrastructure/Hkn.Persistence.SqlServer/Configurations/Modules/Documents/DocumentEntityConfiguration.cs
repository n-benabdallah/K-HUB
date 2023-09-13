using Hkn.Application.Common;
using Hkn.Domain.Modules.Documents.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Modules.Documents;

public class DocumentEntityConfiguration : IEntityTypeConfiguration<DocumentEntity>
{
    public void Configure(EntityTypeBuilder<DocumentEntity> builder)
    {
        _ = builder.ToTable(nameof(IHokenDbContext.Documents), HokenDbContext._schemaModuleDocuments);

        _ = builder.HasKey(x => x.Id);

        _ = builder.Property(x => x.Related)
            .IsRequired()
            .HasMaxLength(4096);

        _ = builder.Property(x => x.Related)
            // Vérifier si il a pas la valeur par défault d'un GUID (empty)
            .IsRequired();

        _ = builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(512);

        _ = builder.Property(x => x.MimeType)
            .IsRequired()
            .HasMaxLength(256);

        _ = builder.Property(x => x.Sha512)
            .IsRequired()
            .HasMaxLength(128);

        _ = builder.ConfigureAuditable();

        _ = builder.ConfigureSupprimable();
    }
}
