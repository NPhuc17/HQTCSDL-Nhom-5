using System;
using System.Collections.Generic;

namespace CSKH_Vu.Models;

public partial class LichSuHoatDong
{
    public int MaLichSu { get; set; }

    public string? TenDangNhap { get; set; }

    public string? VaiTro { get; set; }

    public string? HanhDong { get; set; }

    public string? NoiDung { get; set; }

    public DateTime? NgayThucHien { get; set; }
}
