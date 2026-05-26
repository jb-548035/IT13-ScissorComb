using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScissorCombApp.Data;
using ScissorCombApp.Models;
using System;
using System.Threading.Tasks;

namespace ScissorCombApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (user != null)
                    {
                        var roles = await _userManager.GetRolesAsync(user);
                        if (roles.Contains("Admin"))
                        {
                            // Update Admin last login
                            var adminRecord = await _context.Admins.FirstOrDefaultAsync(a => a.IdentityUserId == user.Id);
                            if (adminRecord != null)
                            {
                                adminRecord.LastLogin = DateTime.Now;
                                await _context.SaveChangesAsync();
                            }
                            return RedirectToAction("Index", "Admin");
                        }
                        else if (roles.Contains("Employee"))
                        {
                            return RedirectToAction("Index", "Admin"); // Redirect employees to admin dashboard as well (as they view/manage appointments)
                        }
                        else if (roles.Contains("Customer"))
                        {
                            // Update Customer last visit/active
                            var userRecord = await _context.AppUsers.FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);
                            if (userRecord != null)
                            {
                                userRecord.LastVisit = DateTime.Now;
                                await _context.SaveChangesAsync();
                            }
                            return RedirectToAction("Index", "Customer");
                        }
                    }

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // Verify email uniqueness in CRM Users
                var emailExists = await _context.AppUsers.AnyAsync(u => u.Email == model.Email);
                if (emailExists)
                {
                    ModelState.AddModelError(nameof(model.Email), "Email is already registered.");
                    return View(model);
                }

                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");

                    // Create CRM User Profile
                    var crmUser = new User
                    {
                        IdentityUserId = user.Id,
                        FirstName = model.FirstName,
                        MiddleName = model.MiddleName,
                        LastName = model.LastName,
                        ContactNum = model.ContactNum,
                        Email = model.Email,
                        BirthDate = model.BirthDate,
                        Status = "Active",
                        LoyaltyPoints = 0,
                        PreferredNotification = model.PreferredNotification,
                        CreatedAt = DateTime.Now
                    };
                    _context.AppUsers.Add(crmUser);
                    await _context.SaveChangesAsync();

                    // Create CRM Loyalty record
                    var loyalty = new CustomerLoyalty
                    {
                        UserId = crmUser.UserId,
                        TotalVisits = 0,
                        TotalPointsEarned = 0,
                        TotalPointsRedeemed = 0,
                        LoyaltyLevel = "Bronze",
                        LevelAchievedDate = DateTime.Now,
                        LastUpdated = DateTime.Now
                    };
                    _context.CustomerLoyalties.Add(loyalty);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Customer");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
