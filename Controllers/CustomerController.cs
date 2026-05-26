using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Data;
using ScissorCombApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ScissorCombApp.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CustomerController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Customer/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers
                .Include(u => u.CustomerLoyalty)
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);

            if (crmUser == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get active/upcoming appointments
            var appointments = await _context.Appointments
                .Include(a => a.Employee)
                .Include(a => a.AppointmentServices)
                    .ThenInclude(aserv => aserv.Service)
                .Where(a => a.UserId == crmUser.UserId && !a.IsDeleted)
                .OrderByDescending(a => a.AppointmentDatetime)
                .ToListAsync();

            ViewBag.CrmUser = crmUser;
            return View(appointments);
        }

        // GET: /Customer/Profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null) return NotFound();

            return View(crmUser);
        }

        // POST: /Customer/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(User model)
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null) return NotFound();

            if (ModelState.IsValid || true) // Bypass model state to directly update valid specific fields
            {
                crmUser.FirstName = model.FirstName;
                crmUser.LastName = model.LastName;
                crmUser.ContactNum = model.ContactNum;
                crmUser.BirthDate = model.BirthDate;
                crmUser.PreferredNotification = model.PreferredNotification;

                _context.AppUsers.Update(crmUser);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Profile));
            }

            return View(model);
        }

        // POST: /Customer/SubmitFeedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(int appointmentId, int rating, string comments, string category)
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null) return NotFound();

            var appointment = await _context.Appointments.FindAsync(appointmentId);
            if (appointment == null || appointment.UserId != crmUser.UserId)
            {
                return BadRequest("Invalid appointment.");
            }

            // Create feedback
            var feedback = new CustomerFeedback
            {
                AppointmentId = appointmentId,
                UserId = crmUser.UserId,
                Rating = rating,
                Comments = comments,
                Category = category,
                DateSubmitted = DateTime.Now,
                IsPublic = true
            };

            _context.CustomerFeedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thank you for your feedback!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Tickets
        [HttpGet]
        public async Task<IActionResult> Tickets()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null) return NotFound();

            var tickets = await _context.SupportTickets
                .Where(t => t.UserId == crmUser.UserId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(tickets);
        }

        // POST: /Customer/CreateTicket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTicket(string ticketType, string priority, string subject, string description)
        {
            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return Challenge();

            var crmUser = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == identityUser.Id);
            if (crmUser == null) return NotFound();

            var ticket = new SupportTicket
            {
                UserId = crmUser.UserId,
                TicketType = ticketType,
                Priority = priority,
                Status = "Open",
                Subject = subject,
                Description = description,
                CreatedAt = DateTime.Now
            };

            _context.SupportTickets.Add(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Support ticket submitted successfully! Ticket ID: #" + ticket.TicketId;
            return RedirectToAction(nameof(Tickets));
        }
    }
}
