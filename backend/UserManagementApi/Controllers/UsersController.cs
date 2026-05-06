using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApi.Data;
using UserManagementApi.Models;
using UserManagementApi.DTOs.User;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // 1. ሁሉንም ተጠቃሚዎች ማግኘት (በ UserDto መልክ)
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetUsers()
    {
        var users = await _context.Users
            .Select(user => new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Gender = user.Gender,
                Role = user.Role
            })
            .ToListAsync();

        return Ok(users);
    }

    // 2. አዲስ ተጠቃሚ መመዝገብ (CreateUserDto በመጠቀም)
    [HttpPost]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto createUserDto)
    {
        // ሀ. ፓስወርዱን Hash ማድረግ (ደህንነትን ለመጠበቅ)
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password);

        // ለ. ከ DTO ወደ User Model (Entity) መቀየር (Mapping)
        var user = new User
        {
            FullName = createUserDto.FullName,
            Email = createUserDto.Email,
            PhoneNumber = createUserDto.PhoneNumber,
            PasswordHash = hashedPassword, // የተመሰጠረ ፓስወርድ
            Role = "User" // Default Role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // ሐ. የተቀመጠውን ዳታ ወደ UserDto መቀየር (ለተጠቃሚው መልሶ ለመላክ)
        var userDto = new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Gender = user.Gender,
            Role = user.Role
        };

        return Ok(userDto);
    }

    // 3. አንድን ተጠቃሚ በ ID መፈለግ
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        // ተጠቃሚውን ከዳታቤዝ መፈለግ
        var user = await _context.Users.FindAsync(id);

        // ተጠቃሚው ካልተገኘ 404 Not Found መመለስ
        if (user == null)
        {
            return NotFound(new { message = "ተጠቃሚው አልተገኘም!" });
        }

        // መረጃውን ወደ UserDto መቀየር
        var userDto = new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Gender = user.Gender,
            Role = user.Role
        };

        return Ok(userDto);
    }


    // 4. የተጠቃሚን መረጃ ማሻሻል (Update)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDto updateUserDto)
    {
        // ሀ. መጀመሪያ ተጠቃሚው በዳታቤዝ ውስጥ መኖሩን ማረጋገጥ
        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            return NotFound(new { message = "ሊታደስ የሚገባው ተጠቃሚ አልተገኘም!" });
        }

        // ለ. መረጃዎቹን ማሻሻል (ከ DTO ወደ Entity መገልበጥ)
        user.FullName = updateUserDto.FullName;
        user.Email = updateUserDto.Email;
        user.PhoneNumber = updateUserDto.PhoneNumber;

        // ማስታወሻ፡ CreatedAt ወይም PasswordHash እዚህ ጋር አይቀየሩም

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return StatusCode(500, "መረጃውን ለማደስ ሙከራ ሲደረግ ስህተት ተፈጥሯል!");
        }

        return Ok(new { message = "የተጠቃሚው መረጃ በትክክል ታድሷል!" });
    }

    // 5. ተጠቃሚን በ ID መሰረዝ
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        // ሀ. ተጠቃሚው በዳታቤዝ ውስጥ መኖሩን መፈለግ
        var user = await _context.Users.FindAsync(id);

        // ለ. ካልተገኘ 404 Not Found መመለስ
        if (user == null)
        {
            return NotFound(new { message = "ሊሰረዝ የተፈለገው ተጠቃሚ አልተገኘም!" });
        }

        // ሐ. ተጠቃሚውን ከዳታቤዝ ማስወገድ
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        // መ. በተሳካ ሁኔታ መሰረዙን የሚገልጽ መልስ መመለስ
        return Ok(new { message = $"መታወቂያ ቁጥሩ {id} የሆነ ተጠቃሚ በተሳካ ሁኔታ ተሰርዟል!" });
    }

}