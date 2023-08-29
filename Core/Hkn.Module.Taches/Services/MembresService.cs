using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Modules.Taches.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Taches.Services
{
    public class MembresService : IMembresService
    {
        private readonly IMapper _mapper;
        private readonly IHokenDbContext _context;

        public MembresService(IMapper mapper, IHokenDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<Membre>> GetMembresAsync(
            CancellationToken cancellationToken = default)
        {
            List<MembreEntity> membres = await _context.Membres
                .ToListAsync();

            return _mapper.Map<List<Membre>>(membres);
        }
    }
}
