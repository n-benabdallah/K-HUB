using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs.Modules.Taches;

public class EquipeDTO
{
    public Guid Id { get; set; }

    public required string Nom { get; set; }

    public IEnumerable<MembreDTO>? Membres { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }
}
