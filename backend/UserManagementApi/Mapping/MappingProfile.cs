using AutoMapper;
using UserManagementApi.Models;
using UserManagementApi.DTOs.User;

namespace UserManagementApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ከ User ሞዴል ወደ UserDto ቀይርልኝ
        CreateMap<User, UserDto>();
    }
}