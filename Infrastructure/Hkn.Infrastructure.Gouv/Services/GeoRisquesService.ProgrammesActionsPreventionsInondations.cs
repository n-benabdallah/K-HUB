using Ardalis.GuardClauses;
using GeoRisques;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Services
{
    public partial class GeoRisquesService
    {
        public Task<PaginatedResponse_Papi> GetProgrammesActionsPreventioninondationsAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _gasparClient.PapiAsync(codeInsee, null, 1, 10, 50, cancellationToken);
        }

        public Task<PaginatedResponse_Papi> GetProgrammesActionsPreventioninondationsAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return _gasparClient.PapiAsync(null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", 1, 10, 50, cancellationToken);
        }
    }
}
