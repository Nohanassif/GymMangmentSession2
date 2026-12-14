using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id, ct);
            if (trainer is null)
                return NotFound();

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTrainerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var created = await _trainerService.CreateTrainerAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Could not save trainer. Email or phone may already be in use.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var model = await _trainerService.GetTrainerForUpdateAsync(id, ct);
            if (model is null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var updated = await _trainerService.UpdateTrainerAsync(id, model, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Could not update trainer. Email or phone may already be in use.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id, ct);
            if (trainer is null)
                return NotFound();

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var deleted = await _trainerService.DeleteTrainerAsync(id, ct);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Could not delete trainer. They may have sessions on record.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
