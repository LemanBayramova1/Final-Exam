using Final_Exam.DAL;
using Final_Exam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Exam.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members
              .Include(m => m.Position)
              .ToListAsync();
            return View(members);
        }

        public async Task<IActionResult> Detail(int id)
        {
            Member member = await _context.Members
                .Include(m => m.Position)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound();
            return View(member);
        }
    }
}
