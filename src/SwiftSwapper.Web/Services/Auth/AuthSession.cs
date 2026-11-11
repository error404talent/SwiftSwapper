namespace SwiftSwapper.Web.Services.Auth
{
    public class AuthSession
    {
        public string? Token { get; private set; }
        public string? UserId { get; private set; }
        public string? PublicUserId { get; private set; }
        public string? Email { get; private set; }

        public event Action? OnChange;

        public bool IsAuthenticated =>
            !string.IsNullOrEmpty(Token);

        public void SetSession(
            string token,
            string userId,
            string publicUserId,
            string email)
        {
            Token = token;
            UserId = userId;
            PublicUserId = publicUserId;
            Email = email;
            OnChange?.Invoke();
        }

        public void ClearSession()
        {
            Token = null;
            UserId = null;
            PublicUserId = null;
            Email = null;
            OnChange?.Invoke();
        }
    }
}