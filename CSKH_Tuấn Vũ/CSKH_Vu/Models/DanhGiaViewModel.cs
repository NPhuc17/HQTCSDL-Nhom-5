// File: Models/DanhGiaViewModel.cs
using System;

namespace CSKH_Vu.Models
{
    public class DanhGiaViewModel
    {
        public int MaDanhGia { get; set; }

        public int? MaKhachHang { get; set; }           // Dùng nullable vì trong bảng của bạn là int?

        public string HoTen { get; set; } = string.Empty;     // Không dùng null! → tránh warning
        public string Email { get; set; } = string.Empty;     // Tương tự

        public int? MaSanPham { get; set; }             // Thêm lại cho đúng thực tế bảng của bạn

        public string TenSanPham { get; set; } = string.Empty; // Hiển thị tên sản phẩm (lấy từ JOIN hoặc navigation)

        public int? SoSao { get; set; }                 // nullable vì trong entity là int?

        public string? NoiDungDanhGia { get; set; }     // Dùng ? vì trong entity là string?

        public DateTime? NgayDanhGia { get; set; }      // nullable như entity

        public string MucDoHaiLong { get; set; } = string.Empty; // Tính từ SoSao
    }
}