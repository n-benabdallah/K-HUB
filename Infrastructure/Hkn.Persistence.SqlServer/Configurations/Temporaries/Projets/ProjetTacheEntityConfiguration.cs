using Hkn.Domain.Modules.Taches.Entities;
using Hkn.Domain.Temporaries.Projets;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Temporaries.Projets
{
    internal class ProjetTacheEntityConfiguration : IEntityTypeConfiguration<ProjetTacheEntity>
    {
        public void Configure(EntityTypeBuilder<ProjetTacheEntity> builder)
        {
            builder.ConfigureRelation<ProjetTacheEntity, ProjetEntity, TacheEntity>();
            builder.ConfigureSupprimable();
        }
    }
}
