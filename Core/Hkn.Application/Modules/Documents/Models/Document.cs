using Hkn.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Documents.Models;

public class Document : IAuditable, ISupprimable
{
    public Guid Id { get; set; }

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
