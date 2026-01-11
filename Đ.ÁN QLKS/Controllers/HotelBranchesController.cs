using Đ.ÁN_QLKS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace   Đ.ÁN_QLKS.Controllers
{
    public class HotelBranchesController : Controller
    {
        private readonly Hotel01Context _context;

        public HotelBranchesController(Hotel01Context context)
        {
            _context = context;
        }
        // GET: HotelBranches (Trang Location)
        public async Task<IActionResult> Index()
        {
            // Lấy toàn bộ danh sách chi nhánh từ bảng dbo.HotelBranches
            var branches = await _context.HotelBranches.ToListAsync();
            return View(branches);
        }
        public IActionResult Details(int id)
        {
            var branch = _context.HotelBranches
                .FirstOrDefault(b => b.BranchId == id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }
    }
}