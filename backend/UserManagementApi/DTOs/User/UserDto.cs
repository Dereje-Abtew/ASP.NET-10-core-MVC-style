namespace UserManagementApi.DTOs.User;

public class UserDto
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Gender { get; set; }
    public required string Role { get; set; }
}