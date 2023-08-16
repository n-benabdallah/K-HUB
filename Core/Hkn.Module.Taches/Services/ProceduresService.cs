using AutoMapper;
using Hkn.Application.Common;
using Hkn.Application.Modules.Procedures.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Core.Exceptions;
using Hkn.Domain.Enums.Taches;
using Hkn.Domain.Taches;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hkn.Module.Procedures.Services
{
    public class ProceduresService : IProceduresService
    {
        private readonly ILogger<ProceduresService> _logger;

        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public ProceduresService(
            ILogger<ProceduresService> logger,
            IHokenDbContext context,
            IMapper mapper)
        {
            _logger = logger;
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Procedure>> GetProceduresAsync(
            CancellationToken cancellationToken = default)
        {
            List<ProcedureEntity> Procedures = await _context.Procedures
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<Procedure>>(Procedures);
        }

        public async Task<Procedure> GetProcedureAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            ProcedureEntity? Procedure = await _context.Procedures
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (Procedure is null)
                throw new NotFoundResourceException(id);

            return _mapper.Map<Procedure>(Procedure);
        }

        public async Task<IEnumerable<Procedure>> GetProceduresByUtilisateurAffecteAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            List<ProcedureEntity> Procedures = await _context.Procedures
                .Where(x => x.CreatedById == userId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<Procedure>>(Procedures);
        }

        public async Task<IEnumerable<Procedure>> GetProceduresByDateAsync(
            DateOnly date,
            CancellationToken cancellationToken = default)
        {
            DateTimeOffset startDateTime = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue));
            DateTimeOffset endDateTime = new DateTimeOffset(date.ToDateTime(TimeOnly.MaxValue));

            List<ProcedureEntity> Procedures = await _context.Procedures
                .Where(
                    x => x.CreatedAt.Ticks > startDateTime.Ticks
                        && x.CreatedAt.Ticks < endDateTime.Ticks)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<Procedure>>(Procedures);
        }

        public async Task<IEnumerable<Procedure>> GetProceduresByRelatedTacheTypeAsync(
            Hkn.Application.Modules.Taches.Enums.TacheTypeEnum tacheType,
            CancellationToken cancellationToken = default)
        {
            TacheTypeEnum domainTacheType = _mapper.Map<TacheTypeEnum>(tacheType);
            List<ProcedureEntity> Procedures = await _context.Procedures
                .Where(x => x.RelatedTacheType == domainTacheType)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<Procedure>>(Procedures);
        }

        public async Task<Procedure> CreateProcedureAsync(
            Procedure Procedure,
            CancellationToken cancellationToken = default)
        {
            ProcedureEntity entity = _mapper.Map<ProcedureEntity>(Procedure);
            _ = await _context.Procedures.AddAsync(entity, cancellationToken);

            return _mapper.Map<Procedure>(entity);
        }

        public async Task<Procedure> UpdateProcedureAsync(Procedure Procedure, CancellationToken cancellationToken = default)
        {
            ProcedureEntity? entity = await _context.Procedures
                .Where(x => x.Id == Procedure.Id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity == null)
                throw new NotFoundResourceException(Procedure.Id);

            _ = _mapper.Map(Procedure, entity);
            _ = await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<Procedure>(source: entity);
        }

        public async Task<Procedure> DeleteProcedureAsync(Guid id, CancellationToken cancellationToken = default)
        {
            ProcedureEntity? entity = await _context.Procedures
                .AsNoTracking()
                .Where(x => x.Id == id)
                .SingleOrDefaultAsync(cancellationToken);

            if (entity is null)
                throw new NotFoundResourceException(id);

            Procedure Procedure = _mapper.Map<Procedure>(entity);

            _ = _context.Procedures.Remove(entity);

            return _mapper.Map<Procedure>(entity);
        }
    }
}
