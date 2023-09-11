using Hkn.Domain.Modules.Documents.Entities;
using Hkn.Domain.Modules.Notes.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Persistence.SqlServer.Context;

public partial class HokenDbContext
{
    internal const string _schemaModuleDocuments = nameof(Documents);

    public DbSet<DocumentEntity> Documents => Set<DocumentEntity>();
}