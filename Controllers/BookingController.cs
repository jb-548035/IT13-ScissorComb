using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Data;
using ScissorCombApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ScissorCombApp.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public BookingController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Booking/Wizard
        [HttpGet]
        public IActionResult Wizard()
        {
            return View();
        }

        // API: GET: /Booking/GetServices
        [HttpGet]
        public async Task<IActionResult> GetServices()
        {
            var services = await _context.Services
                .Where(s => s.IsActive && !s.IsDeleted)
                .OrderBy(s => s.Category)
                .ToListAsync();
            return Json(services);
        }

        // API: GET: /Booking/GetBarbers
        [HttpGet]
        public async Task<IActionResult> GetBarbers()
        {
            var barbers = await _context.Employees
                .Include(e => e.User)
                .Where(e => e.Status == "Active" && !e.IsDeleted)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.Firstname,
                    e.Lastname,
                    e.Specialization,
                    FullName = e.Firstname + " " + e.Lastname
                })
                .ToListAsync();
            return Json(barbers);
        }

        // API: GET: /Booking/GetAvailableTimes?employeeId=5&date=2026-05-27&duration=30
        [HttpGet]
        public async Task<IActionResult> GetAvailableTimes(int employeeId, DateTime date, int duration)
        {
            var dateOnly = date.Date;

            // Get employee schedule for that day
            var schedule = await _context.EmployeeSchedules
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.WorkDate == dateOnly && s.Status == "Scheduled");

            if (schedule == null)
            {
                return Json(new List<string>()); // Not scheduled to work
            }

            // Get all existing non-cancelled appointments for this barber on this day
            var appointments = await _context.Appointments
                .Where(a => a.EmployeeId == employeeId && a.AppointmentDatetime.Date == dateOnly && a.Status != "Cancelled" && !a.IsDeleted)
                .ToListAsync();

            var availableSlots = new List<string>();
            var startTime = schedule.StartTime;
            var endTime = schedule.EndTime;

            // Increment in 30 minute chunks
            var currentSlot = startTime;
            while (currentSlot.Add(TimeSpan.FromMinutes(duration)) <= endTime)
            {
                var slotDateTime = dateOnly.Add(currentSlot);

                // Skip past times if booking for today
                if (slotDateTime <= DateTime.Now)
                {
                    currentSlot = currentSlot.Add(TimeSpan.FromMinutes(30));
                    continue;
                }

                // Check overlap
                var isOverlapping = appointments.Any(a =>
                {
                    var aStart = a.AppointmentDatetime;
                    var aEnd = aStart.AddMinutes(a.DurationMinutes);
                    var slotEnd = slotDateTime.AddMinutes(duration);

                    return (slotDateTime >= aStart && slotDateTime < aEnd) ||
                           (slotEnd > aStart && slotEnd <= aEnd) ||
                           (aStart >= slotDateTime && aStart < slotEnd);
                });

                if (!isOverlapping)
                {
                    availableSlots.Add(slotDateTime.ToString("hh:mm tt"));
                }

                currentSlot = currentSlot.Add(TimeSpan.FromMinutes(30));
            }

            return Json(availableSlots);
        }

        // POST: /Booking/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int serviceId, int employeeId, DateTime bookingDateTime, string? remarks)
        {
            // Resolve CRM User from Identity User
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null)
            {
                return Json(new { success = false, message = "Customer CRM profile not found." });
            }

            var service = await _context.Services.FindAsync(serviceId);
            if (service == null || !service.IsActive || service.IsDeleted)
            {
                return Json(new { success = false, message = "Invalid service selected." });
            }

            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null || employee.Status != "Active" || employee.IsDeleted)
            {
                return Json(new { success = false, message = "Selected barber is unavailable." });
            }

            // Verify if schedule exists
            var schedule = await _context.EmployeeSchedules
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId && s.WorkDate == bookingDateTime.Date && s.Status == "Scheduled");
            if (schedule == null)
            {
                return Json(new { success = false, message = "Barber is not scheduled to work on this day." });
            }

            // Check if within working hours
            var timeOfDay = bookingDateTime.TimeOfDay;
            if (timeOfDay < schedule.StartTime || timeOfDay.Add(TimeSpan.FromMinutes(service.DefaultDurationMinutes)) > schedule.EndTime)
            {
                return Json(new { success = false, message = "Selected time is outside barber working hours." });
            }

            // Double booking prevention using Stored Procedure
            var conflictCount = await _context.CheckAppointmentConflictAsync(employeeId, bookingDateTime, service.DefaultDurationMinutes);
            if (conflictCount > 0)
            {
                return Json(new { success = false, message = "This slot is no longer available. Please select another time." });
            }

            // Create Appointment
            var appointment = new Appointment
            {
                UserId = crmUser.UserId,
                EmployeeId = employeeId,
                AppointmentDatetime = bookingDateTime,
                DurationMinutes = service.DefaultDurationMinutes,
                Status = "Pending",
                TotalPrice = service.BasePrice,
                CreatedAt = DateTime.Now
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Create AppointmentService junction record
            var appService = new AppointmentService
            {
                AppointmentId = appointment.AppointmentId,
                ServiceId = serviceId,
                PriceAtBooking = service.BasePrice,
                Remarks = remarks
            };
            _context.AppointmentServices.Add(appService);

            // Add Loyalty Points (1 point per dollar spent)
            int pointsEarned = (int)Math.Floor(service.BasePrice);
            crmUser.LoyaltyPoints += pointsEarned;

            // Create a notification record for appointment creation
            var notification = new Notification
            {
                UserId = crmUser.UserId,
                Message = $"Your appointment for {service.ServiceName} on {bookingDateTime:MMM dd, yyyy} at {bookingDateTime:hh:mm tt} has been booked and is pending confirmation.",
                Type = "Appointment",
                Channel = crmUser.PreferredNotification == "Both" ? "SMS" : crmUser.PreferredNotification,
                Status = "Pending",
                ScheduledFor = DateTime.Now,
                SentAt = DateTime.Now
            };
            _context.Notifications.Add(notification);

            // Update CRM loyalty history tracker
            var loyaltyRecord = await _context.CustomerLoyalties.FirstOrDefaultAsync(l => l.UserId == crmUser.UserId);
            if (loyaltyRecord != null)
            {
                loyaltyRecord.TotalPointsEarned += pointsEarned;
                loyaltyRecord.LastUpdated = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Appointment booked successfully!", appointmentId = appointment.AppointmentId });
        }
    }
}
