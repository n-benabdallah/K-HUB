using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain.Users;

namespace Hkn.Module.Notes.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        _ = CreateMap<UserEntity, User>()
            .ReverseMap();
    }
}
