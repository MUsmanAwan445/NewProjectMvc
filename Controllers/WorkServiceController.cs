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
        // ALL FORMS LIST & SEARCH VIEW
        // ==========================================
        public async Task<IActionResult> List()
        {
            var records = await _context.WorkServiceForms.ToListAsync();
            return View(records);
        }

        // ==========================================
        // CREATE FORM (GET) - Dropdown Data Loaded Here
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Database se designations la kar ViewBag mein rakhna taake dropdown populate ho sakay
            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name");
            return View();
        }

        // ==========================================
        // CREATE FORM (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkServiceFormViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.WorkServiceForms.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Form ka data kamyabi se save ho gaya hai!";
                return RedirectToAction(nameof(List));
            }

            // Agar validation fail ho jaye to dropdown dobara load karna zaroori hai
            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", model.Designation);
            return View(model);
        }

        // ==========================================
        // EDIT FORM (GET) - Dropdown Data Loaded Here
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var record = await _context.WorkServiceForms.FindAsync(id);
            if (record == null)
            {
                return NotFound();
            }

            // Edit ke waqt purana designation selected show karne ke liye
            ViewBag.Designations = new SelectList(await _context.Designations.ToListAsync(), "Name", "Name", record.Designation);
            return View("Create", record);
        }

        // ==========================================
        // EDIT FORM (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkServiceFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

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
        // DELETE RECORD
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
        // DESIGNATIONS ADMIN PANEL
        // ==========================================
        public async Task<IActionResult> ManageDesignations()
        {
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