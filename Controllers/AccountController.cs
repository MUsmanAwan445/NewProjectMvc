using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyMvcProject.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq; 

namespace MyMvcProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 🔥 LOGIN SYSTEM 🔥
        // ==========================================
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("List", "WorkService"); 
                else
                    return RedirectToAction("Create", "WorkService");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            _context.Database.EnsureCreated();

            if (!await _context.Users.AnyAsync())
            {
                _context.Users.Add(new AppUser 
                { 
                    Username = "admin", 
                    Password = "123", 
                    FullName = "System Admin", 
                    Role = "Admin" 
                });
                await _context.SaveChangesAsync();
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter both username and password!";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                if (user.Username.ToLower() == "admin" && user.Role != "Admin")
                {
                    user.Role = "Admin";
                    await _context.SaveChangesAsync();
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username ?? ""),
                    new Claim("FullName", user.FullName ?? ""),
                    new Claim(ClaimTypes.Role, user.Role ?? "User")
                };

                var identity = new ClaimsIdentity(claims, "MyCookieAuth", ClaimTypes.Name, ClaimTypes.Role);
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                // 🔥 YAHAN ADMIN KO DIRECT LIST PAR BHEJ DIYA HAI 🔥
                if (user.Role == "Admin")
                    return RedirectToAction("List", "WorkService"); 
                else
                    return RedirectToAction("Create", "WorkService");
            }

            ViewBag.Error = "Invalid Username or Password!";
            return View();
        }

        // ==========================================
        // 🔥 SIGN UP (REGISTER) SYSTEM 🔥
        // ==========================================
        [HttpGet]
        public IActionResult Signup()
        {
            if (User?.Identity != null && User.Identity.IsAuthenticated && !User.IsInRole("Admin"))
            {
                return RedirectToAction("Create", "WorkService");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(string fullname, string username, string password)
        {
            _context.Database.EnsureCreated();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "All fields are required!";
                return View();
            }

            bool userExists = await _context.Users.AnyAsync(u => u.Username == username);
            if (userExists)
            {
                ViewBag.Error = "This Username is already taken. Please choose another!";
                return View();
            }

            var newUser = new AppUser
            {
                FullName = fullname,
                Username = username,
                Password = password,
                Role = "User" 
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            if (User?.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                TempData["SuccessMessage"] = "New User added successfully!";
                return RedirectToAction("UsersList", "Account");
            }

            TempData["SuccessMessage"] = "Account created successfully! You can now login.";
            return RedirectToAction("Login");
        }

        // ==========================================
        // 🔥 LOGOUT SYSTEM 🔥
        // ==========================================
        [HttpPost]
        [HttpGet] 
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "Account");
        }

        // ==========================================
        // 🔥 ADMIN PANEL - USERS LIST 🔥
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> UsersList()
        {
            if (User?.Identity == null || !User.Identity.IsAuthenticated || !User.IsInRole("Admin"))
            {
                return RedirectToAction("Login", "Account");
            }

            var allUsers = await _context.Users.ToListAsync();
            return View(allUsers);
        }

        // ==========================================
        // 🔥 ADMIN ACTIONS (View, Edit, Delete) 🔥
        // ==========================================
        
        [HttpGet]
        public async Task<IActionResult> ViewUser(int id) 
        { 
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user); 
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id) 
        { 
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AppUser model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction("UsersList");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteUser(int id) 
        { 
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user); 
        }

        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("UsersList");
        }
    }
}