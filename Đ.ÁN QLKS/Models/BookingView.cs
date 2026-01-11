using System;
using System.Collections.Generic;

namespace Đ.ÁN_QLKS.Models;

public partial class BookingView
{
    public int BookingId { get; set; }

    public DateOnly ArrivalDate { get; set; }

    public DateOnly DepartureDate { get; set; }

    public int GuestCount { get; set; }

    public int RoomCount { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UserId { get; set; }

    public int RoomId { get; set; }
}
