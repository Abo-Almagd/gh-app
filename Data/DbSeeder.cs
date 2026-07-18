using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParticipantsApp.Models;

namespace ParticipantsApp.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string ViewerRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // Apply any pending migrations (creates the schema if it doesn't exist yet).
        await context.Database.MigrateAsync();

        // ---- Roles ----
        foreach (var role in new[] { AdminRole, ViewerRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // ---- Users ----
        await EnsureUserAsync(userManager, "admin@app.com", "Admin@123", AdminRole);
        await EnsureUserAsync(userManager, "user@app.com", "User@123", ViewerRole);

        // ---- Participants ----
        if (!await context.Participants.AnyAsync())
        {
            context.Participants.AddRange(SampleParticipants());
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new Exception($"Failed to create {email}: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }

    private static IEnumerable<Participant> SampleParticipants() => new[]
    {
        new Participant { Name = "Sarah Johnson",   Salary = 95000m, Age = 34, MobileNumber = "+1 415 555 0142", Address = "742 Evergreen Terrace, San Francisco, CA", JobDescription = "Senior Software Engineer building distributed cloud services." },
        new Participant { Name = "Ahmed Hassan",    Salary = 72000m, Age = 29, MobileNumber = "+20 100 234 5678", Address = "15 El-Nasr Road, Cairo, Egypt",            JobDescription = "Full-stack developer focused on .NET and modern web UI." },
        new Participant { Name = "Maria Garcia",    Salary = 110000m, Age = 41, MobileNumber = "+34 612 345 678",  Address = "Calle Gran Vía 28, Madrid, Spain",           JobDescription = "Product Manager leading a cross-functional analytics team." },
        new Participant { Name = "Liam O'Connor",   Salary = 68000m, Age = 26, MobileNumber = "+353 87 123 4567",  Address = "12 Grafton Street, Dublin, Ireland",         JobDescription = "UX/UI Designer crafting delightful customer experiences." },
        new Participant { Name = "Yuki Tanaka",     Salary = 88000m, Age = 37, MobileNumber = "+81 90 1234 5678",  Address = "3-2-1 Shibuya, Tokyo, Japan",                JobDescription = "Data Scientist working on recommendation systems." },
        new Participant { Name = "Priya Sharma",    Salary = 79000m, Age = 31, MobileNumber = "+91 98765 43210",   Address = "MG Road, Bengaluru, India",                  JobDescription = "DevOps Engineer automating CI/CD and infrastructure." },
        new Participant { Name = "David Müller",    Salary = 102000m, Age = 45, MobileNumber = "+49 151 2345678",  Address = "Alexanderplatz 5, Berlin, Germany",          JobDescription = "Engineering Manager overseeing platform reliability." },
        new Participant { Name = "Fatima Al-Sayed", Salary = 64000m, Age = 28, MobileNumber = "+971 50 123 4567",  Address = "Sheikh Zayed Road, Dubai, UAE",              JobDescription = "QA Engineer specializing in automated test frameworks." },
    };
}
