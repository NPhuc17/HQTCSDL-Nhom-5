namespace CSKH_Vu.Models
{
    public class DanhGiaXauViewModel
    {
        public int MaDanhGia { get; set; }
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; } = null!;
        public int SoSao { get; set; }
        public string NoiDungDanhGia { get; set; } = null!;
        public DateTime NgayDanhGia { get; set; }
        public string MucDoHaiLong { get; set; } = null!;
    }
}
