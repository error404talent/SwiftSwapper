
using Microsoft.AspNetCore.Identity;
using EduSpace.API.Models;

namespace EduSpace.API.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public User UserProfile { get; set; } = null!;

    }
}
