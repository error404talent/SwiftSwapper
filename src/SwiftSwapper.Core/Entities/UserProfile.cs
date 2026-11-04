namespace SwiftSwapper.Core.Entities
{
    public class UserProfile
    {
        public string UserKey { get; set; } = string.Empty;

        public string PublicUserId { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string Surname { get; set; } = string.Empty;

        public string Nationality { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }

        public decimal DailyLimitBWP { get; set; }

        public string AccountStatus { get; set; } = "Active";
    }
}
