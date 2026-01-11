namespace Đ.ÁN_QLKS.Models
{
    public class Galleries
    {
        public string? ImageUrl { get; set; }
        public string? Title { get; set; } = null;
        public Galleries() { }
        public Galleries(string? imageUrl, string? title)
        {
            ImageUrl = imageUrl;
            Title = title;
        }
    }
}
