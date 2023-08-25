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
        public Task<ZonageArgile> GetGonflementsArgilesAsync(
            string codeInsee,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.NullOrWhiteSpace(codeInsee);
            Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

            return _client.RgaAsync(codeInsee, cancellationToken);
        }

        public Task<ZonageArgile> GetGonflementsArgilesAsync(
            double latitude,
            double longitude,
            CancellationToken cancellationToken = default
            )
        {
            Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
            Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

            return _client.RgaAsync($"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", cancellationToken);
        }
    }
}
