using System;
using System.Diagnostics;
using System.Linq;
using Đ.ÁN_QLKS.Models;
using Microsoft.AspNetCore.Mvc;

namespace Đ.ÁN_QLKS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly Hotel01Context _context;

        public HomeController(ILogger<HomeController> logger, Hotel01Context context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new HomeIndexViewModel
            {
                Rooms = _context.Rooms
                                .OrderBy(r => r.RoomId)
                                .Take(12)
                                .ToList(),

                Services = _context.Services
                                   .OrderBy(s => s.ServiceId)
                                   .ToList(),

                Promotions = _context.Promotions
                                     .OrderByDescending(p => p.PromotionId)
                                     .Take(6)
                                     .ToList(),

                Menus = _context.Menus
                                .OrderBy(m => m.MenuId)
                                .ToList(),

                Branches = _context.HotelBranches
                                  .OrderBy(b => b.BranchId)
                                  .ToList()
            };

            return View(model);
        }

        public IActionResult About()
        {
            ViewData["Title"] = "About Us - Grandoria";
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
