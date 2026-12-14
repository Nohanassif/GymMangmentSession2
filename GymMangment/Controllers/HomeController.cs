using GymMangment.Models;
using GymMangment.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymMangment.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

       
        // Inject analytics service into the controller
        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        // Load analytics statistics and pass them to Views/Home/Index.cshtml
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var model = await _analyticsService.GetAnalyticsDataAsync(ct);
            return View(model);
        }
    }
}
