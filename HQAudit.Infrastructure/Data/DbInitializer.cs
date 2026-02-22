using Microsoft.AspNetCore.Identity;
using HQAudit.Domain.Entities;
using HQAudit.Domain.Enums;

namespace HQAudit.Infrastructure.Data;

/// <summary>
/// Database seeding initializer
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
    {
        // Create database if it doesn't exist
        try
        {
            context.Database.EnsureCreated();
        }
        catch
        {
            // Database unavailable - continue without seeding
            return;
        }

        // Check if we've already seeded
        try
        {
            if (context.CriterionCategories.Any())
            {
                return; // DB is already seeded
            }
        }
        catch
        {
            // Database unavailable - continue without seeding
            return;
        }

        // Seed roles
        var roles = new[] { "Admin", "Inspector", "Manager" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole { Name = role, NormalizedName = role.ToUpper() });
            }
        }

        // Seed admin user
        var adminEmail = "admin@hqaudit.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Role = "Admin"
            };

            var result = await userManager.CreateAsync(adminUser, "TempP@ss123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed additional test users
        var testUsers = new[]
        {
            new { Email = "jean@example.com", Password = "Jean@1234", FirstName = "Jean", LastName = "Dupont", Role = "Inspector" },
            new { Email = "marie@example.com", Password = "Marie@1234", FirstName = "Marie", LastName = "Martin", Role = "Inspector" },
            new { Email = "pierre@example.com", Password = "Pierre@1234", FirstName = "Pierre", LastName = "Bernard", Role = "Manager" }
        };

        foreach (var testUser in testUsers)
        {
            var user = await userManager.FindByEmailAsync(testUser.Email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    Id = Guid.NewGuid(),
                    UserName = testUser.Email,
                    Email = testUser.Email,
                    EmailConfirmed = true,
                    FirstName = testUser.FirstName,
                    LastName = testUser.LastName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Role = testUser.Role
                };

                var result = await userManager.CreateAsync(user, testUser.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, testUser.Role);
                }
            }
        }

        // Seed criterion categories
        var categories = new[]
        {
            new CriterionCategory
            {
                Id = Guid.NewGuid(),
                Name = "Hygiene & Personal Cleanliness",
                Description = "Assessment of personal hygiene standards and staff cleanliness",
                Weight = 20,
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new CriterionCategory
            {
                Id = Guid.NewGuid(),
                Name = "Facility Maintenance",
                Description = "Evaluation of facility cleanliness and maintenance",
                Weight = 20,
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new CriterionCategory
            {
                Id = Guid.NewGuid(),
                Name = "Food Storage & Handling",
                Description = "Assessment of proper food storage and handling procedures",
                Weight = 25,
                Order = 3,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new CriterionCategory
            {
                Id = Guid.NewGuid(),
                Name = "Pest Control",
                Description = "Evaluation of pest control measures",
                Weight = 15,
                Order = 4,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new CriterionCategory
            {
                Id = Guid.NewGuid(),
                Name = "Documentation & Records",
                Description = "Assessment of proper documentation and record keeping",
                Weight = 20,
                Order = 5,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        };

        await context.CriterionCategories.AddRangeAsync(categories);
        await context.SaveChangesAsync();

        // Seed criteria
        var criteria = new List<Criterion>();

        // Hygiene & Personal Cleanliness
        var hygiene = categories[0];
        criteria.AddRange(new[]
        {
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = hygiene.Id,
                Code = "HYG-001",
                Description = "Staff wash hands regularly and before handling food",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Observe hand washing practices throughout service",
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = hygiene.Id,
                Code = "HYG-002",
                Description = "Staff wears clean uniforms and proper hair covering",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Check staff appearance and uniform cleanliness",
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = hygiene.Id,
                Code = "HYG-003",
                Description = "Staff does not wear jewelry or nail polish",
                IsCritical = false,
                MaxScore = 10,
                Guidance = "Verify staff compliance with jewelry and nail policy",
                Order = 3,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        });

        // Facility Maintenance
        var facility = categories[1];
        criteria.AddRange(new[]
        {
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = facility.Id,
                Code = "FAC-001",
                Description = "Kitchen floors are clean and non-slippery",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Inspect floor condition and cleanliness",
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = facility.Id,
                Code = "FAC-002",
                Description = "Surfaces and equipment are clean and sanitized",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Check all food contact surfaces",
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = facility.Id,
                Code = "FAC-003",
                Description = "Storage areas are organized and clean",
                IsCritical = false,
                MaxScore = 10,
                Guidance = "Assess storage room organization",
                Order = 3,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        });

        // Food Storage & Handling
        var storage = categories[2];
        criteria.AddRange(new[]
        {
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = storage.Id,
                Code = "STR-001",
                Description = "Refrigeration maintained at proper temperature",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Check refrigerator thermometer readings",
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = storage.Id,
                Code = "STR-002",
                Description = "Raw and cooked foods separated properly",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Verify cross-contamination prevention",
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = storage.Id,
                Code = "STR-003",
                Description = "Foods properly labeled with dates",
                IsCritical = false,
                MaxScore = 10,
                Guidance = "Check labeling and date marking",
                Order = 3,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        });

        // Pest Control
        var pest = categories[3];
        criteria.AddRange(new[]
        {
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = pest.Id,
                Code = "PST-001",
                Description = "No signs of pest infestation",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Inspect for rodents, insects, or droppings",
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = pest.Id,
                Code = "PST-002",
                Description = "Entry points sealed and doors have closers",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Check seals on doors and windows",
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        });

        // Documentation & Records
        var docs = categories[4];
        criteria.AddRange(new[]
        {
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = docs.Id,
                Code = "DOC-001",
                Description = "Temperature logs maintained daily",
                IsCritical = true,
                MaxScore = 10,
                Guidance = "Review temperature recording procedures",
                Order = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            },
            new Criterion
            {
                Id = Guid.NewGuid(),
                CategoryId = docs.Id,
                Code = "DOC-002",
                Description = "Cleaning schedules and logs available",
                IsCritical = false,
                MaxScore = 10,
                Guidance = "Check existence and compliance with cleaning logs",
                Order = 2,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminUser.Id
            }
        });

        await context.Criteria.AddRangeAsync(criteria);
        await context.SaveChangesAsync();

        // Seed sample establishment
        var establishment = new Establishment
        {
            Id = Guid.NewGuid(),
            Name = "Green Valley Restaurant",
            Type = EstablishmentType.Restaurant,
            Phone = "+1-555-0123",
            Email = "contact@greenvalley.com",
            LicenseNumber = "REST-2024-001",
            CreatedAt = DateTime.UtcNow,
            CreatedBy = adminUser.Id
        };

        await context.Establishments.AddAsync(establishment);
        await context.SaveChangesAsync();
    }
}
