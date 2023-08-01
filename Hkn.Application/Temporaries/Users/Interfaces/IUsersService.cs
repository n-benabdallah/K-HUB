using Hkn.Application.Temporaries.Projets.Models;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Interfaces;

public interface IUsersService
{
    Task<User> GetUserAsync(
        ClaimsPrincipal principal, 
        string email, 
        CancellationToken cancellationToken = default);
}
