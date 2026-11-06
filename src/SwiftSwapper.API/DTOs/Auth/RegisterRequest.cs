namespace SwiftSwapper.API.DTOs.Auth
{
    public class RegisterRequest
    {
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Nationality { get; set; } = string.Empty;
    }
}