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
    public TacheStatut Statut { get; set; } = TacheStatut.Brouillon;
    public TacheCriticite Criticite { get; set; } = TacheCriticite.Normal;
    public TacheType Type { get; set; }
    public TacheCategorie Categorie { get; set; }

    private class Handler : IRequestHandler<CreerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;


        public Handler(ITachesService tachesService, IHokenDbContext context, IMapper mapper)
        {
            _tachesServices = tachesService;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Tache> Handle(CreerTacheCommand request, CancellationToken cancellationToken)
        {
            Tache dto = _mapper.Map<Tache>(request);

            if (dto.Statut == TacheStatut.Publie)
            {
                dto.PublicationDate = DateTime.Now;
            }
            else if (dto.Statut == TacheStatut.EnCours)
            {
                dto.DebutTraitementDate = DateTime.Now;
                dto.PublicationDate = DateTime.Now;
            }


            Tache tache = await _tachesServices
                .CreateTacheAsync(
                    dto,
                    cancellationToken);

            return tache;
        }
    }
}
