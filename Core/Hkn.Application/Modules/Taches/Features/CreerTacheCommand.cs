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

    // Liaison Tache
    public required LiaisonTacheExterneSysteme ExterneSysteme { get; set; } = LiaisonTacheExterneSysteme.ModuleTaches;
    public required Guid CreateurID { get; set; } = new Guid();
    public required LiaisonTacheCoucheMetier CoucheMetier { get; set; }
    public required Guid CoucheMetierId { get; set; }

    private class Handler : IRequestHandler<CreerTacheCommand, Tache>
    {
        private readonly ITachesService _tachesServices;
        private readonly ILiaisonsTachesService _liaisonsTachesServices;
        private readonly IHokenDbContext _context;
        private readonly IMapper _mapper;


        public Handler(ITachesService tachesService, IHokenDbContext context, IMapper mapper, ILiaisonsTachesService liaisonsTachesServices)
        {
            _tachesServices = tachesService;
            _context = context;
            _mapper = mapper;
            _liaisonsTachesServices = liaisonsTachesServices;
        }

        public async Task<Tache> Handle(CreerTacheCommand request, CancellationToken cancellationToken)
        {
            try
            {
                LiaisonTache dtoLiaison = _mapper.Map<LiaisonTache>(request);
                LiaisonTache liaison = await _liaisonsTachesServices
                     .CreateLiaisonTacheAsync(
                         dtoLiaison,
                         cancellationToken
                     );

                Tache dtoTache = _mapper.Map<Tache>(request);
                dtoTache.Id = liaison.Id;
                if (dtoTache.Statut == TacheStatut.Publie)
                {
                    dtoTache.PublicationDate = DateTime.Now;
                }
                else if (dtoTache.Statut == TacheStatut.EnCours)
                {
                    dtoTache.DebutTraitementDate = DateTime.Now;
                    dtoTache.PublicationDate = DateTime.Now;
                }

                Tache tache = await _tachesServices
                    .CreateTacheAsync(
                        dtoTache,
                        cancellationToken
                    );

                liaison.ExterneSystemeId = tache.ExterneId;

                await _liaisonsTachesServices
                     .UpdateLiaisonTacheAsync(
                         liaison,
                         cancellationToken
                     );

                _ = await _context.SaveChangesAsync(cancellationToken);

                return tache;
            }
            catch (Exception ex)
            {
                throw new Exception("message", ex);
            }
        }
    }
}
