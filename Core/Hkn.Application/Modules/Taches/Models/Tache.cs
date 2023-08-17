using Hkn.Application.Common.Enums;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Temporaries.Projets.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Models;

public class Tache
{
    public Guid Id { get; set; }

    public StatusEnum Statut { get; set; } = StatusEnum.Draft;

    public SeverityEnum Severity { get; set; } = SeverityEnum.Information;

    [Required]
    public required AccessLevelEnum AccessLevel { get; set; }

    public required TacheTypeEnum Type { get; set; }

    public required string Titre { get; set; }

    public string? Description { get; set; }

    public required Guid Related { get; set; }

    public Guid? AffectationUtilisateurId { get; set; }

    public User? AffectationUtilisateur { get; set; }

    public required Guid CreatedById { get; set; }

    public User? CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsDeleted { get; set; } = false;

    public DateTimeOffset? DeletedAt { get; set; }
}
