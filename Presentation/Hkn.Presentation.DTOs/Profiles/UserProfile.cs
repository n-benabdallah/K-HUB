using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Presentation.DTOs.Temporaries.Users;

namespace Hkn.Presentation.DTOs.Profiles;

public class UserProfile : Profile
{
    public UserProfile()
    {
        _ = CreateMap<UserDTO, User>()
            .ReverseMap();
    }
}
