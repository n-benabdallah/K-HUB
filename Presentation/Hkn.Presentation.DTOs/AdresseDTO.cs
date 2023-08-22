using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Presentation.DTOs;

public class AdresseDTO
{
    public required int Numero { get; set; }

    public required string Rue { get; set; }

    public required string Ville { get; set; }

    public required int CodeVille { get; set; }

    public required int CodePostal { get; set; }
}
