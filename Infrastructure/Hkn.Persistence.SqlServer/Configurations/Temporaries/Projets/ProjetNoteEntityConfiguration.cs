using Hkn.Domain.Modules.Notes.Entities;
using Hkn.Domain.Temporaries.Projets;
using Hkn.Persistence.SqlServer.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hkn.Persistence.SqlServer.Configurations.Temporaries.Projets
{
    internal class ProjetNoteEntityConfiguration : IEntityTypeConfiguration<ProjetNoteEntity>
    {
        public void Configure(EntityTypeBuilder<ProjetNoteEntity> builder)
        {
            builder.ConfigureRelation<ProjetNoteEntity, ProjetEntity, NoteEntity>();
            builder.ConfigureSupprimable();
        }
    }
}
