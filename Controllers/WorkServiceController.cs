using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcProject.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting; // Image upload path handling ke liye
using System.IO; // File operations ke liye
using System;

namespace MyMvcProject.Controllers
{
    public class WorkServiceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment; // Web environment access karne ke liye

        // Constructor mein IWebHostEnvironment inject kiya hai
        public WorkServiceController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // ==========================================
        // Sabhi records ki list dekhne ke liye
        // ==========================================
        public async Task<IActionResult> List()
        {
            _context.Database.EnsureCreated();
            var records = await _context.WorkServiceForms.ToListAsync();
            return View(records);
        }

        // ==========================================
        // Naya form kholne ke liye (GET)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name");
            return View(new WorkServiceFormViewModel());
        }

        // ==========================================
        // Naya form save karne ke liye (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkServiceFormViewModel model)
        {
            ModelState.Remove("Id"); 
            ModelState.Remove("EstimatedCost"); 

            if (ModelState.IsValid)
            {
                _context.Database.EnsureCreated(); 

                // 🔥 IMAGE UPLOAD LOGIC 🔥
                if (model.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }

                    model.ImagePath = "/uploads/" + uniqueFileName;
                }

                _context.WorkServiceForms.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Form aur image kamyabi se save ho gaye hai!";
                return RedirectToAction(nameof(List));
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", model.Designation);
            return View(model);
        }

        // ==========================================
        // Record edit karne ke liye (GET)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.WorkServiceForms.FindAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", record.Designation);
            return View("Create", record);
        }

        // ==========================================
        // Record update karne ke liye (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkServiceFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Id");
            ModelState.Remove("EstimatedCost");

            if (ModelState.IsValid)
            {
                try
                {
                    // 🔥 EDIT MODE MEIN IMAGE UPDATE LOGIC 🔥
                    if (model.ImageFile != null)
                    {
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await model.ImageFile.CopyToAsync(fileStream);
                        }

                        model.ImagePath = "/uploads/" + uniqueFileName;
                    }

                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Record kamyabi se update ho gaya hai!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.WorkServiceForms.Any(e => e.Id == model.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(List));
            }

            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", model.Designation);
            return View("Create", model);
        }

        // ==========================================
        // Record delete karne ke liye
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var record = await _context.WorkServiceForms.FindAsync(id);
            if (record != null)
            {
                // Optionally: File delete karne ki logic bhi yahan add kar sakte hain
                if (!string.IsNullOrEmpty(record.ImagePath))
                {
                    string existingFilePath = Path.Combine(_webHostEnvironment.WebRootPath, record.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(existingFilePath))
                    {
                        System.IO.File.Delete(existingFilePath);
                    }
                }

                _context.WorkServiceForms.Remove(record);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Record kamyabi se delete ho gaya!";
            }
            return RedirectToAction(nameof(List));
        }

        // ==========================================
        // Designations manage karne ka panel
        // ==========================================
        public async Task<IActionResult> ManageDesignations()
        {
            _context.Database.EnsureCreated();
            var designations = await _context.Designations.ToListAsync();
            return View(designations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDesignation(string designationName)
        {
            if (!string.IsNullOrWhiteSpace(designationName))
            {
                bool exists = await _context.Designations.AnyAsync(d => d.Name == designationName);
                if (!exists)
                {
                    _context.Designations.Add(new Designation { Name = designationName });
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Naya designation kamyabi se add ho gaya hai!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Ye designation pehle se mojood hai!";
                }
            }
            return RedirectToAction(nameof(ManageDesignations));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDesignation(int id)
        {
            var designation = await _context.Designations.FindAsync(id);
            if (designation != null)
            {
                _context.Designations.Remove(designation);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Designation kamyabi se delete ho gaya!";
            }
            return RedirectToAction(nameof(ManageDesignations));
        }
    }
}