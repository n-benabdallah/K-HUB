using Hkn.Application.Common.Enums;
using Hkn.Application.Temporaries.Projets.Models;
using Reinforced.Typings.Attributes;

namespace Hkn.Presentation.DTOs;

public class TacheDTO
{
    public Guid Id { get; set; }

    public StatusEnum Statut { get; set; } = StatusEnum.Draft;

    public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

    public required AccessLevelEnum AccessLevel { get; set; }

    public required Application.Modules.Taches.Enums.TacheTypeEnum Type { get; set; }

    public required Guid Related { get; set; }

    public required string Titre { get; set; }

    public required string Description { get; set; }


    [TsProperty(ForceNullable = true)]
    public Guid? AffectationUtilisateurId { get; set; }

    public User? AffectationUtilisateur { get; set; }

    public required Guid CreatedById { get; set; }

    public UserDTO? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; } = false;

    public DateTimeOffset? DeletedAt { get; set; }
}
