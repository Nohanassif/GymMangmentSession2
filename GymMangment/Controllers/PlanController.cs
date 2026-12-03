using GymMangment.Entities;
using GymMangment.Models.PlanViewModels;
using GymMangment.Repositories.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public IActionResult IndexTest()
        {
            return View();
        }// GET: /Plan or /Plan/Index
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var viewModels = await _planService.GetAllPlansAsync(ct);
            return View(viewModels);
        }
        // GET: /Plan/Edit/3
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            if (id <= 0)
                return NotFound();

            var result = await _planService.GetPlanForEditAsync(id, ct);

            if (result.NotFound)
                return NotFound();

            if (result.ErrorMessage is not null)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
                return RedirectToAction(nameof(Index));
            }

            return View(result.Model);
        }


        // POST: /Plan/Edit/3
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            if (id <= 0)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var result = await _planService.UpdatePlanAsync(id, model, ct);

            if (result.NotFound)
                return NotFound();

            if (!result.Success)
            {
                if (result.ErrorMessage == "This plan can not be edited" ||
                    result.ErrorMessage == "This plan can not be edited because it has active memberships.")
                {
                    TempData["ErrorMessage"] = result.ErrorMessage;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Failed to update plan");
                return View(model);
            }

            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}