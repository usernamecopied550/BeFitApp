using Microsoft.AspNetCore.Mvc;
using BeFitApp.Data;
using Microsoft.EntityFrameworkCore;


namespace BeFitApp.Controllers
{
    public class TrainingSessionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await _context.TrainingSessions.ToListAsync();
            return View("~/Views/TrainingSessionViews/Index.cshtml", sessions);
        }

    }
}
