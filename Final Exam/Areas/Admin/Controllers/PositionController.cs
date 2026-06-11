
using Final_Exam.Areas.Admin.ViewModels.Position;
using Final_Exam.DAL;
using Final_Exam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Exam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _context;

        public PositionController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _context.Positions.ToListAsync();
            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVm positionVm)
        {
            if (!ModelState.IsValid) return View(positionVm);
            Position position = new Position
            {
                Name = positionVm.Name
            };
            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            if (id == null) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            if (id == null) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null) return NotFound();
            UpdatePositionVm positionVm = new UpdatePositionVm()
            {
                Name = position.Name,
            };
            return View(positionVm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVm positionVm)
        {
            if (!ModelState.IsValid) return View(positionVm);
            Position position = await _context.Positions.FindAsync(positionVm.Id);
            if (position == null) return NotFound();
            position.Name = positionVm.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
    }

}
