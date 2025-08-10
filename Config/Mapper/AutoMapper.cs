using AutoMapper;
using barber_saas.Users.DTOS;
using barber_saas.Users.Entities;

namespace barber_saas.Config.Mapper;

public class UserProfile: Profile
{
    public UserProfile()
    {
        CreateMap<User, RegisterDTO>().ReverseMap();
        CreateMap<User, LoginDTO>().ReverseMap();
        CreateMap<User, UpdateUserDTO>().ReverseMap();
    }
}