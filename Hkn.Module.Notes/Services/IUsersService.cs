using Hkn.Module.Notes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
    public interface IUsersService
    {
        Task<User> GetUserAsync(ClaimsPrincipal principal, string email, CancellationToken cancellationToken = default);
    }
}
