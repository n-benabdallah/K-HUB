using Hkn.Domain.Common;
using Hkn.Domain.Enums;
using Hkn.Domain.Enums.Taches;
using Hkn.Domain.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Domain.Taches;

public class TacheEntity : ISoftDeletableEntity
{
    public Guid Id { get; set; }

    public StatusEnum Statut { get; set; } = StatusEnum.Draft;

    public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

    public required AccessLevelEnum AccessLevel { get; set; }

    public required TacheTypeEnum Type { get; set; }

    public required string Titre { get; set; }

    public required string Description { get; set; }

    public required Guid Related { get; set; }

    public Guid? AffectationUtilisateurId { get; set; }

    public UserEntity? AffectationUtilisateur { get; set; }

    public required Guid CreatedById { get; set; }

    public UserEntity? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; } = false;

    public DateTimeOffset? DeletedAt { get; set; }
}
