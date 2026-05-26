using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ScissorCombApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> AppUsers { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<EmployeeSchedule> EmployeeSchedules { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Appointment> Appointments { get; set; } = null!;
        public DbSet<AppointmentService> AppointmentServices { get; set; } = null!;
        public DbSet<CustomerLoyalty> CustomerLoyalties { get; set; } = null!;
        public DbSet<CustomerInteraction> CustomerInteractions { get; set; } = null!;
        public DbSet<SupportTicket> SupportTickets { get; set; } = null!;
        public DbSet<MarketingCampaign> MarketingCampaigns { get; set; } = null!;
        public DbSet<CustomerSegment> CustomerSegments { get; set; } = null!;
        public DbSet<CampaignTarget> CampaignTargets { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<CustomerFeedback> CustomerFeedbacks { get; set; } = null!;
        public DbSet<Report> Reports { get; set; } = null!;
        public DbSet<Admin> Admins { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // IMPORTANT: Call base first for Identity tables

            // Rename Identity tables to avoid confusion with custom tables (optional)
            builder.Entity<IdentityUser>(entity =>
            {
                entity.ToTable("AspNetUsers");
            });
            builder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("AspNetRoles");
            });
            builder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AspNetUserRoles");
            });
            builder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AspNetUserClaims");
            });
            builder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AspNetUserLogins");
            });
            builder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AspNetRoleClaims");
            });
            builder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("AspNetUserTokens");
            });

            // 1. User - CustomerLoyalty (1-to-1)
            builder.Entity<CustomerLoyalty>()
                .HasOne(cl => cl.User)
                .WithOne(u => u.CustomerLoyalty)
                .HasForeignKey<CustomerLoyalty>(cl => cl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Employee - User (Many-to-1)
            builder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithMany(u => u.Employees)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. EmployeeSchedules - Employee
            builder.Entity<EmployeeSchedule>()
                .HasOne(es => es.Employee)
                .WithMany(e => e.Schedules)
                .HasForeignKey(es => es.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. Appointments - User & Employee
            builder.Entity<Appointment>()
                .HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Appointments)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. AppointmentServices (Junction)
            builder.Entity<AppointmentService>()
                .HasOne(aserv => aserv.Appointment)
                .WithMany(a => a.AppointmentServices)
                .HasForeignKey(aserv => aserv.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AppointmentService>()
                .HasOne(aserv => aserv.Service)
                .WithMany(s => s.AppointmentServices)
                .HasForeignKey(aserv => aserv.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            // 6. CustomerInteractions
            builder.Entity<CustomerInteraction>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CustomerInteractions)
                .HasForeignKey(ci => ci.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CustomerInteraction>()
                .HasOne(ci => ci.AgentEmployee)
                .WithMany(e => e.CustomerInteractions)
                .HasForeignKey(ci => ci.AgentEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 7. SupportTickets
            builder.Entity<SupportTicket>()
                .HasOne(st => st.User)
                .WithMany(u => u.SupportTickets)
                .HasForeignKey(st => st.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SupportTicket>()
                .HasOne(st => st.AssignedToEmployee)
                .WithMany(e => e.SupportTickets)
                .HasForeignKey(st => st.AssignedToEmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 8. CampaignTargets
            builder.Entity<CampaignTarget>()
                .HasOne(ct => ct.Campaign)
                .WithMany(c => c.CampaignTargets)
                .HasForeignKey(ct => ct.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CampaignTarget>()
                .HasOne(ct => ct.Segment)
                .WithMany(s => s.CampaignTargets)
                .HasForeignKey(ct => ct.SegmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // 9. Notifications
            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 10. CustomerFeedbacks
            builder.Entity<CustomerFeedback>()
                .HasOne(cf => cf.Appointment)
                .WithMany(a => a.Feedbacks)
                .HasForeignKey(cf => cf.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CustomerFeedback>()
                .HasOne(cf => cf.User)
                .WithMany(u => u.Feedbacks)
                .HasForeignKey(cf => cf.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Precision configurations for decimal columns
            builder.Entity<Employee>()
                .Property(e => e.CommissionRate)
                .HasPrecision(5, 2);

            builder.Entity<Service>()
                .Property(s => s.BasePrice)
                .HasPrecision(10, 2);

            builder.Entity<Appointment>()
                .Property(a => a.TotalPrice)
                .HasPrecision(10, 2);

            builder.Entity<AppointmentService>()
                .Property(aserv => aserv.PriceAtBooking)
                .HasPrecision(10, 2);

            builder.Entity<MarketingCampaign>()
                .Property(mc => mc.DiscountPercentage)
                .HasPrecision(5, 2);

            builder.Entity<MarketingCampaign>()
                .Property(mc => mc.Budget)
                .HasPrecision(10, 2);

            builder.Entity<MarketingCampaign>()
                .Property(mc => mc.RoiPercentage)
                .HasPrecision(10, 2);

            // Global Query Filters for Soft Deletes
            builder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            builder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Service>().HasQueryFilter(s => !s.IsDeleted);
            builder.Entity<Appointment>().HasQueryFilter(a => !a.IsDeleted);
        }

        // Method to call stored procedure
        public async Task<int> CheckAppointmentConflictAsync(int employeeId, DateTime appointmentDatetime, int durationMinutes, int? excludeAppointmentId = null)
        {
            var employeeIdParam = new SqlParameter("@employee_id", employeeId);
            var datetimeParam = new SqlParameter("@appointment_datetime", appointmentDatetime);
            var durationParam = new SqlParameter("@duration_minutes", durationMinutes);
            var excludeIdParam = new SqlParameter("@exclude_appointment_id", (object)excludeAppointmentId ?? DBNull.Value);

            var result = await Database.SqlQueryRaw<int>(
                "EXEC sp_CheckAppointmentConflict @employee_id, @appointment_datetime, @duration_minutes, @exclude_appointment_id",
                employeeIdParam, datetimeParam, durationParam, excludeIdParam
            ).ToListAsync();

            return result.FirstOrDefault();
        }
    }
}