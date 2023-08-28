using Hkn.Application.Common.Models.Sirene;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Interfaces
{
    public interface ISireneService
    {
        Task<InformationsLegales> GetSirenInformationsAsync(
            int siren,
            CancellationToken cancellationToken = default
            );
    }
}
