using Hkn.Application.Common;
using Hkn.Domain.Projet;
using Hkn.Persistence.SqlServer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Persistence.SqlServer.Configurations.Application
{
    public class ProjetEntityConfiguration : IEntityTypeConfiguration<ProjetEntity>
    {
        public void Configure(EntityTypeBuilder<ProjetEntity> builder)
        {
            _ = builder.ToTable(nameof(IHokenDbContext.Projets), HokenDbContext._schemaApplication);

            _ = builder.HasKey(x => x.Id);

            _ = builder.Property(x => x.Nom)
                .IsRequired()
                // Définir un minimum aussi: 2
                .HasMaxLength(250);
        }
    }
}
