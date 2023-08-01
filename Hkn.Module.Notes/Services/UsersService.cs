using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Application.Temporaries.Users.Interfaces;
using Hkn.Domain;
using Hkn.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Hkn.Module.Notes.Services;

public class UsersService : IUsersService
{
    private readonly IMapper _mapper;
    private readonly HokenDbContext _context;

    public UsersService(IMapper mapper, HokenDbContext context)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<User> GetUserAsync(ClaimsPrincipal principal, string email, CancellationToken cancellationToken = default)
    {
        UserEntity? entity = await _context.Users
            .Where(x => x.Email == email.ToLowerInvariant())
            .SingleOrDefaultAsync(cancellationToken);

        return _mapper.Map<User>(entity);
    }
}
