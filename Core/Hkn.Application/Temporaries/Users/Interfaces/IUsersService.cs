using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Application.Temporaries.Users.Interfaces;

public interface IUsersService
{
    Task<IEnumerable<User>> GetUsersAsync(
        CancellationToken cancellationToken = default);

    Task<IEnumerable<User>> GetUsersAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default);

    Task<User> GetUserAsync(
        string email,
        CancellationToken cancellationToken = default);
}
