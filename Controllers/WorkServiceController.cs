using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyMvcProject.Models;
using System.Threading.Tasks;

namespace MyMvcProject.Controllers
{
    public class WorkServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // Sabhi records ki list dekhne ke liye
        // ==========================================
        public async Task<IActionResult> List()
        {
            // EnsureCreated() database ko khud bana dega agar mojood nahi hai (Bina Migration ke)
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
            // Empty model pass karna zaroori hai taake hidden Id field mein "0" render ho aur error na aaye
            return View(new WorkServiceFormViewModel());
        }

        // ==========================================
        // Naya form save karne ke liye (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkServiceFormViewModel model)
        {
            // 🔥 YAHAN WOH FIX HAI JO ERROR KO KHATAM KAREGA 🔥
            // Agar "The value '' is invalid" wala error aaye to usay forcefully remove kar rahay hain
            ModelState.Remove("Id"); 
            ModelState.Remove("EstimatedCost"); 

            if (ModelState.IsValid)
            {
                _context.Database.EnsureCreated(); // Migration ke baghair table create karne ke liye
                
                _context.WorkServiceForms.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Form ka data kamyabi se save ho gaya hai!";
                return RedirectToAction(nameof(List));
            }

            // Agar phir bhi koi error bacha ho to dropdown reload karo aur form wapis dikhao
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

            // 🔥 EDIT MODE MEIN BHI INVALID ERROR KO KHATAM KARNE KA FIX 🔥
            ModelState.Remove("Id");
            ModelState.Remove("EstimatedCost");

            if (ModelState.IsValid)
            {
                try
                {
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