using GymMangment.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
    }
}
