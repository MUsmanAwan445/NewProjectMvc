using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcProject.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MyMvcProject.Controllers
{
    // 🔥 IS LINE KA MATLAB HAI BINA LOGIN ENTRY BAND HAI 🔥
    [Authorize] 
    public class WorkServiceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public WorkServiceController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        private async Task SaveNewDesignationsAutomatically(WorkServiceFormViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Designation) && !await _context.Designations.AnyAsync(d => d.Name == model.Designation))
            {
                _context.Designations.Add(new Designation { Name = model.Designation });
                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrWhiteSpace(model.ExecutionOfficerDesignation) && !await _context.Designations.AnyAsync(d => d.Name == model.ExecutionOfficerDesignation))
            {
                _context.Designations.Add(new Designation { Name = model.ExecutionOfficerDesignation });
                await _context.SaveChangesAsync();
            }

            if (model.DeployedStaffMembers != null)
            {
                foreach (var staff in model.DeployedStaffMembers)
                {
                    if (!string.IsNullOrWhiteSpace(staff.StaffDesignation) && !await _context.Designations.AnyAsync(d => d.Name == staff.StaffDesignation))
                    {
                        _context.Designations.Add(new Designation { Name = staff.StaffDesignation });
                        await _context.SaveChangesAsync();
                    }
                }
            }
        }

        public async Task<IActionResult> List()
        {
            _context.Database.EnsureCreated();
            var query = _context.WorkServiceForms.Include(f => f.DeployedStaffMembers).AsQueryable();

            // 🔥 RBAC: Agar Admin NAHI hai, toh sirf uske apne banaye hue forms dikhao 🔥
            if (!User.IsInRole("Admin"))
            {
                query = query.Where(f => f.CreatorUsername == User.Identity.Name);
            }

            var records = await query.ToListAsync();
            return View(records);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name");
            return View(new WorkServiceFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkServiceFormViewModel model)
        {
            ModelState.Remove("Id");
            ModelState.Remove("EstimatedCost");
            ModelState.Remove("ProfileImage");

            if (ModelState.IsValid)
            {
                _context.Database.EnsureCreated();
                
                await SaveNewDesignationsAutomatically(model);
                
                // 🔥 RBAC: Form save karte waqt User ka naam save kar lo 🔥
                model.CreatorUsername = User.Identity.Name;

                if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfileImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ProfileImage.CopyToAsync(fileStream);
                    }
                    model.ProfilePicPath = "/Images/" + uniqueFileName;
                }

                _context.WorkServiceForms.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Form Data & Team Saved Successfully!";
                return RedirectToAction(nameof(List));
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", model.Designation);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.WorkServiceForms
                .Include(m => m.DeployedStaffMembers)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (record == null) return NotFound();

            // 🔥 RBAC: Security Check - Agar form kisi aur ka hai toh error dikhao 🔥
            if (!User.IsInRole("Admin") && record.CreatorUsername != User.Identity.Name)
            {
                TempData["ErrorMessage"] = "Access Denied! You can only edit your own forms.";
                return RedirectToAction(nameof(List));
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", record.Designation);
            return View("Create", record);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkServiceFormViewModel model)
        {
            if (id != model.Id) return NotFound();

            ModelState.Remove("Id");
            ModelState.Remove("EstimatedCost");
            ModelState.Remove("ProfileImage");

            if (ModelState.IsValid)
            {
                try
                {
                    await SaveNewDesignationsAutomatically(model);

                    var existingRecord = await _context.WorkServiceForms
                        .Include(x => x.DeployedStaffMembers)
                        .FirstOrDefaultAsync(x => x.Id == id);

                    if (existingRecord == null) return NotFound();

                    // 🔥 RBAC: Security Check on POST 🔥
                    if (!User.IsInRole("Admin") && existingRecord.CreatorUsername != User.Identity.Name)
                    {
                        TempData["ErrorMessage"] = "Access Denied! You can only edit your own forms.";
                        return RedirectToAction(nameof(List));
                    }

                    // Purana username barqarar rakhein
                    model.CreatorUsername = existingRecord.CreatorUsername;

                    if (model.ProfileImage != null && model.ProfileImage.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfileImage.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.ProfileImage.CopyToAsync(fileStream);
                        }
                        existingRecord.ProfilePicPath = "/Images/" + uniqueFileName;
                    }

                    _context.Entry(existingRecord).CurrentValues.SetValues(model);

                    _context.DeployedStaffMembers.RemoveRange(existingRecord.DeployedStaffMembers);
                    
                    if (model.DeployedStaffMembers != null && model.DeployedStaffMembers.Any())
                    {
                        foreach (var staff in model.DeployedStaffMembers)
                        {
                            staff.Id = 0;
                            existingRecord.DeployedStaffMembers.Add(staff);
                        }
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Record & Team Successfully Updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.WorkServiceForms.Any(e => e.Id == model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(List));
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", model.Designation);
            return View("Create", model);
        }

        [HttpPost]
        public async Task<IActionResult> UploadProfilePic(IFormFile ProfileImage)
        {
            try
            {
                if (ProfileImage != null && ProfileImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + ProfileImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await ProfileImage.CopyToAsync(fileStream);
                    }

                    string relativePath = "/Images/" + uniqueFileName;
                    return Json(new { success = true, imgPath = relativePath });
                }
                return Json(new { success = false, message = "Please select a valid image." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // 🔥 RBAC: Sirf Admin delete kar sakta hai 🔥
        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.WorkServiceForms.FindAsync(id);
            if (record != null)
            {
                _context.WorkServiceForms.Remove(record);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Record Deleted Successfully";
            }
            return RedirectToAction(nameof(List));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var workServiceForm = await _context.WorkServiceForms
                .Include(m => m.DeployedStaffMembers)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (workServiceForm == null) return NotFound();

            // 🔥 RBAC: Sirf apna form view kar sakte hain 🔥
            if (!User.IsInRole("Admin") && workServiceForm.CreatorUsername != User.Identity.Name)
            {
                TempData["ErrorMessage"] = "Access Denied! You can only view your own forms.";
                return RedirectToAction(nameof(List));
            }

            return View(workServiceForm);
        }

        // 🔥 RBAC: Designations ka poora section sirf ADMIN access kar sakta hai 🔥
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageDesignations()
        {
            _context.Database.EnsureCreated();
            var designations = await _context.Designations.ToListAsync();
            return View(designations);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddDesignation(string newDesignation)
        {
            if (!string.IsNullOrWhiteSpace(newDesignation))
            {
                newDesignation = newDesignation.Trim();
                bool exists = await _context.Designations.AnyAsync(d => d.Name == newDesignation);
                if (!exists)
                {
                    _context.Designations.Add(new Designation { Name = newDesignation });
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Designation '{newDesignation}' added successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "This designation already exists in the system!";
                }
            }
            return RedirectToAction(nameof(ManageDesignations));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            var designation = await _context.Designations.FindAsync(id);
            if (designation != null)
            {
                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Designation deleted successfully!";
            }
            return RedirectToAction(nameof(ManageDesignations));
        }
    }
}