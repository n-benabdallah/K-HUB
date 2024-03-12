using AutoMapper;
using Hkn.Application.Application.Utilisateurs.Models;
using Hkn.Domain.Application.Utilisateurs.Entities;

namespace Hkn.Application.Application.Utilisateurs.Mappings;
public class UtilisateurProfile : Profile
{
    public UtilisateurProfile()
    {
        _ = CreateMap<UtilisateurEntity, Utilisateur>()
            .ReverseMap();
    }
}
