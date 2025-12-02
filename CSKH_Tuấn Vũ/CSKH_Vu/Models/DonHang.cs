using System;
using System.Collections.Generic;

namespace CSKH_Vu.Models;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public int? MaKhachHang { get; set; }

    public DateTime? NgayDatHang { get; set; }

    public decimal TongTien { get; set; }

    public string? TinhTrangDonHang { get; set; }

    public string? DiaChiGiaoHang { get; set; }

    public string? TinhTrangThanhToan { get; set; }

    public int? MaNhanVienDuyet { get; set; }

    public virtual KhachHang? MaKhachHangNavigation { get; set; }
}
