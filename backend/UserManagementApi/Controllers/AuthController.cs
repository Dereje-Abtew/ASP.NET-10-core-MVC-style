using Microsoft.AspNetCore.Mvc;
using UserManagementApi.DTOs.Auth;
using UserManagementApi.DTOs.User;
using UserManagementApi.Interfaces;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
    {
        if (registerDto.Password != registerDto.ConfirmPassword)
            return BadRequest("ፓስወርዶቹ አይመሳሰሉም!");

        var result = await _authService.Register(registerDto);
        if (result == null)
            return BadRequest("ይህ ኢሜይል አስቀድሞ ተመዝግቧል።");

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult> Login(LoginDto loginDto)
    {
        var token = await _authService.Login(loginDto);
        if (token == null)
            return BadRequest("ኢሜይል ወይም ፓስወርድ ስህተት ነው!");

        return Ok(new { Token = token, Message = "እንኳን ደህና መጡ!" });
    }
}