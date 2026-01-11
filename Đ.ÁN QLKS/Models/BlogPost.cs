using System;
using System.Collections.Generic;

namespace Đ.ÁN_QLKS.Models;

public partial class BlogPost
{
    public int PostId { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public int? AuthorId { get; set; }

    public DateTime? CreatedAt { get; set; }
    public string? ImageUrl { get; set; }
    public string? Category  { get; set; }

    public virtual User? Author { get; set; }
}
