
namespace GameStore.API.DTOs;

public class LoginResponseDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public string SessionToken { get; set; } = string.Empty;
}
