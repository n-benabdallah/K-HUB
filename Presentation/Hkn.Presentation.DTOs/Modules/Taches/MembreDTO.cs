using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Presentation.DTOs.Temporaries.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs.Modules.Taches;

public class MembreDTO
{
    public Guid Id { get; set; }

    public MembreRole Role { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset CreationDate { get; set; }

    public DateTimeOffset? DerniereModificationDate { get; set; }

    public bool EstSupprime { get; set; }

    public DateTimeOffset? SuppressionDate { get; set; }

    public UserDTO? User { get; set; }
}
