using DigitalHub.AuditSystem.Domain.Entities;
using DigitalHub.AuditSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DigitalHub.AuditSystem.Infrastructure.Persistence.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Users.AnyAsync())
        {
            var users = new List<User>
            {
                new() { Id = 1, Name = "Omar Tantawy" },
                new() { Id = 2, Name = "Ali Zein" },
                new() { Id = 3, Name = "Khaled Kassab" },
                new() { Id = 4, Name = "Mahmoud Elnabwy" },
                new() { Id = 5, Name = "endimohamed" }
            };
            await context.Users.AddRangeAsync(users);
        }

        if (!await context.Courses.AnyAsync())
        {
            var courses = new List<Course>
            {
              new() { Id = 1, Title = "ASP.NET Core Fundamentals" },
              new() { Id = 2, Title = "Clean Architecture Basics" },
              new() { Id = 3, Title = "CQRS" },
              new() { Id = 4, Title = "Event Driven Architecture" }
            };
            await context.Courses.AddRangeAsync(courses);
        }

        await context.SaveChangesAsync();
    }
}