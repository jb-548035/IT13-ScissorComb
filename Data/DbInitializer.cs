using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ScissorCombApp.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // ============================================
            // 1. Ensure Roles exist
            // ============================================
            string[] roles = { "Admin", "Employee", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                    Console.WriteLine($"Created role: {role}");
                }
            }

            // ============================================
            // 2. Seed Admin Account
            // ============================================
            var adminEmail = "admin@scissorcomb.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                    Console.WriteLine("Created Admin user");
                }
                else
                {
                    Console.WriteLine($"Failed to create Admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                // Ensure role is assigned
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Get the admin user again (in case it was just created or existed)
            adminUser = await userManager.FindByEmailAsync(adminEmail);

            // Seed CRM Admins table (link to Identity)
            if (adminUser != null)
            {
                var existingAdmin = await context.Admins.FirstOrDefaultAsync(a => a.IdentityUserId == adminUser.Id);
                if (existingAdmin == null)
                {
                    var adminRecord = new Admin
                    {
                        IdentityUserId = adminUser.Id,
                        Email = adminEmail,
                        PasswordHash = "HASHED_BY_IDENTITY", // Placeholder, actual hash is in AspNetUsers
                        Role = "SuperAdmin",
                        LastLogin = DateTime.Now
                    };
                    context.Admins.Add(adminRecord);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created CRM Admin record");
                }
            }

            // ============================================
            // 3. Seed Employee User (Barber 1 - David Chen)
            // ============================================
            var barber1Email = "barber1@scissorcomb.com";
            var barber1User = await userManager.FindByEmailAsync(barber1Email);

            if (barber1User == null)
            {
                var user = new IdentityUser
                {
                    UserName = barber1Email,
                    Email = barber1Email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Barber123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Employee");
                    Console.WriteLine("Created Barber1 user");
                }
            }

            barber1User = await userManager.FindByEmailAsync(barber1Email);

            // Seed CRM User and Employee records for Barber 1
            if (barber1User != null)
            {
                var existingCrmUser = await context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == barber1User.Id);

                if (existingCrmUser == null)
                {
                    var crmUser = new User
                    {
                        IdentityUserId = barber1User.Id,
                        FirstName = "David",
                        MiddleName = "",
                        LastName = "Chen",
                        ContactNum = "09876543210",
                        Email = barber1Email,
                        BirthDate = new DateTime(1990, 5, 20),
                        Status = "Active",
                        LoyaltyPoints = 0,
                        PreferredNotification = "SMS",
                        StyleFormula = "Classic Cut formula",
                        PreferenceNotes = "Prefers scissor cuts over clippers",
                        CreatedAt = DateTime.Now,
                        IsDeleted = false
                    };
                    context.AppUsers.Add(crmUser);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created CRM User for Barber1");

                    var employee = new Employee
                    {
                        UserId = crmUser.UserId,
                        Firstname = "David",
                        Middlename = "",
                        Lastname = "Chen",
                        Contactnum = "09876543210",
                        Status = "Active",
                        Specialization = "Classic Haircuts & Beard Shape",
                        CommissionRate = 15.00m,
                        HireDate = DateTime.Today.AddYears(-1),
                        IsDeleted = false
                    };
                    context.Employees.Add(employee);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created Employee record for Barber1");
                }
            }

            // ============================================
            // 4. Seed Employee User (Barber 2 - Marcus Johnson)
            // ============================================
            var barber2Email = "barber2@scissorcomb.com";
            var barber2User = await userManager.FindByEmailAsync(barber2Email);

            if (barber2User == null)
            {
                var user = new IdentityUser
                {
                    UserName = barber2Email,
                    Email = barber2Email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Barber123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Employee");
                    Console.WriteLine("Created Barber2 user");
                }
            }

            barber2User = await userManager.FindByEmailAsync(barber2Email);

            // Seed CRM User and Employee records for Barber 2
            if (barber2User != null)
            {
                var existingCrmUser = await context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == barber2User.Id);

                if (existingCrmUser == null)
                {
                    var crmUser = new User
                    {
                        IdentityUserId = barber2User.Id,
                        FirstName = "Marcus",
                        MiddleName = "",
                        LastName = "Johnson",
                        ContactNum = "09876543211",
                        Email = barber2Email,
                        BirthDate = new DateTime(1992, 8, 12),
                        Status = "Active",
                        LoyaltyPoints = 0,
                        PreferredNotification = "SMS",
                        StyleFormula = "Beard Fade formula",
                        PreferenceNotes = "Likes to use pomade",
                        CreatedAt = DateTime.Now,
                        IsDeleted = false
                    };
                    context.AppUsers.Add(crmUser);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created CRM User for Barber2");

                    var employee = new Employee
                    {
                        UserId = crmUser.UserId,
                        Firstname = "Marcus",
                        Middlename = "",
                        Lastname = "Johnson",
                        Contactnum = "09876543211",
                        Status = "Active",
                        Specialization = "Beard Trim & Shape",
                        CommissionRate = 12.50m,
                        HireDate = DateTime.Today.AddMonths(-6),
                        IsDeleted = false
                    };
                    context.Employees.Add(employee);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created Employee record for Barber2");
                }
            }

            // ============================================
            // 5. Seed Customer User
            // ============================================
            var customerEmail = "customer@scissorcomb.com";
            var customerUser = await userManager.FindByEmailAsync(customerEmail);

            if (customerUser == null)
            {
                var user = new IdentityUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Customer123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                    Console.WriteLine("Created Customer user");
                }
            }

            customerUser = await userManager.FindByEmailAsync(customerEmail);

            // Seed CRM User and Loyalty records for Customer
            if (customerUser != null)
            {
                var existingCrmUser = await context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == customerUser.Id);

                if (existingCrmUser == null)
                {
                    var crmUser = new User
                    {
                        IdentityUserId = customerUser.Id,
                        FirstName = "John",
                        MiddleName = "",
                        LastName = "Doe",
                        ContactNum = "09171234567",
                        Email = customerEmail,
                        BirthDate = new DateTime(1998, 6, 15),
                        Status = "Active",
                        LoyaltyPoints = 150,
                        PreferredNotification = "SMS",
                        StyleFormula = "Low Fade side part",
                        PreferenceNotes = "Uses matte clay",
                        CreatedAt = DateTime.Now,
                        IsDeleted = false
                    };
                    context.AppUsers.Add(crmUser);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created CRM User for Customer");

                    var loyalty = new CustomerLoyalty
                    {
                        UserId = crmUser.UserId,
                        TotalVisits = 5,
                        TotalPointsEarned = 150,
                        TotalPointsRedeemed = 0,
                        LoyaltyLevel = "Bronze",
                        LevelAchievedDate = DateTime.Now,
                        LastUpdated = DateTime.Now
                    };
                    context.CustomerLoyalties.Add(loyalty);
                    await context.SaveChangesAsync();
                    Console.WriteLine("Created Loyalty record for Customer");
                }
            }

            // ============================================
            // 6. Seed Employee Schedules (if employees exist)
            // ============================================
            var employees = await context.Employees.ToListAsync();

            foreach (var employee in employees)
            {
                var existingSchedules = await context.EmployeeSchedules
                    .Where(s => s.EmployeeId == employee.EmployeeId)
                    .ToListAsync();

                // Only seed if no schedules exist for this employee
                if (!existingSchedules.Any())
                {
                    var schedulesToAdd = new List<EmployeeSchedule>();

                    for (int i = 0; i < 14; i++)
                    {
                        var date = DateTime.Today.AddDays(i);
                        // Skip Sundays (closed)
                        if (date.DayOfWeek != DayOfWeek.Sunday)
                        {
                            schedulesToAdd.Add(new EmployeeSchedule
                            {
                                EmployeeId = employee.EmployeeId,
                                WorkDate = date,
                                StartTime = new TimeSpan(9, 0, 0),  // 9 AM
                                EndTime = new TimeSpan(18, 0, 0), // 6 PM
                                ShiftType = "FullDay",
                                Status = "Scheduled"
                            });
                        }
                    }

                    if (schedulesToAdd.Any())
                    {
                        context.EmployeeSchedules.AddRange(schedulesToAdd);
                        await context.SaveChangesAsync();
                        Console.WriteLine($"Created {schedulesToAdd.Count} schedules for Employee: {employee.Firstname} {employee.Lastname}");
                    }
                }
            }

            // ============================================
            // 7. Seed Services if empty
            // ============================================
            if (!await context.Services.AnyAsync())
            {
                var services = new[]
                {
                    new Service { ServiceName = "Classic Haircut", BasePrice = 25.00m, DefaultDurationMinutes = 30, Category = "Haircut", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Premium Haircut + Wash", BasePrice = 40.00m, DefaultDurationMinutes = 45, Category = "Haircut", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Hot Towel Shave", BasePrice = 20.00m, DefaultDurationMinutes = 30, Category = "Shave", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Beard Trim & Shape", BasePrice = 15.00m, DefaultDurationMinutes = 20, Category = "Shave", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Hair Coloring", BasePrice = 60.00m, DefaultDurationMinutes = 90, Category = "Coloring", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Scalp Treatment", BasePrice = 35.00m, DefaultDurationMinutes = 45, Category = "Treatment", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Kids Haircut (under 12)", BasePrice = 18.00m, DefaultDurationMinutes = 25, Category = "Haircut", IsActive = true, IsDeleted = false },
                    new Service { ServiceName = "Full Package (Cut + Shave + Treatment)", BasePrice = 85.00m, DefaultDurationMinutes = 120, Category = "Treatment", IsActive = true, IsDeleted = false }
                };

                context.Services.AddRange(services);
                await context.SaveChangesAsync();
                Console.WriteLine($"Created {services.Length} services");
            }

            // ============================================
            // 8. Seed Customer Segments if empty
            // ============================================
            if (!await context.CustomerSegments.AnyAsync())
            {
                var segments = new[]
                {
                    new CustomerSegment { SegmentName = "VIP Customers", Criteria = "{\"min_visits\": 10, \"min_spent\": 500}", CustomerCount = 0, IsActive = true },
                    new CustomerSegment { SegmentName = "New Customers", Criteria = "{\"max_visits\": 2, \"days_since_first_visit\": 30}", CustomerCount = 0, IsActive = true },
                    new CustomerSegment { SegmentName = "At Risk Churn", Criteria = "{\"days_since_last_visit\": 60, \"max_visits_last_90days\": 1}", CustomerCount = 0, IsActive = true },
                    new CustomerSegment { SegmentName = "Birthday Month", Criteria = "{\"birthday_month\": \"current\"}", CustomerCount = 0, IsActive = true }
                };

                context.CustomerSegments.AddRange(segments);
                await context.SaveChangesAsync();
                Console.WriteLine($"Created {segments.Length} customer segments");
            }

            Console.WriteLine("Database seeding completed successfully!");
        }
    }
}