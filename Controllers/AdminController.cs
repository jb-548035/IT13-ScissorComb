using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Data;
using ScissorCombApp.Models;
using ScissorCombApp.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace ScissorCombApp.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Index (Dashboard)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var last30Days = today.AddDays(-30);

            // ========== METRICS ==========
            int totalAppointments = await _context.Appointments.CountAsync(a => !a.IsDeleted);
            int newCustomers = await _context.AppUsers.CountAsync(u => u.CreatedAt >= last30Days && !u.IsDeleted);

            double avgRating = await _context.CustomerFeedbacks.AnyAsync()
                ? await _context.CustomerFeedbacks.AverageAsync(f => (double)f.Rating)
                : 4.8;

            // Revenue Metrics
            var completedAppointments = await _context.Appointments
                .Where(a => a.Status == "Completed" && !a.IsDeleted)
                .ToListAsync();

            decimal totalRevenue = completedAppointments.Sum(a => a.TotalPrice);
            decimal monthlyRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= startOfMonth)
                .Sum(a => a.TotalPrice);
            decimal weeklyRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= startOfWeek)
                .Sum(a => a.TotalPrice);

            // Growth rate
            var last30DaysRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= last30Days)
                .Sum(a => a.TotalPrice);
            var previous30DaysRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= last30Days.AddDays(-30) && a.AppointmentDatetime < last30Days)
                .Sum(a => a.TotalPrice);

            decimal growthRate = previous30DaysRevenue > 0
                ? ((last30DaysRevenue - previous30DaysRevenue) / previous30DaysRevenue) * 100
                : 0;

            // ========== CHART DATA ==========
            var dailyRevenue = new List<ChartData>();
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var dailyTotal = completedAppointments
                    .Where(a => a.AppointmentDatetime.Date == date)
                    .Sum(a => a.TotalPrice);

                dailyRevenue.Add(new ChartData
                {
                    Label = date.ToString("MMM dd"),
                    Value = (double)dailyTotal
                });
            }

            var serviceStats = await _context.AppointmentServices
                .Include(aps => aps.Service)
                .GroupBy(aps => aps.Service.ServiceName)
                .Select(g => new ChartData
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(c => c.Value)
                .Take(5)
                .ToListAsync();

            var employeeStats = await _context.Appointments
                .Include(a => a.Employee)
                .Where(a => a.Status == "Completed" && !a.IsDeleted)
                .GroupBy(a => new { a.Employee.EmployeeId, a.Employee.Firstname, a.Employee.Lastname })
                .Select(g => new ChartData
                {
                    Label = g.Key.Firstname + " " + g.Key.Lastname,
                    Value = g.Count()
                })
                .OrderByDescending(c => c.Value)
                .Take(5)
                .ToListAsync();

            var weeklyTrends = new List<ChartData>();
            for (int i = 3; i >= 0; i--)
            {
                var weekStart = today.AddDays(-(i * 7 + (int)today.DayOfWeek));
                var weekEnd = weekStart.AddDays(6);
                var weekCount = await _context.Appointments
                    .CountAsync(a => a.AppointmentDatetime.Date >= weekStart.Date
                        && a.AppointmentDatetime.Date <= weekEnd.Date
                        && !a.IsDeleted);

                weeklyTrends.Add(new ChartData
                {
                    Label = $"Week {4 - i}",
                    Value = weekCount
                });
            }

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.WeeklyRevenue = weeklyRevenue;
            ViewBag.TotalAppointments = totalAppointments;
            ViewBag.NewCustomers = newCustomers;
            ViewBag.AvgRating = avgRating.ToString("F1") + "/5";
            ViewBag.GrowthRate = growthRate.ToString("F1");
            ViewBag.GrowthDirection = growthRate >= 0 ? "up" : "down";
            ViewBag.DailyRevenue = dailyRevenue;
            ViewBag.ServiceStats = serviceStats;
            ViewBag.EmployeeStats = employeeStats;
            ViewBag.WeeklyTrends = weeklyTrends;

            // Get recent appointments
            var recentAppointments = await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Employee)
                .Include(a => a.AppointmentServices)
                    .ThenInclude(aserv => aserv.Service)
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.AppointmentDatetime)
                .Take(10)
                .ToListAsync();

            return View(recentAppointments);
        }

        // POST: /Admin/UpdateAppointmentStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointmentStatus(int appointmentId, string status, string? cancellationReason)
        {
            var appointment = await _context.Appointments
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

            if (appointment == null) return NotFound();

            appointment.Status = status;
            if (status == "Cancelled")
            {
                appointment.CancellationReason = cancellationReason ?? "Cancelled by shop management.";
            }

            if (status == "Completed")
            {
                appointment.User.LastVisit = DateTime.Now;

                var loyalty = await _context.CustomerLoyalties.FirstOrDefaultAsync(l => l.UserId == appointment.UserId);
                if (loyalty != null)
                {
                    loyalty.TotalVisits += 1;

                    if (loyalty.TotalVisits >= 15) loyalty.LoyaltyLevel = "Platinum";
                    else if (loyalty.TotalVisits >= 10) loyalty.LoyaltyLevel = "Gold";
                    else if (loyalty.TotalVisits >= 5) loyalty.LoyaltyLevel = "Silver";
                    else loyalty.LoyaltyLevel = "Bronze";

                    loyalty.LastUpdated = DateTime.Now;
                }
            }

            var notification = new Notification
            {
                UserId = appointment.UserId,
                Message = $"Your appointment on {appointment.AppointmentDatetime:MMM dd, yyyy} has been updated to status: {status}.",
                Type = "Appointment",
                Channel = appointment.User.PreferredNotification == "Both" ? "SMS" : appointment.User.PreferredNotification,
                Status = "Pending",
                ScheduledFor = DateTime.Now,
                SentAt = DateTime.Now
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Appointment status updated to " + status;
            return RedirectToAction(nameof(Index));
        }

        // ========== APPOINTMENTS MANAGEMENT ==========
        [HttpGet]
        public async Task<IActionResult> Appointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.User)
                .Include(a => a.Employee)
                .Include(a => a.AppointmentServices)
                    .ThenInclude(aserv => aserv.Service)
                .Where(a => !a.IsDeleted)
                .OrderByDescending(a => a.AppointmentDatetime)
                .ToListAsync();

            ViewBag.Services = await _context.Services.Where(s => s.IsActive && !s.IsDeleted).ToListAsync();
            ViewBag.Employees = await _context.Employees.Where(e => e.Status == "Active" && !e.IsDeleted).ToListAsync();
            ViewBag.Customers = await _context.AppUsers.Where(u => u.Status == "Active" && !u.IsDeleted).ToListAsync();

            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWalkIn(int userId, int serviceId, int employeeId, DateTime bookingDateTime, string? remarks)
        {
            var service = await _context.Services.FindAsync(serviceId);
            if (service == null) return BadRequest("Service invalid.");

            int conflicts = await _context.CheckAppointmentConflictAsync(employeeId, bookingDateTime, service.DefaultDurationMinutes);
            if (conflicts > 0)
            {
                TempData["ErrorMessage"] = "Booking conflict detected! Barber is already booked at that time.";
                return RedirectToAction(nameof(Appointments));
            }

            var app = new Appointment
            {
                UserId = userId,
                EmployeeId = employeeId,
                AppointmentDatetime = bookingDateTime,
                DurationMinutes = service.DefaultDurationMinutes,
                Status = "Confirmed",
                TotalPrice = service.BasePrice,
                CreatedAt = DateTime.Now
            };
            _context.Appointments.Add(app);
            await _context.SaveChangesAsync();

            var appServ = new AppointmentService
            {
                AppointmentId = app.AppointmentId,
                ServiceId = serviceId,
                PriceAtBooking = service.BasePrice,
                Remarks = remarks
            };
            _context.AppointmentServices.Add(appServ);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Walk-in appointment created successfully!";
            return RedirectToAction(nameof(Appointments));
        }

        // ========== CUSTOMERS ==========
        [HttpGet]
        public async Task<IActionResult> Customers()
        {
            var customers = await _context.AppUsers
                .Include(u => u.CustomerLoyalty)
                .Where(u => !u.IsDeleted)
                .ToListAsync();
            return View(customers);
        }

        [HttpGet]
        public async Task<IActionResult> CustomerDetail(int id)
        {
            var customer = await _context.AppUsers
                .Include(u => u.CustomerLoyalty)
                .Include(u => u.Appointments)
                    .ThenInclude(a => a.Employee)
                .Include(u => u.Appointments)
                    .ThenInclude(a => a.AppointmentServices)
                        .ThenInclude(aserv => aserv.Service)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateClientProfile(int userId, string? styleFormula, string? preferenceNotes, string status, int loyaltyPoints)
        {
            var customer = await _context.AppUsers.FindAsync(userId);
            if (customer == null) return NotFound();

            customer.StyleFormula = styleFormula;
            customer.PreferenceNotes = preferenceNotes;
            customer.Status = status;
            customer.LoyaltyPoints = loyaltyPoints;

            _context.AppUsers.Update(customer);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Client profile updated successfully!";
            return RedirectToAction(nameof(CustomerDetail), new { id = userId });
        }

        // ========== EMPLOYEES ==========
        [HttpGet]
        public async Task<IActionResult> Employees()
        {
            var employees = await _context.Employees
                .Include(e => e.User)
                .Where(e => !e.IsDeleted)
                .ToListAsync();
            return View(employees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateEmployeeStatus(int employeeId, string status, string? specialization, decimal commissionRate)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null) return NotFound();

            employee.Status = status;
            employee.Specialization = specialization;
            employee.CommissionRate = commissionRate;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Barber profile updated successfully.";
            return RedirectToAction(nameof(Employees));
        }

        [HttpGet]
        public async Task<IActionResult> Schedules(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Schedules)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSchedule(int employeeId, DateTime workDate, TimeSpan startTime, TimeSpan endTime, string shiftType)
        {
            var schedule = new EmployeeSchedule
            {
                EmployeeId = employeeId,
                WorkDate = workDate.Date,
                StartTime = startTime,
                EndTime = endTime,
                ShiftType = shiftType,
                Status = "Scheduled"
            };

            _context.EmployeeSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Schedule added successfully!";
            return RedirectToAction(nameof(Schedules), new { id = employeeId });
        }

        // ========== SERVICES ==========
        [HttpGet]
        public async Task<IActionResult> Services()
        {
            var services = await _context.Services
                .Where(s => !s.IsDeleted)
                .ToListAsync();
            return View(services);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveService(Service model)
        {
            if (model.ServiceId == 0)
            {
                _context.Services.Add(model);
            }
            else
            {
                var existing = await _context.Services.FindAsync(model.ServiceId);
                if (existing != null)
                {
                    existing.ServiceName = model.ServiceName;
                    existing.BasePrice = model.BasePrice;
                    existing.DefaultDurationMinutes = model.DefaultDurationMinutes;
                    existing.Category = model.Category;
                    existing.IsActive = model.IsActive;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Service details saved successfully.";
            return RedirectToAction(nameof(Services));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                service.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
            TempData["SuccessMessage"] = "Service soft-deleted successfully.";
            return RedirectToAction(nameof(Services));
        }

        // ========== SUPPORT TICKETS ==========
        [HttpGet]
        public async Task<IActionResult> Tickets()
        {
            var tickets = await _context.SupportTickets
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(tickets);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveTicket(int ticketId, string resolutionNotes)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket == null) return NotFound();

            ticket.Status = "Resolved";
            ticket.ResolutionNotes = resolutionNotes;
            ticket.ResolvedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Ticket resolved and customer notified.";
            return RedirectToAction(nameof(Tickets));
        }

        // ========== REPORTS & ANALYTICS ==========

        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var last30Days = today.AddDays(-30);

            // Revenue Metrics
            var completedAppointments = await _context.Appointments
                .Where(a => a.Status == "Completed" && !a.IsDeleted)
                .ToListAsync();

            decimal totalRevenue = completedAppointments.Sum(a => a.TotalPrice);
            decimal monthlyRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= startOfMonth)
                .Sum(a => a.TotalPrice);

            decimal averageAppointmentValue = totalRevenue > 0 && completedAppointments.Count > 0
                ? totalRevenue / completedAppointments.Count
                : 0;

            // Customer Metrics
            int totalCustomers = await _context.AppUsers.CountAsync(u => !u.IsDeleted);
            int activeCustomers = await _context.AppUsers.CountAsync(u => u.Status == "Active" && !u.IsDeleted);
            int newCustomersThisMonth = await _context.AppUsers.CountAsync(u => u.CreatedAt >= startOfMonth && !u.IsDeleted);

            decimal customerRetentionRate = totalCustomers > 0
                ? (decimal)activeCustomers / totalCustomers * 100
                : 0;

            // Appointment Metrics
            int totalAppointments = await _context.Appointments.CountAsync(a => !a.IsDeleted);
            int completedAppointmentsCount = completedAppointments.Count;
            int cancelledAppointments = await _context.Appointments.CountAsync(a => a.Status == "Cancelled" && !a.IsDeleted);

            decimal completionRate = totalAppointments > 0
                ? (decimal)completedAppointmentsCount / totalAppointments * 100
                : 0;

            // Growth Rate
            var previous30DaysRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= last30Days.AddDays(-30) && a.AppointmentDatetime < last30Days)
                .Sum(a => a.TotalPrice);
            var last30DaysRevenue = completedAppointments
                .Where(a => a.AppointmentDatetime >= last30Days)
                .Sum(a => a.TotalPrice);

            decimal growthRate = previous30DaysRevenue > 0
                ? ((last30DaysRevenue - previous30DaysRevenue) / previous30DaysRevenue) * 100
                : 0;

            // Rating
            double avgRating = await _context.CustomerFeedbacks.AnyAsync()
                ? await _context.CustomerFeedbacks.AverageAsync(f => (double)f.Rating)
                : 4.8;

            // ========== CHART DATA ==========
            // Daily Revenue Chart (last 7 days)
            var dailyRevenue = new List<ChartData>();
            for (int i = 6; i >= 0; i--)
            {
                var date = today.AddDays(-i);
                var dailyTotal = completedAppointments
                    .Where(a => a.AppointmentDatetime.Date == date)
                    .Sum(a => a.TotalPrice);

                dailyRevenue.Add(new ChartData
                {
                    Label = date.ToString("MMM dd"),
                    Value = (double)dailyTotal
                });
            }

            // Service Popularity Chart
            var serviceStats = await _context.AppointmentServices
                .Include(aps => aps.Service)
                .GroupBy(aps => aps.Service.ServiceName)
                .Select(g => new ChartData
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(c => c.Value)
                .Take(5)
                .ToListAsync();

            // Employee Performance Chart
            var employeeStats = await _context.Appointments
                .Include(a => a.Employee)
                .Where(a => a.Status == "Completed" && !a.IsDeleted)
                .GroupBy(a => new { a.Employee.EmployeeId, a.Employee.Firstname, a.Employee.Lastname })
                .Select(g => new ChartData
                {
                    Label = g.Key.Firstname + " " + g.Key.Lastname,
                    Value = g.Count()
                })
                .OrderByDescending(c => c.Value)
                .Take(5)
                .ToListAsync();

            // Monthly Revenue Trends (last 6 months)
            var monthlyTrends = new List<ChartData>();
            for (int i = 5; i >= 0; i--)
            {
                var monthDate = today.AddMonths(-i);
                var monthStart = new DateTime(monthDate.Year, monthDate.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                var monthlyTotal = completedAppointments
                    .Where(a => a.AppointmentDatetime.Date >= monthStart && a.AppointmentDatetime.Date <= monthEnd)
                    .Sum(a => a.TotalPrice);

                monthlyTrends.Add(new ChartData
                {
                    Label = monthStart.ToString("MMM yyyy"),
                    Value = (double)monthlyTotal
                });
            }

            // Pass all data to ViewBag
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.AverageAppointmentValue = averageAppointmentValue;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.ActiveCustomers = activeCustomers;
            ViewBag.NewCustomersThisMonth = newCustomersThisMonth;
            ViewBag.CustomerRetentionRate = customerRetentionRate;
            ViewBag.TotalAppointments = totalAppointments;
            ViewBag.CompletedAppointments = completedAppointmentsCount;
            ViewBag.CancelledAppointments = cancelledAppointments;
            ViewBag.CompletionRate = completionRate;
            ViewBag.GrowthRate = growthRate;
            ViewBag.GrowthDirection = growthRate >= 0 ? "up" : "down";
            ViewBag.AvgRating = avgRating;

            ViewBag.DailyRevenue = dailyRevenue;
            ViewBag.ServiceStats = serviceStats;
            ViewBag.EmployeeStats = employeeStats;
            ViewBag.MonthlyTrends = monthlyTrends;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetReportData(DateTime startDate, DateTime endDate, string reportType)
        {
            var data = new ReportDataViewModel();

            switch (reportType)
            {
                case "Revenue":
                    var appointments = await _context.Appointments
                        .Include(a => a.User)
                        .Include(a => a.Employee)
                        .Include(a => a.AppointmentServices)
                            .ThenInclude(aps => aps.Service)
                        .Where(a => a.AppointmentDatetime.Date >= startDate.Date
                            && a.AppointmentDatetime.Date <= endDate.Date
                            && a.Status == "Completed"
                            && !a.IsDeleted)
                        .ToListAsync();

                    data.RevenueReport = appointments.Select(a => new RevenueReportItem
                    {
                        Date = a.AppointmentDatetime,
                        CustomerName = a.User?.FullName ?? "Unknown",
                        BarberName = a.Employee?.FullName ?? "Unknown",
                        ServiceName = a.AppointmentServices.FirstOrDefault()?.Service?.ServiceName ?? "Custom",
                        Amount = a.TotalPrice,
                        Status = a.Status
                    }).ToList();
                    data.TotalRevenue = data.RevenueReport.Sum(r => r.Amount);
                    break;

                case "CustomerRetention":
                    var customers = await _context.AppUsers
                        .Include(u => u.CustomerLoyalty)
                        .Include(u => u.Appointments)
                        .Where(u => !u.IsDeleted)
                        .ToListAsync();

                    data.CustomerRetentionReport = customers.Select(c => new CustomerRetentionReportItem
                    {
                        CustomerName = c.FullName,
                        Email = c.Email,
                        TotalVisits = c.CustomerLoyalty?.TotalVisits ?? 0,
                        LoyaltyLevel = c.CustomerLoyalty?.LoyaltyLevel ?? "Bronze",
                        LoyaltyPoints = c.LoyaltyPoints,
                        LastVisit = c.LastVisit,
                        TotalSpent = c.Appointments.Where(a => a.Status == "Completed").Sum(a => a.TotalPrice),
                        Status = c.Status
                    }).OrderByDescending(c => c.TotalSpent).ToList();
                    break;

                case "EmployeePerformance":
                    var employees = await _context.Employees
                        .Include(e => e.User)
                        .Include(e => e.Appointments)
                            .ThenInclude(a => a.Feedbacks)
                        .Where(e => !e.IsDeleted)
                        .ToListAsync();

                    data.EmployeePerformanceReport = employees.Select(e => new EmployeePerformanceReportItem
                    {
                        EmployeeName = e.FullName,
                        TotalAppointments = e.Appointments.Count(a => a.Status == "Completed" && a.AppointmentDatetime.Date >= startDate.Date && a.AppointmentDatetime.Date <= endDate.Date),
                        TotalRevenue = e.Appointments
                            .Where(a => a.Status == "Completed" && a.AppointmentDatetime.Date >= startDate.Date && a.AppointmentDatetime.Date <= endDate.Date)
                            .Sum(a => a.TotalPrice),
                        CommissionEarned = e.Appointments
                            .Where(a => a.Status == "Completed" && a.AppointmentDatetime.Date >= startDate.Date && a.AppointmentDatetime.Date <= endDate.Date)
                            .Sum(a => a.TotalPrice * (e.CommissionRate / 100)),
                        Specialization = e.Specialization ?? "General",
                        AvgRating = e.Appointments
                            .Where(a => a.Status == "Completed")
                            .SelectMany(a => a.Feedbacks)
                            .DefaultIfEmpty()
                            .Average(f => f != null ? (double?)f.Rating : null) ?? 0
                    }).OrderByDescending(e => e.TotalRevenue).ToList();
                    break;

                case "ServicePopularity":
                    var services = await _context.AppointmentServices
                        .Include(aps => aps.Service)
                        .Include(aps => aps.Appointment)
                        .Where(aps => aps.Appointment.AppointmentDatetime.Date >= startDate.Date
                            && aps.Appointment.AppointmentDatetime.Date <= endDate.Date
                            && aps.Appointment.Status == "Completed")
                        .GroupBy(aps => aps.Service.ServiceName)
                        .Select(g => new ServicePopularityReportItem
                        {
                            ServiceName = g.Key,
                            TimesBooked = g.Count(),
                            TotalRevenue = g.Sum(aps => aps.PriceAtBooking),
                            Category = g.FirstOrDefault().Service.Category
                        })
                        .OrderByDescending(s => s.TimesBooked)
                        .ToListAsync();
                    data.ServicePopularityReport = services;
                    break;
            }

            return Json(data);
        }

        // ========== CSV EXPORT ==========
        [HttpPost]
        public async Task<IActionResult> ExportToCSV(DateTime startDate, DateTime endDate, string reportType)
        {
            var data = await GetReportDataForExport(startDate, endDate, reportType);

            var csv = ConvertToCsv(data, reportType);

            if (string.IsNullOrWhiteSpace(csv))
            {
                csv = "No data available.";
            }

            var bytes = Encoding.UTF8.GetBytes(csv);

            var fileName = $"{reportType}_Report_{DateTime.Now:yyyyMMddHHmmss}.csv";

            return File(bytes, "text/csv", fileName);
        }

        [HttpPost]
        public async Task<IActionResult> ExportToPDF(DateTime startDate, DateTime endDate, string reportType)
        {
            var data = await GetReportDataForExport(startDate, endDate, reportType);

            var reportContent = ConvertToCsv(data, reportType);

            if (string.IsNullOrWhiteSpace(reportContent))
            {
                reportContent = "No data available.";
            }

            var pdfContent = new StringBuilder();

            pdfContent.AppendLine("SCISSOR & COMB BARBERSHOP");
            pdfContent.AppendLine("REPORT");
            pdfContent.AppendLine("--------------------------------------");
            pdfContent.AppendLine($"Report Type: {reportType}");
            pdfContent.AppendLine($"Date Generated: {DateTime.Now}");
            pdfContent.AppendLine("--------------------------------------");
            pdfContent.AppendLine();
            pdfContent.AppendLine(reportContent);

            var bytes = Encoding.UTF8.GetBytes(pdfContent.ToString());

            return File(
                bytes,
                "application/octet-stream",
                $"{reportType}_Report.txt"
            );
        }
        private string ConvertToCsv(object data, string reportType)
        {
            var sb = new StringBuilder();

            switch (reportType)
            {
                case "Revenue":

                    var revenueData = data as IEnumerable<dynamic>;

                    sb.AppendLine("Date,Customer,Barber,Service,Amount,Status");

                    foreach (var item in revenueData)
                    {
                        sb.AppendLine(
                            $"{item.Date}," +
                            $"{item.Customer}," +
                            $"{item.Barber}," +
                            $"{item.Service}," +
                            $"{item.Amount}," +
                            $"{item.Status}"
                        );
                    }

                    break;

                case "CustomerRetention":

                    var customerData = data as IEnumerable<dynamic>;

                    sb.AppendLine("Customer,Email,Phone,TotalVisits,LoyaltyLevel,LoyaltyPoints,LastVisit,Status");

                    foreach (var item in customerData)
                    {
                        sb.AppendLine(
                            $"{item.Customer}," +
                            $"{item.Email}," +
                            $"{item.Phone}," +
                            $"{item.TotalVisits}," +
                            $"{item.LoyaltyLevel}," +
                            $"{item.LoyaltyPoints}," +
                            $"{item.LastVisit}," +
                            $"{item.Status}"
                        );
                    }

                    break;

                case "EmployeePerformance":

                    var employeeData = data as IEnumerable<dynamic>;

                    sb.AppendLine("Employee,Revenue,Appointments,Commission");

                    foreach (var item in employeeData)
                    {
                        sb.AppendLine(
                            $"{item.Employee}," +
                            $"{item.Revenue}," +
                            $"{item.Appointments}," +
                            $"{item.Commission}"
                        );
                    }

                    break;

                case "ServicePopularity":

                    var serviceData = data as IEnumerable<dynamic>;

                    sb.AppendLine("Service,Bookings,Revenue");

                    foreach (var item in serviceData)
                    {
                        sb.AppendLine(
                            $"{item.Service}," +
                            $"{item.Bookings}," +
                            $"{item.Revenue}"
                        );
                    }

                    break;
            }

            return sb.ToString();
        }

        private async Task<object> GetReportDataForExport(DateTime startDate, DateTime endDate, string reportType)
        {
            switch (reportType)
            {
                case "Revenue":
                    return await _context.Appointments
                        .Include(a => a.User)
                        .Include(a => a.Employee)
                        .Where(a => a.AppointmentDatetime.Date >= startDate.Date
                            && a.AppointmentDatetime.Date <= endDate.Date
                            && a.Status == "Completed"
                            && !a.IsDeleted)
                        .Select(a => new
                        {
                            Date = a.AppointmentDatetime.ToString("yyyy-MM-dd"),
                            Customer = a.User != null ? a.User.FullName : "Unknown",
                            Barber = a.Employee != null ? a.Employee.FullName : "Unknown",
                            Service = a.AppointmentServices.FirstOrDefault() != null && a.AppointmentServices.FirstOrDefault().Service != null
                                ? a.AppointmentServices.FirstOrDefault().Service.ServiceName : "Custom",
                            Amount = a.TotalPrice,
                            Status = a.Status
                        })
                        .ToListAsync();

                case "CustomerRetention":
                    return await _context.AppUsers
                        .Include(u => u.CustomerLoyalty)
                        .Where(u => !u.IsDeleted)   
                        .Select(u => new
                        {
                            Customer = u.FullName,
                            Email = u.Email,
                            Phone = u.ContactNum,
                            TotalVisits = u.CustomerLoyalty != null ? u.CustomerLoyalty.TotalVisits : 0,
                            LoyaltyLevel = u.CustomerLoyalty != null ? u.CustomerLoyalty.LoyaltyLevel : "Bronze",
                            LoyaltyPoints = u.LoyaltyPoints,
                            LastVisit = u.LastVisit,
                            Status = u.Status
                        })
                        .ToListAsync();

                default:
                    return new List<object>();
            }
        }
    }
}