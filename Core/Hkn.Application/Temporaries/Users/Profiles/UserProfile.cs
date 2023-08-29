using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Domain.Temporaries.Users;

namespace Hkn.Application.Temporaries.Users.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        _ = CreateMap<UserEntity, User>()
            .ReverseMap();
    }
}
