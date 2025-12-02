using System;
using System.Collections.Generic;

namespace CSKH_Vu.Models;

public partial class DanhGiaSanPham
{
    public int MaDanhGia { get; set; }

    public int? MaSanPham { get; set; }

    public int? MaKhachHang { get; set; }

    public int? SoSao { get; set; }

    public string? NoiDungDanhGia { get; set; }

    public DateTime? NgayDanhGia { get; set; }

    public virtual KhachHang? MaKhachHangNavigation { get; set; }
}
