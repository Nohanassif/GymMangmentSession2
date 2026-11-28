using GymMangment.Entities;
using GymMangment.Models.PlanViewModels;
using GymMangment.Repositories.Interfaces;
using GymMangment.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        // GET: /Plan or /Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetPlansAsync(ct);
            return View(plans);
        }

        // GET: /Plan/Edit/3
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                return NotFound();

            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }

            // Map entity to ViewModel for the edit form
            var viewModel = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(viewModel);
        }

        // POST: /Plan/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            if (id <= 0)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // Keep the view with validation messages and entered values
                return View(model);
            }

            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null)
                return NotFound();
            if (!plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            // Copy only allowed editable fields (prevents overposting)
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.SaveChangesAsync(ct) > 0;
            if (result)
            {
                // TempData survives the redirect to Index
                TempData["SuccessMessage"] = "Plan updated successfully";

                // Post - Redirect - Get (PRG)
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update plan";
                return View(model);
            }
        }
    }
}