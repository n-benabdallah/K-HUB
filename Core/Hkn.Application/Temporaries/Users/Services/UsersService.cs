using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using Hkn.Domain.Temporaries.Users;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Hkn.Application.Temporaries.Users.Services;

public class UsersService : IUsersService
{
    private readonly IMapper _mapper;
    private readonly IHokenDbContext _context;

    public UsersService(IMapper mapper, IHokenDbContext context)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<User>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        List<UserEntity> entities = await _context.Users
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<User>>(entities);
    }

    public async Task<IEnumerable<User>> GetUsersAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        List<UserEntity> entities = await _context.Users
            .Where(x => ids.Contains(x.Id))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<User>>(entities);
    }

    public async Task<User> GetUserAsync(string email, CancellationToken cancellationToken = default)
    {
        UserEntity? entity = await _context.Users
            .AsNoTracking()
            .Where(x => x.Email == email.ToLowerInvariant())
            .SingleOrDefaultAsync(cancellationToken);

        return _mapper.Map<User>(entity);
    }
}
