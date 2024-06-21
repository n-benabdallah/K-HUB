using AutoMapper;
using Hkn.Application.Common.Interfaces;
using Hkn.Application.Modules.Taches.Enums;
using Hkn.Application.Modules.Taches.Interfaces;
using Hkn.Application.Modules.Taches.Models;
using MediatR;

namespace Hkn.Application.Modules.Taches.Features;
public class CreerTacheCommand : IRequest<Tache>
{
    public required string Titre { get; set; }
    public string? Description { get; set; }
    public required TacheStatut Statut { get; set; } = TacheStatut.Brouillon;
    public required TacheCriticite Criticite { get; set; } = TacheCriticite.Normal;
    public required TacheType Type { get; set; }
    public required TacheCategorie Categorie { get; set; }
    public Guid? PersonneAffecteeId { get; set; } = null;

    // Lien Tache
    public required LienTacheModule Module { get; set; } = LienTacheModule.ModuleTaches;
    public required Guid CreateurID { get; set; } = new Guid();
    public required LienTacheCoucheMetier CoucheMetier { get; set; }
    public required Guid CoucheMetierId { get; set; }

    private class Handler : IRequestHandler<CreerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiensTachesService _liensTachesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;

        public Handler(ITachesService tachesService, IHokenDbContext context, IMapper mapper, ILiensTachesService liensTachesServices)
        {
            _tachesServices = tachesService;
            _context = context;
            _mapper = mapper;
            _liensTachesServices = liensTachesServices;
        }

        public async Task<Tache> Handle(CreerTacheCommand request, CancellationToken cancellationToken)
        {
            LienTache dtoLien = _mapper.Map<LienTache>(request);
            LienTache lien = await _liensTachesServices
                    .CreateLienTacheAsync(
                        dtoLien,
                        cancellationToken
                    );

            Tache dtoTache = _mapper.Map<Tache>(request);
            dtoTache.Id = lien.Id;

            if (dtoTache.Statut == TacheStatut.Publie)
            {
                dtoTache.PublicationDate = DateTime.Now;
            }
            else if (dtoTache.Statut == TacheStatut.EnCours)
            {
                dtoTache.DebutTraitementDate = DateTime.Now;
                dtoTache.PublicationDate = DateTime.Now;
            }

            if (dtoTache.PersonneAffecteeId != null)
            {
                dtoTache.AffectationDate = DateTime.Now;
            }

            Tache tache = await _tachesServices
                .CreateTacheAsync(
                    dtoTache,
                    cancellationToken
                );

            lien.ModuleId = tache.ModuleId;

            await _liensTachesServices
                    .UpdateLienTacheAsync(
                        lien,
                        cancellationToken
                    );

            _ = await _context.SaveChangesAsync(cancellationToken);

            return tache;
        }
    }
}
