using System;
using System.Collections.Generic;

namespace Đ.ÁN_QLKS.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public string? ServiceName { get; set; }

    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public decimal? Price { get; set; }
    public string? Category { get; set; }
}
