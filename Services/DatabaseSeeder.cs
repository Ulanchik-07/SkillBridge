using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class DatabaseSeeder(
    IServiceScopeFactory scopeFactory,
    IWebHostEnvironment environment,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync(CancellationToken ct = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync(ct);

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Student", "Employer", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (environment.IsDevelopment())
        {
            var adminEmail = Environment.GetEnvironmentVariable("SKILLBRIDGE_ADMIN_EMAIL");
            var adminPassword = Environment.GetEnvironmentVariable("SKILLBRIDGE_ADMIN_PASSWORD");
            if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
            {
                var adminUserManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var admin = await adminUserManager.FindByEmailAsync(adminEmail);
                if (admin is null)
                {
                    admin = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };
                    var created = await adminUserManager.CreateAsync(admin, adminPassword);
                    if (!created.Succeeded)
                        logger.LogWarning("Development admin was not created: {Errors}",
                            string.Join("; ", created.Errors.Select(x => x.Description)));
                }
                if (admin is not null && !await adminUserManager.IsInRoleAsync(admin, "Admin"))
                    await adminUserManager.AddToRoleAsync(admin, "Admin");
            }
        }

        var skills = new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["Программирование"] = ["C#", "Python", "JavaScript", "TypeScript", "Java", "SQL", "HTML", "CSS", "ASP.NET Core", "Git"],
            ["Дизайн"] = ["Figma", "UI/UX Design", "Graphic Design", "Photoshop", "Video Editing"],
            ["Языки"] = ["Казахский", "Русский", "Английский", "Корейский", "Китайский"],
            ["Бизнес"] = ["Marketing", "Sales", "SMM", "Project Management", "Entrepreneurship"]
        };
        foreach (var category in skills)
        foreach (var name in category.Value)
        {
            if (!await db.Skills.AnyAsync(x => x.Name == name, ct))
                db.Skills.Add(new Skill { Name = name, Category = category.Key });
        }
        await db.SaveChangesAsync(ct);

        if (!environment.IsDevelopment()) return;

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var demoPassword = Environment.GetEnvironmentVariable("SKILLBRIDGE_DEMO_PASSWORD");

        if (string.IsNullOrWhiteSpace(demoPassword))
            logger.LogInformation("Development demo users are not created without the SKILLBRIDGE_DEMO_PASSWORD environment variable.");
        else
        {

        for (var i = 1; i <= 10; i++)
        {
            var email = $"student{i}@demo.skillbridge.local";
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                IdentityResult result;
                result = await userManager.CreateAsync(user, demoPassword);
                if (!result.Succeeded)
                {
                    logger.LogWarning("Demo student {Email} was not created: {Errors}", email, string.Join("; ", result.Errors.Select(x => x.Description)));
                    continue;
                }
            }
            await EnsureRoleAsync(userManager, user, "Student");
            await EnsureProfileAsync(db, user.Id, $"Студент{i}", "SkillBridge", "Алматы", ct);
        }

        var employers = new[] { ("employer1@demo.skillbridge.local", "Astana Tech"), ("employer2@demo.skillbridge.local", "Nomad Studio"), ("employer3@demo.skillbridge.local", "Qazaq Solutions") };
        foreach (var (email, company) in employers)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, demoPassword);
                if (!result.Succeeded) continue;
            }
            await EnsureRoleAsync(userManager, user, "Employer");
            await EnsureProfileAsync(db, user.Id, company, "SkillBridge", "Астана", ct);
        }

        await SeedProjectsAsync(db, ct);
        await SeedJobsAsync(db, userManager, ct);
        await SeedSkillSwapProfilesAsync(db, ct);
        await SeedTeamFinderAsync(db, ct);
        await SeedCareerHubAsync(db, ct);
        await SeedPortfolioSmartMatchAsync(db, ct);
        }
    }

    private static async Task EnsureRoleAsync(UserManager<ApplicationUser> users, ApplicationUser user, string role)
    {
        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);
    }

    private static async Task EnsureProfileAsync(ApplicationDbContext db, string userId, string name, string university, string city, CancellationToken ct)
    {
        if (!await db.UserProfiles.AnyAsync(x => x.UserId == userId, ct))
        {
            db.UserProfiles.Add(new UserProfile { UserId = userId, FirstName = name, University = university, City = city });
            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task SeedProjectsAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var owner = await db.Users.FirstOrDefaultAsync(x => x.Email == "student1@demo.skillbridge.local", ct);
        if (owner is null || await db.Projects.AnyAsync(x => x.IsDemo, ct)) return;
        var projects = new[]
        {
            ("EduConnect", "Платформа для совместного обучения студентов.", "IT"), ("Campus UI", "Редизайн университетских сервисов.", "Дизайн"),
            ("Local Market", "Маркетплейс для малого бизнеса.", "Бизнес"), ("Green City", "Стартап для экологичных решений.", "Стартапы"),
            ("HackKaz", "Командный хакатон-проект с открытым набором.", "Хакатоны"), ("ResearchHub", "Университетская исследовательская платформа.", "Университетские проекты")
        };
        foreach (var (title, description, category) in projects)
            db.Projects.Add(new Project { OwnerId = owner.Id, Title = title, Description = description, Category = category, Status = ProjectStatus.Recruiting, IsDemo = true });
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedJobsAsync(ApplicationDbContext db, UserManager<ApplicationUser> users, CancellationToken ct)
    {
        var employer = await users.FindByEmailAsync("employer1@demo.skillbridge.local");
        if (employer is null || await db.Jobs.AnyAsync(x => x.IsDemo, ct)) return;
        var jobs = new[]
        {
            ("Junior C# Developer", "Astana Tech", "Астана", JobType.Internship, ExperienceLevel.Beginner),
            ("Frontend стажёр", "Nomad Studio", "Алматы", JobType.Internship, ExperienceLevel.Beginner),
            ("UI/UX практикант", "Qazaq Solutions", "Алматы", JobType.Practice, ExperienceLevel.Beginner),
            ("SQL Analyst Trainee", "Astana Tech", "Астана", JobType.Internship, ExperienceLevel.Beginner),
            ("SMM Assistant", "Nomad Studio", "Шымкент", JobType.PartTime, ExperienceLevel.Beginner),
            ("Junior Product Manager", "Qazaq Solutions", "Караганда", JobType.Practice, ExperienceLevel.Beginner),
            ("Python Backend Intern", "Astana Tech", "Алматы", JobType.Internship, ExperienceLevel.Beginner),
            ("Graphic Design Intern", "Nomad Studio", "Кызылорда", JobType.Remote, ExperienceLevel.Beginner),
            ("QA Practice", "Qazaq Solutions", "Астана", JobType.Practice, ExperienceLevel.Beginner),
            ("Project Coordinator", "Astana Tech", "Алматы", JobType.Hybrid, ExperienceLevel.Beginner)
        };
        foreach (var (title, company, city, type, level) in jobs)
            db.Jobs.Add(new Job { EmployerId = employer.Id, Title = title, CompanyName = company, City = city, Description = "Демонстрационная вакансия SkillBridge. Предназначена только для учебной проверки.", JobType = type, ExperienceLevel = level, Status = JobStatus.Published, IsDemo = true });
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedCareerHubAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var employers = new[]
        {
            ("employer1@demo.skillbridge.local", "Astana Tech", "Astana", "Технологии"),
            ("employer2@demo.skillbridge.local", "Nomad Studio", "Алматы", "Дизайн"),
            ("employer3@demo.skillbridge.local", "Qazaq Solutions", "Астана", "IT-консалтинг")
        };
        foreach (var (email, company, city, industry) in employers)
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
            if (user is null) continue;
            if (!await db.EmployerProfiles.AnyAsync(x => x.UserId == user.Id, ct))
                db.EmployerProfiles.Add(new EmployerProfile
                {
                    UserId = user.Id,
                    CompanyName = company,
                    LogoInitials = string.Concat(company.Split(' ').Take(2).Select(x => char.ToUpper(x[0]))),
                    Industry = industry,
                    City = city,
                    Description = "Учебная демонстрационная компания SkillBridge."
                });
        }

        var demoJobs = await db.Jobs.Where(x => x.IsDemo).ToListAsync(ct);
        var index = 0;
        foreach (var job in demoJobs)
        {
            job.Category = index % 3 == 0 ? JobCategory.IT : index % 3 == 1 ? JobCategory.WebDevelopment : JobCategory.Design;
            job.WorkFormat = index % 3 == 0 ? JobWorkFormat.Hybrid : index % 3 == 1 ? JobWorkFormat.Remote : JobWorkFormat.Office;
            job.EmploymentType = index % 3 == 0 ? JobEmploymentType.Internship :
                index % 3 == 1 ? JobEmploymentType.Practice : JobEmploymentType.FullTime;
            job.CareerExperienceLevel = JobExperienceLevel.NoExperience;
            job.Schedule = "Пн–Пт";
            job.FlexibleSchedule = index % 2 == 0;
            job.FullDescription ??= "Учебная подробная информация о вакансии.";
            job.Responsibilities ??= "Учебные задачи, совместная работа и развитие профессиональных навыков.";
            job.Requirements ??= "Мотивация, готовность учиться и базовые навыки.";
            job.Conditions ??= "Демонстрационные условия платформы SkillBridge.";
            job.RequiredSkills ??= index % 3 == 0 ? "C#, SQL" : index % 3 == 1 ? "JavaScript, HTML, CSS" : "Figma, UI/UX Design";
            index++;
        }
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedPortfolioSmartMatchAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == "student1@demo.skillbridge.local", ct);
        if (user is null) return;
        if (!await db.PortfolioItems.AnyAsync(x => x.UserId == user.Id && x.Title == "Campus Study Platform", ct))
        {
            db.PortfolioItems.Add(new PortfolioItem
            {
                UserId = user.Id,
                Title = "Campus Study Platform",
                ShortDescription = "Учебная платформа совместного обучения.",
                FullDescription = "Демонстрационный проект SkillBridge для практики ASP.NET Core и командной работы.",
                Description = "Учебная платформа совместного обучения.",
                Category = "IT",
                RoleName = "Backend Developer",
                Technologies = "C#, ASP.NET Core, SQLite",
                AcquiredSkills = "C#, SQL, Git",
                Results = "Реализован прототип платформы.",
                Status = PortfolioStatus.Completed,
                Visibility = PortfolioVisibility.Authenticated,
                IsImportedFromTeamFinder = false
            });
        }

        if (!await db.CareerGoals.AnyAsync(x => x.UserId == user.Id && x.Name == "Junior C# Developer", ct))
        {
            var goal = new CareerGoal
            {
                UserId = user.Id,
                Name = "Junior C# Developer"
            };
            db.CareerGoals.Add(goal);
            await db.SaveChangesAsync(ct);
            var skillNames = new[] { "C#", "SQL", "ASP.NET Core", "Git", "HTML" };
            foreach (var skillName in skillNames)
            {
                var skill = await db.Skills.FirstOrDefaultAsync(x => x.Name == skillName, ct);
                if (skill is not null)
                    db.CareerGoalSkills.Add(new CareerGoalSkill { CareerGoalId = goal.Id, SkillId = skill.Id });
            }
            var titles = new[] { "Выбрать карьерную цель", "Определить недостающие навыки",
                "Найти партнёра для обучения", "Найти проект для получения опыта",
                "Пополнить портфолио", "Найти подходящую вакансию", "Отправить отклик" };
            for (var i = 0; i < titles.Length; i++)
                db.RoadmapSteps.Add(new RoadmapStep
                {
                    CareerGoalId = goal.Id,
                    Order = i + 1,
                    Title = titles[i],
                    Status = i == 0 ? RoadmapStepStatus.Completed : RoadmapStepStatus.NotStarted,
                    IsVerifiedByPlatform = i == 0
                });
        }
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedTeamFinderAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var owner = await db.Users.FirstOrDefaultAsync(x => x.Email == "student1@demo.skillbridge.local", ct);
        if (owner is null) return;

        var projects = new[]
        {
            ("Образовательная AI-платформа", "IT", "Платформа для адаптивного обучения студентов."),
            ("Мобильное приложение для студентов", "Мобильные приложения", "Организация учебных задач и мероприятий."),
            ("Сайт для малого бизнеса", "Веб-разработка", "Онлайн-витрина и CRM для локального бизнеса."),
            ("Университетский хакатон", "Хакатоны", "Командный сервис для подготовки и проведения хакатона."),
            ("Финансовый трекер", "IT", "Учебный сервис контроля расходов и бюджета."),
            ("Система управления учебными проектами", "Университетские проекты", "Планирование задач, команд и сроков.")
        };

        foreach (var (title, category, description) in projects)
        {
            var project = await db.Projects.FirstOrDefaultAsync(x => x.Title == title && x.IsDemo, ct);
            if (project is null)
            {
                project = new Project
                {
                    OwnerId = owner.Id,
                    Title = title,
                    Description = description,
                    FullDescription = $"Учебный демонстрационный проект «{title}».",
                    Goal = "Получить практический опыт работы в команде.",
                    Category = category,
                    WorkFormat = WorkFormat.Hybrid,
                    City = "Алматы",
                    MaxMembers = 6,
                    Status = ProjectStatus.Recruiting,
                    IsDemo = true
                };
                db.Projects.Add(project);
                await db.SaveChangesAsync(ct);
            }
            else if (project.MaxMembers == 0)
            {
                project.MaxMembers = 6;
            }

            if (!await db.ProjectRoles.AnyAsync(x => x.ProjectId == project.Id, ct))
            {
                db.ProjectRoles.AddRange(
                    new ProjectRole { ProjectId = project.Id, Name = "Frontend Developer", RequiredSkills = "JavaScript, HTML, CSS", RequiredLevel = SkillLevel.Intermediate, Slots = 2 },
                    new ProjectRole { ProjectId = project.Id, Name = "Backend Developer", RequiredSkills = "C#, ASP.NET Core, SQL", RequiredLevel = SkillLevel.Intermediate, Slots = 2 },
                    new ProjectRole { ProjectId = project.Id, Name = "UI/UX Designer", RequiredSkills = "Figma, UI/UX Design", RequiredLevel = SkillLevel.Intermediate, Slots = 1 },
                    new ProjectRole { ProjectId = project.Id, Name = "Project Manager", RequiredSkills = "Project Management", RequiredLevel = SkillLevel.Beginner, Slots = 1 });
            }
            if (!await db.ProjectMembers.AnyAsync(x => x.ProjectId == project.Id && x.UserId == owner.Id, ct))
                db.ProjectMembers.Add(new ProjectMember { ProjectId = project.Id, UserId = owner.Id, RoleName = "Owner" });
        }
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedSkillSwapProfilesAsync(ApplicationDbContext db, CancellationToken ct)
    {
        var plans = new[]
        {
            ("student1@demo.skillbridge.local", "C#", "Английский", "Алматы"),
            ("student2@demo.skillbridge.local", "Python", "Английский", "Астана"),
            ("student3@demo.skillbridge.local", "Figma", "C#", "Шымкент"),
            ("student4@demo.skillbridge.local", "Английский", "Python", "Алматы"),
            ("student5@demo.skillbridge.local", "JavaScript", "Figma", "Караганда"),
            ("student6@demo.skillbridge.local", "SMM", "Английский", "Кызылорда"),
            ("student7@demo.skillbridge.local", "SQL", "C#", "Астана"),
            ("student8@demo.skillbridge.local", "UI/UX Design", "JavaScript", "Алматы"),
            ("student9@demo.skillbridge.local", "Marketing", "Project Management", "Шымкент"),
            ("student10@demo.skillbridge.local", "C#", "Английский", "Караганда")
        };

        foreach (var (email, teachingName, wantedName, city) in plans)
        {
            var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
            if (user is null) continue;
            var profile = await db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == user.Id, ct);
            if (profile is not null)
            {
                profile.City = city;
                profile.Description ??= "Демонстрационный профиль участника SkillSwap.";
            }

            foreach (var (skillName, wanted) in new[] { (teachingName, false), (wantedName, true) })
            {
                var skill = await db.Skills.FirstOrDefaultAsync(x => x.Name == skillName, ct);
                if (skill is null) continue;
                if (!await db.UserSkills.AnyAsync(x =>
                    x.UserId == user.Id && x.SkillId == skill.Id && x.IsWanted == wanted, ct))
                {
                    db.UserSkills.Add(new UserSkill
                    {
                        UserId = user.Id,
                        SkillId = skill.Id,
                        IsWanted = wanted,
                        Level = wanted ? SkillLevel.Beginner : SkillLevel.Intermediate
                    });
                }
            }
        }
        await db.SaveChangesAsync(ct);
    }
}
