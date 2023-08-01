using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;

namespace Hkn.Presentation.DTOs.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDTO, User>()
                .ReverseMap();
        }
    }
}
