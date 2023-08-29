using Hkn.Application.Modules.Taches.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Application.Modules.Taches.Interfaces
{
    public interface IMembresService
    {
        Task<IEnumerable<Membre>> GetMembresAsync(
            CancellationToken cancellationToken = default);
    }
}
