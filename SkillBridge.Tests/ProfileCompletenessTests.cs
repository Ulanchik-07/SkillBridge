using SkillBridge.DTOs;
using SkillBridge.Models;
using SkillBridge.Services;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;

namespace SkillBridge.Tests;

public class ProfileCompletenessTests
{
    [Fact]
    public void Empty_profile_has_zero_completion()
    {
        var service = CreateService();
        var result = service.CalculateProfileCompleteness(new ProfileDto(), [], []);
        Assert.Equal(0, result);
    }

    [Fact]
    public void Complete_profile_never_exceeds_100()
    {
        var service = CreateService();
        var profile = new ProfileDto
        {
            FirstName = "Аружан", LastName = "Иванова", City = "Алматы",
            University = "Almaty University", Specialty = "Software Engineering",
            StudyCourse = 3, Description = "Developer", WorkExperience = "Projects",
            GitHubUrl = "https://github.com/example", LinkedInUrl = "https://linkedin.com/in/example"
        };
        var skills = new[] { new UserSkillDto(1, "C#", "Программирование", SkillLevel.Advanced, false), new UserSkillDto(2, "English", "Языки", SkillLevel.Beginner, true) };
        var interests = new[] { new InterestDto(1, "AI") };
        var result = service.CalculateProfileCompleteness(profile, skills, interests);
        Assert.True(result is >= 0 and <= 100);
    }

    private static UserProfileService CreateService()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite("Data Source=:memory:").Options;
        var factory = new TestDbContextFactory(options);
        return new UserProfileService(factory);
    }

    private sealed class TestDbContextFactory(DbContextOptions<ApplicationDbContext> options) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => new(options);
        public Task<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
