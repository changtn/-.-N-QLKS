using System;
using System.Collections.Generic;

namespace Đ.ÁN_QLKS.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public DateTime ArrivalDate { get; set; }

    public DateTime DepartureDate { get; set; }

    public int GuestCount { get; set; }

    public int RoomCount { get; set; }

    public string? AccommodationType { get; set; }

    public string? AdditionalNotes { get; set; }

    public string PrimaryGuestName { get; set; } = null!;

    public string ContactEmail { get; set; } = null!;

    public string ContactPhone { get; set; } = null!;

    public int? UserId { get; set; }

    public int? RoomId { get; set; }

    public string? Status { get; set; }
    public virtual Room? Room { get; set; } // Thuộc tính điều hướng
    public DateTime? CreatedAt { get; set; }
    public decimal TotalPrice { get; set; } // Tổng tiền
    public string? Services { get; set; }   // Các dịch vụ thêm (ví dụ: Ăn sáng, Spa...)
}
