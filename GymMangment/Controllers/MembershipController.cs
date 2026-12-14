using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Memberships;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace GymMangment.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var model = await _membershipService.GetAllMembershipsAsync(ct);
            return View(model);
        }


        // Render the create membership form with populated dropdowns
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadDropDownsAsync(ct);
            return View(new CreateMembershipViewModel
            {
                StartDate = DateTime.Today
            });
        }

        // Handle form submission and create a new membership
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            // Re-populate dropdown lists if model validation fails
            if (!ModelState.IsValid)
            {
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            // Attempt to create the membership via the service layer
            var created = await _membershipService.CreateMembershipAsync(model, ct);
            if (!created)
            {
                ModelState.AddModelError(string.Empty, "Unable to create membership. Please check the input data and ensure the member has no active or upcoming membership.");
                await LoadDropDownsAsync(ct);
                return View(model);
            }

            // Store a success message for the redirected index page
            TempData["SuccessMessage"] = "Membership created successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDropDownsAsync(CancellationToken ct)
        {
            var members = await _membershipService.GetMembersForDropDownAsync(ct);
            var plans = await _membershipService.GetPlansForDropDownAsync(ct);

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
        }

        // Cancel an active or upcoming membership by its id and redirect to Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid membership id.";
                return RedirectToAction(nameof(Index));
            }

            // Cancel the membership through the service layer
            var cancelled = await _membershipService.CancelMembershipAsync(id, ct);
            if (!cancelled)
            {
                TempData["ErrorMessage"] = "Unable to cancel membership.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Membership cancelled successfully.";
            return RedirectToAction(nameof(Index));
        }

    }
}

