using Hkn.Domain.Common;
using Hkn.Domain.Modules.Notes.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain.Modules.Documents.Entities;

public class DocumentEntity : IAuditableEntity, ISupprimableEntity
{
    public Guid Id { get; set; }

    public required string BlobStoragePath { get; set; }

    public required string Name { get; set; }

    public required string MimeType { get; set; }

    public required string Sha512 { get; set; }

    public required Guid Related { get; set; }

    /**
     * IAuditableEntity
     */
    public DateTimeOffset CreationDate { get; set; } = DateTimeOffset.Now;
    public DateTimeOffset? DerniereModificationDate { get; set; }

    /**
     * ISupprimableEntity
     */
    public bool EstSupprime { get; set; } = false;
    public DateTimeOffset? SuppressionDate { get; set; }
}
