using Hkn.Application.Temporaries.Projets.Models;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Interfaces;

public interface IUsersService
{
    Task<User> GetUserAsync(
        string email, 
        CancellationToken cancellationToken = default);
}
