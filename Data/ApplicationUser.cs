using Microsoft.AspNetCore.Identity;
using SkillBridge.Models;

namespace SkillBridge.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public UserProfile? Profile { get; set; }
    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;
}

