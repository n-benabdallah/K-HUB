using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using Hkn.Domain.Application.LiaisonsNotes.Entities;
using Hkn.Domain.Application.LiaisonsTaches.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Hkn.Application.Modules.Taches.Features;
public class SupprimerTacheCommand : IRequest<Tache>
{
    public required Guid Id { get; set; }

    private class Handler : IRequestHandler<SupprimerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;

        public Handler(ITachesService tachesService, IHokenDbContext context)
        {
            _tachesServices = tachesService;
            _context = context;
        }

        public async Task<Tache> Handle(SupprimerTacheCommand request, CancellationToken cancellationToken)
        {
            LiaisonTacheEntity? liaisonTache = await _context.LiaisonsTaches.FirstOrDefaultAsync(r => r.Id == request.Id);

            if (liaisonTache == null)
            {
                throw new ArgumentException(
                    "Cette tache n'existe pas.");
            }
            
            Tache dto = await _tachesServices.GetTacheIdAsync(liaisonTache.ExterneSystemeId, cancellationToken);

            Tache tache = await _tachesServices
                .DeleteTacheAsync(
                    dto,
                    cancellationToken);

            return tache;
        }
    }
}
