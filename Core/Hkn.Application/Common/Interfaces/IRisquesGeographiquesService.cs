using Hkn.Application.Common.Models.RisquesGeographiques;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Interfaces
{
    public interface IRisquesGeographiquesService
    {
        Task<List<RisqueInondation>> GetZonesInondablesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            );

        Task<List<RisqueInondation>> GetZonesInondablesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            );

        Task<List<RisqueSismique>> GetRisquesSismiquesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            );

        Task<List<RisqueSismique>> GetRisquesSismiquesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            );
    }
}
