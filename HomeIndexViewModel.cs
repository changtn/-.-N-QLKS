using System.Collections.Generic;

namespace Đ.ÁN_QLKS.Models
{
    public class HomeIndexViewModel
    {
        public List<Room> Rooms { get; set; } = new();
        public List<Menu> Menus { get; set; } = new();
        public List<Promotion> Promotions { get; set; } = new();
        public List<Service> Services { get; set; } = new();
        public List<HotelBranch> Branches { get; set; } = new();
    }
}