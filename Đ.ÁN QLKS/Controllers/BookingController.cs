using Đ.ÁN_QLKS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Đ.ÁN_QLKS.Controllers
{
    public class BookingController : Controller
    {
        private readonly Hotel01Context _context;

        public BookingController(Hotel01Context context)
        {
            _context = context;
        }

        // 1. GET: Hiển thị form đặt phòng
        [HttpGet]
        public async Task<IActionResult> Create(int? roomId)
        {
            if (roomId == null || roomId == 0)
            {
                return RedirectToAction("Index", "Room");
            }

            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.RoomId == roomId);
            if (room == null) return NotFound();

            ViewBag.Room = room;

            // Khởi tạo dữ liệu mặc định cho khách hàng dễ sử dụng
            var booking = new Booking
            {
                RoomId = roomId.Value,
                ArrivalDate = DateTime.Today,
                DepartureDate = DateTime.Today.AddDays(1),
                GuestCount = 1,
                RoomCount = 1
            };

            return View(booking);
        }

        // 2. POST: Xử lý lưu vào CSDL và chuyển hướng thanh toán
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            // Tìm thông tin phòng để lấy giá (Price)
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.RoomId == booking.RoomId);

            // Xóa xác thực thuộc tính Room để không bị lỗi ModelState không hợp lệ
            ModelState.Remove("Room");

            if (ModelState.IsValid && room != null)
            {
                // TỰ ĐỘNG TÍNH TỔNG TIỀN VÀ LƯU VÀO CSDL
                int totalDays = (booking.DepartureDate - booking.ArrivalDate).Days;
                if (totalDays <= 0) totalDays = 1;

                decimal roomPrice = (decimal)(room.Price ?? 0);
                int count = booking.RoomCount = 1;

                // Gán giá trị vào cột TotalPrice trong model Booking
                booking.TotalPrice = (decimal)totalDays * roomPrice * count;

                // Thực hiện lưu
                _context.Add(booking);
                await _context.SaveChangesAsync();

                // Chuyển hướng sang trang Payment kèm theo ID vừa tạo (Phương thức GET)
                return RedirectToAction(nameof(Payment), new { id = booking.BookingId });
            }

            // Nếu dữ liệu lỗi, quay lại trang đặt phòng và nạp lại thông tin phòng
            ViewBag.Room = room;
            return View(booking);
        }

        // 3. GET: Hiển thị trang hóa đơn thanh toán
        [HttpGet]
        public async Task<IActionResult> Payment(int id)
        {
            // Lấy Booking kèm thông tin Room từ CSDL
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            // Tính toán số ngày để hiển thị trên View
            int totalDays = (booking.DepartureDate - booking.ArrivalDate).Days;
            if (totalDays <= 0) totalDays = 1;

            ViewBag.TotalDays = totalDays;
            ViewBag.TotalAmount = booking.TotalPrice; // Lấy giá trị đã lưu trong CSDL ở bước POST

            return View(booking);
        }
    }
}