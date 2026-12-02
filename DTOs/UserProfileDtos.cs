using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed class ProfileDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? City { get; set; }
    public string? University { get; set; }
    public string? Specialty { get; set; }
    public int? StudyCourse { get; set; }
    public string? Description { get; set; }
    public string? WorkExperience { get; set; }
    public string? GitHubUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? WebsiteUrl { get; set; }
}

public sealed record UserSkillDto(int SkillId, string SkillName, string Category, SkillLevel Level, bool IsWanted);
public sealed record InterestDto(int Id, string Name);

