using Hkn.Application.Common.Models;
using Hkn.Domain.Common;
using Hkn.Domain.Temporaries.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Abstractions;

public abstract class Relation<TModel, TRelatedModel> : ISupprimable
    where TModel : class
    where TRelatedModel : class
{
    public required Guid ParentId { get; set; }

    public required TModel Parent { get; set; }

    public required Guid RelationId { get; set; }

    public required Guid AuteurId { get; set; }

    public UserEntity? Auteur { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
