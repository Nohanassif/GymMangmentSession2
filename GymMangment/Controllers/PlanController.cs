using GymMangment.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangment.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext dbContext = new GymDbContext(); // DI
        public IActionResult IndexTest()
        {
            return View(); // return view with same action name [Views/Plan/IndexTest.cshtml]
            //return View("ViewTEST");
            //return View(new Member() { });
            //return View("ViewTEST", new Member() { });
        }
        // GET: /Plan or /Plan/Index
        public async Task<IActionResult> Index()
        {
            // Fetch plans asynchronously without change tracking for read-only display
            var plans = await dbContext.Plans.ToListAsync();

            // Pass plans list to Views/Plan/Index.cshtml
            return View(plans);
        }

    }
}
