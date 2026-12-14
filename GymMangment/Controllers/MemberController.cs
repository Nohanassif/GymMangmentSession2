using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymMangment.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest();

            var model = await _memberService.GetMemberForEditAsync(id, ct);
            if (model is null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var updated = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Unable to update member details.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest();

            var model = await _memberService.GetMemberForDeleteAsync(id, ct);
            if (model is null)
                return NotFound();

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest();

            var deleted = await _memberService.DeleteMemberAsync(id, ct);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "Unable to delete member. Please check active memberships first.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMemberViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var created = await _memberService.CreateMemberAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Could not save member. Email or phone may already be in use.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member added successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetails is null)
                return NotFound();

            return View(memberDetails);
        }


    }
}
