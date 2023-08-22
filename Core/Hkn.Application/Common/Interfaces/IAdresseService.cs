using Hkn.Application.Common.Models.Adresses;
using Hkn.Application.Infrastructures.Gouv.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Common.Interfaces
{
    public interface IAdresseService
    {
        Task<IEnumerable<Adresse>> GetAddresses(
            string query,
            int limit = 15,
            bool autocomplete = true,
            TypeEnum? type = null,
            int? postcode = null,
            int? citycode = null,
            CancellationToken cancellationToken = default
            );

        Task<IEnumerable<Adresse>> GetAddresses(
        double longitude,
        double latitude,
        int limit = 15,
        TypeEnum? type = null,
        CancellationToken cancellationToken = default
        );
    }
}
