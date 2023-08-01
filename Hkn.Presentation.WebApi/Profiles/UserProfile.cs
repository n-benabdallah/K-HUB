using AutoMapper;
using Hkn.Application.Temporaries.Projets.Models;
using Hkn.Presentation.DTOs;

namespace Hkn.Presentation.WebApi.Profiles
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
