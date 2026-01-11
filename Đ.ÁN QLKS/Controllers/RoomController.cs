
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Đ.ÁN_QLKS.Models;

public class RoomController : Controller
{
    private readonly Hotel01Context _context;

    public RoomController(Hotel01Context context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index()
        {
            // Lấy tất cả danh sách phòng từ DB
            var rooms = await _context.Rooms.ToListAsync();
            return View(rooms);
        }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound(); // Trả về 404 nếu không truyền ID
        }

        var room = await _context.Rooms
            .FirstOrDefaultAsync(m => m.RoomId == id);

        if (room == null)
        {
            return NotFound(); // Trả về 404 nếu ID không tồn tại trong CSDL
        }
        ViewBag.RelatedRooms = await _context.Rooms
            .Where(r => r.RoomId != id && r.Status == "Available")
            .Take(3)
            .ToListAsync();

        return View(room);
    }
    // --- THÊM HÀM SEARCH DƯỚI ĐÂY ---
    public async Task<IActionResult> Search(string priceRange, int? capacity, string status, string sortBy)
    {
        // 1. Khởi tạo truy vấn
        var query = _context.Rooms.AsQueryable();

        // 2. Lọc theo sức chứa (Capacity)
        if (capacity.HasValue && capacity > 0)
        {
            query = query.Where(r => r.Capacity == capacity);
        }

        // 3. Lọc theo trạng thái (Status)
        if (!string.IsNullOrEmpty(status) && status != "All")
        {
            query = query.Where(r => r.Status == status);
        }

        // 4. Lọc theo khoảng giá (Price Range) - Ví dụ: "0-5000000"
        if (!string.IsNullOrEmpty(priceRange))
        {
            var parts = priceRange.Split('-');
            if (parts.Length == 2)
            {
                if (decimal.TryParse(parts[0], out decimal minPrice) &&
                    decimal.TryParse(parts[1], out decimal maxPrice))
                {
                    query = query.Where(r => r.Price >= minPrice && r.Price <= maxPrice);
                }
            }
        }

        // 5. Sắp xếp (Sort By)
        query = sortBy switch
        {
            "price-asc" => query.OrderBy(r => r.Price),
            "price-desc" => query.OrderByDescending(r => r.Price),
            _ => query.OrderBy(r => r.RoomId)
        };

        var results = await query.ToListAsync();
        return View(results); // Trả về Views/Room/Search.cshtml
    }
}
