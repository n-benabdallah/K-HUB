using AutoMapper;
using Hkn.Domain;
using Hkn.Domain.Users;
using Hkn.Module.Notes.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Notes.Services
{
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
}
