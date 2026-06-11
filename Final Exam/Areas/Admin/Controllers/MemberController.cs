
using Final_Exam.Areas.Admin.ViewModels.Member;
using Final_Exam.DAL;
using Final_Exam.Models;
using Final_Exam.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Final_Exam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index() 
        { 

            List<Member> members = await _context.Members
                .Include(m => m.Position)
                .ToListAsync();
            return View(members);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Position = await _context.Positions.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberVm memberVm)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();
            if (memberVm.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "ImageFile is required");
                return View(memberVm);
            }
            else
            {
                if (!memberVm.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be an image");
                    return View(memberVm);
                }
                if (memberVm.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be less than 2Mb");
                    return View(memberVm);
                }
            }
            if (!ModelState.IsValid) return View(memberVm);
            Member position = new Member
            {
                Name = memberVm.Name,
                Surname = memberVm.Surname,
                Description = memberVm.Description,
                PositionId = memberVm.PositionId,
                ImageUrl = memberVm.ImageFile.SaveImage(_env, "uploads/member")
            };
            await _context.Members.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == 0) return NotFound();
            Member position = await _context.Members.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            if (id == null) return NotFound();
            Member position = await _context.Members.FindAsync(id);
            if (position == null) return NotFound();
            position.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();
           
            Member member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);
            if (member == null) return NotFound();
            UpdateMemberVm memberVm = new UpdateMemberVm
            {
                Name = member.Name,
                Surname = member.Surname,
                Description = member.Description,
                PositionId = member.PositionId,
                ImageUrl = member.ImageUrl,
            };
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateMemberVm memberVm)
        {
            ViewBag.Position = await _context.Positions.ToListAsync();
            if (!ModelState.IsValid) return View(memberVm);
            Member member = await _context.Members.FirstOrDefaultAsync(m => m.Id == memberVm.Id);

            member.Name = memberVm.Name;
            member.Surname = memberVm.Surname;
            member.Description = memberVm.Description;
            member.PositionId = memberVm.PositionId;


            if (memberVm.ImageFile is not null)
            {
                if (!memberVm.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be an image");
                    return View(memberVm);
                }
                if (memberVm.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be less than 2Mb");
                    return View(memberVm);
                }
            }
            return RedirectToAction(nameof(Index));

        }

    }
}
