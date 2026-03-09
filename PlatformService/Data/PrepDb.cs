using Microsoft.EntityFrameworkCore;
using PlatformService.Models;

namespace PlatformService.Data
{
    public static class PrepDb
    {
        public static void PrepPopulation(IApplicationBuilder app, bool isProd)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>()!, isProd);
            }
        }

        private static void SeedData(AppDbContext context, bool isProd)
        {
            if (isProd)
            {
                Console.WriteLine("--> Attempting to apply migrations...");
                try
                {
                    context.Database.Migrate();
                    Console.WriteLine("--> Migrations applied successfully");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"--> Could not run migrations: {ex.Message}");
                    Console.WriteLine("--> Using EnsureCreated instead...");
                    try
                    {
                        context.Database.EnsureCreated();
                        Console.WriteLine("--> Database schema created");
                    }
                    catch (Exception ex2)
                    {
                        Console.WriteLine($"--> Could not create schema: {ex2.Message}");
                        return;
                    }
                }
            }

            // Seed data regardless of production/development
            try
            {
                if (!context.Platforms.Any())
                {
                    Console.WriteLine("--> Seeding Data...");

                    context.Platforms.AddRange(
                        new Platform() { Name = "Dot Net", Publisher = "Microsoft", Cost = "Free" },
                        new Platform() { Name = "SQL Server Express", Publisher = "Microsoft", Cost = "Free" },
                        new Platform() { Name = "Kubernetes", Publisher = "Cloud Native Computing Foundation", Cost = "Free" },
                        new Platform() { Name = "Docker", Publisher = "Docker Inc", Cost = "Free" },
                        new Platform() { Name = "Azure", Publisher = "Microsoft", Cost = "Pay as you go" }
                    );

                    context.SaveChanges();
                    Console.WriteLine("--> Seeding completed");
                }
                else
                {
                    Console.WriteLine("--> We already have data");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not check/seed data: {ex.Message}");
            }
        }
    }
}