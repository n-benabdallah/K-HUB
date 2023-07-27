using AutoMapper;
using Hkn.Module.Notes.Models;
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
