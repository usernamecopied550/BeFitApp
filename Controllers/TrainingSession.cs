using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFitApp.Data;
using BeFitApp.Models;

namespace BeFitApp.Controllers
{
    public class TrainingSessionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TrainingSession
        public async Task<IActionResult> Index()
        {
            var sessions = await _context.TrainingSessions.ToListAsync();
            return View("~/Views/TrainingSessionViews/Index.cshtml", sessions);
        }

        // GET: TrainingSession/Create
        public IActionResult Create()
        {
            return View("~/Views/TrainingSessionViews/Create.cshtml");
        }

        // POST: TrainingSession/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSession session)
        {
            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/TrainingSessionViews/Create.cshtml", session);
        }

        // GET: TrainingSession/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var session = await _context.TrainingSessions.FindAsync(id);
            if (session == null) return NotFound();

            return View("~/Views/TrainingSessionViews/Edit.cshtml", session);
        }

        // POST: TrainingSession/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrainingSession session)
        {
            if (ModelState.IsValid)
            {
                _context.Update(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("~/Views/TrainingSessionViews/Edit.cshtml", session);
        }

        // GET: TrainingSession/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var session = await _context.TrainingSessions.FindAsync(id);
            if (session == null) return NotFound();

            return View("~/Views/TrainingSessionViews/Delete.cshtml", session);
        }

        // POST: TrainingSession/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await _context.TrainingSessions.FindAsync(id);
            if (session != null)
            {
                _context.TrainingSessions.Remove(session);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
