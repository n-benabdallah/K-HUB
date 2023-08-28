using Ardalis.GuardClauses;
using GeoRisques;
using Microsoft.AspNetCore.Http.Connections;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Infrastructure.Gouv.Services;

public partial class GeoRisquesService
{
    public async Task<Stream> GeRapportPDFAsync(
        string codeInsee,
        CancellationToken cancellationToken = default
        )
    {
        Guard.Against.NullOrWhiteSpace(codeInsee);
        Guard.Against.OutOfRange(codeInsee.Length, nameof(codeInsee), 5, 5);

        var result = await _client.Rapport_pdfAsync(codeInsee, null, null, cancellationToken);
        return new MemoryStream(result);
    }

    public async Task<Stream> GeRapportPDFAsync(
        double latitude,
        double longitude,
        CancellationToken cancellationToken = default
        )
    {
        Guard.Against.OutOfRange(latitude, nameof(latitude), -180, 180);
        Guard.Against.OutOfRange(longitude, nameof(latitude), -90, 90);

        var result = await _client.Rapport_pdfAsync(null, null, $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}", cancellationToken);
        return new MemoryStream(result);
    }
}
