using UserManagementApi.DTOs.User;
using UserManagementApi.Models;
using UserManagementApi.DTOs.Auth;

namespace UserManagementApi.Interfaces;

public interface IAuthService
{
    Task<UserDto?> Register(RegisterDto registerDto);
    Task<string?> Login(LoginDto loginDto);
    string CreateToken(User user);
}