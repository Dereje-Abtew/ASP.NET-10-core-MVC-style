namespace UserManagementApi.DTOs.Auth;

public class RegisterDto
{
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Gender { get; set; }
    public required string Password { get; set; }
    
    // ተጠቃሚው ፓስወርዱን በትክክል መጻፉን ለማረጋገጥ (Optional)
    public required string ConfirmPassword { get; set; } 
}