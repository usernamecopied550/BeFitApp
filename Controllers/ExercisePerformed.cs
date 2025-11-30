using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using BeFitApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BeFitApp.Controllers
{
    public class ExercisePerformedController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisePerformedController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ExercisePerformed
        public async Task<IActionResult> Index()
        {
            var items = await _context.ExercisesPerformed
                .Include(e => e.ExerciseType)
                .Include(e => e.TrainingSession)
                .ToListAsync();

            return View(items);
        }

        // GET: ExercisePerformed/Create
        public IActionResult Create()
        {
            var exerciseTypes = _context.ExerciseTypes.ToList();
            var trainingSessions = _context.TrainingSessions.ToList();

            ViewData["ExerciseTypeId"] = new SelectList(exerciseTypes, "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(trainingSessions, "Id", "StartTime");

            return View(new ExercisePerformed());
        }

        // POST: ExercisePerformed/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExercisePerformed model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExerciseTypes, "Id", "Name");
            ViewData["TrainingSessionId"] = new SelectList(_context.TrainingSessions, "Id", "StartTime");

            return View(model);
        }
    }
}
