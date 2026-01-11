using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Đ.ÁN_QLKS.Models;

public class ServicesController : Controller
{
    private readonly Hotel01Context _context;

    public ServicesController(Hotel01Context context)
    {
        _context = context;
    }

    // Hiển thị danh sách tất cả tiện nghi
    public async Task<IActionResult> Index()
    {
        var services = await _context.Services.ToListAsync();
        return View(services);
    }

    // Hiển thị chi tiết một tiện nghi
    public async Task<IActionResult> Details(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.ServiceId == id);
        if (service == null)
        {
            return NotFound();
        }
        return View(service);

    }
    public async Task<IActionResult> Category()
    {
        // Lọc dữ liệu ngay từ câu truy vấn SQL thông qua LINQ
        var events = await _context.Services
            .Where(s => s.Category == "Event")
            .ToListAsync();

        return View(events);
    }
    // GET: Event/Details/5
    public async Task<IActionResult> CategoryDetails(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(m => m.ServiceId == id);

        if (service == null)
        {
            return NotFound();
        }

        return View(service);
    }
    // 4. GET: Xử lý đặt dịch vụ nhanh từ trang Service Details
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Payment(int serviceId, DateTime arrivalDate, int guestCount, string guestName, string contactEmail, string contactPhone)
    {
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null) return NotFound();

        var booking = new Booking
        {
            // Thông tin lấy từ Form
            PrimaryGuestName = guestName,
            ArrivalDate = arrivalDate,
            DepartureDate = arrivalDate,
            GuestCount = guestCount,

            // Tính tiền từ bảng Services
            TotalPrice = (decimal)(service.Price ?? 0) * (guestCount > 0 ? guestCount : 1),

            // Gán giá trị để không bị lỗi NULL trong bảng Booking
            ContactEmail = string.IsNullOrEmpty(contactEmail) ? "khachhang@gmail.com" : contactEmail,
            ContactPhone = string.IsNullOrEmpty(contactPhone) ? "0123456789" : contactPhone,

            RoomId = 1, // Đảm bảo ID này có trong bảng Room
            Status = "Pending"
        };

        _context.Add(booking);
        await _context.SaveChangesAsync(); // Sẽ không còn lỗi SqlException nữa

        return RedirectToAction("Payment", new { id = booking.BookingId });
    }

    // Thêm Action Payment để hiển thị trang QR
    public async Task<IActionResult> Payment(int id)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id);
        if (booking == null) return NotFound();
        return View(booking);
    }
}