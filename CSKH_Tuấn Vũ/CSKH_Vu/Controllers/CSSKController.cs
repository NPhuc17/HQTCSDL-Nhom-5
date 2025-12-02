using CSKH_Vu.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CSKH_Vu.Data;
using CSKH_Vu.Models;
using System.Data;

namespace CSKH_Vu.Controllers
{
    public class CSSKController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CSSKController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Danh sách khách hàng
        public async Task<IActionResult> DanhSachKhachHang()
        {
            var kh = await _context.KhachHang.OrderBy(k => k.HoTen).ToListAsync();
            return View(kh);
        }

        // 2. Xem đơn hàng của khách – FIX 100% chạy ngon
        public async Task<IActionResult> XemDonHang(int id)
        {
            var kh = await _context.KhachHang.FindAsync(id);
            if (kh == null) return NotFound();

            var donHangList = new List<DonHang>();

            var conn = _context.Database.GetDbConnection();
            try
            {
                await conn.OpenAsync();
                using var command = conn.CreateCommand();
                command.CommandText = "sp_CSSK_XemDonHangKhachHang";
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MaKhachHang", id));

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    donHangList.Add(new DonHang
                    {
                        MaDonHang = reader.GetInt32("MaDonHang"),
                        NgayDatHang = reader.GetDateTime("NgayDatHang"),
                        TongTien = reader.GetDecimal("TongTien"),
                        TinhTrangDonHang = reader.GetString("TinhTrangDonHang"),
                        TinhTrangThanhToan = reader.GetString("TinhTrangThanhToan"),
                        DiaChiGiaoHang = reader.IsDBNull(reader.GetOrdinal("DiaChiGiaoHang")) ? null : reader.GetString("DiaChiGiaoHang"),
                        MaKhachHang = id // gán tay cho khỏi lỗi
                    });
                }
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                    await conn.CloseAsync();
            }

            ViewBag.KhachHang = kh;
            return View(donHangList);
        }

        // 3. Xem đánh giá – cũng fix luôn cho chắc (dù cái này đang chạy tốt)
        public async Task<IActionResult> XemDanhGia(int id)
        {
            var kh = await _context.KhachHang.FindAsync(id);
            if (kh == null) return NotFound();

            // DÙNG ADO.NET THUẦN → CHẮC CHẮN LẤY ĐƯỢC MaDanhGia VÀ TẤT CẢ CỘT
            var tatCaDanhGia = new List<dynamic>();

            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();

            // Lấy đánh giá tốt
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM fn_CSSK_DanhGiaTot_Hon_3Sao(@p0)";
                cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@p0", id));
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    tatCaDanhGia.Add(new
                    {
                        MaDanhGia = reader.GetInt32("MaDanhGia"),
                        TenSanPham = reader.GetString("TenSanPham"),
                        SoSao = reader.GetInt32("SoSao"),
                        MucDoHaiLong = reader.GetString("MucDoHaiLong"),
                        NoiDungDanhGia = reader.GetString("NoiDungDanhGia"),
                        NgayDanhGia = reader.GetDateTime("NgayDanhGia")
                    });
                }
                reader.Close();
            }

            // Lấy đánh giá xấu
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM fn_CSSK_DanhGiaXau_Duoi_3Sao(@p0)";
                cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@p0", id));
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    tatCaDanhGia.Add(new
                    {
                        MaDanhGia = reader.GetInt32("MaDanhGia"),
                        TenSanPham = reader.GetString("TenSanPham"),
                        SoSao = reader.GetInt32("SoSao"),
                        MucDoHaiLong = reader.GetString("MucDoHaiLong"),
                        NoiDungDanhGia = reader.GetString("NoiDungDanhGia"),
                        NgayDanhGia = reader.GetDateTime("NgayDanhGia")
                    });
                }
            }

            ViewBag.KhachHang = kh;
            ViewBag.TatCaDanhGia = tatCaDanhGia;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaDanhGia(int maDanhGia)
        {
            if (maDanhGia <= 0)
            {
                TempData["Error"] = "ID đánh giá không hợp lệ!";
                return RedirectToAction("QuanLyDanhGia");
            }

            var dg = await _context.DanhGiaSanPham.FirstOrDefaultAsync(d => d.MaDanhGia == maDanhGia);

            if (dg == null)
            {
                TempData["Error"] = "Không tìm thấy đánh giá ID " + maDanhGia;
                return RedirectToAction("QuanLyDanhGia");
            }

            try
            {
                _context.DanhGiaSanPham.Remove(dg);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"ĐÃ XÓA THÀNH CÔNG đánh giá ID {maDanhGia}!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi xóa: " + ex.Message;
            }

            return RedirectToAction("QuanLyDanhGia");
        }

        // Xem log mới nhất
        public async Task<IActionResult> XemLog()
        {
            var log = await _context.LichSuHoatDong
                .Where(l => l.VaiTro == "NVCSSK")
                .OrderByDescending(l => l.NgayThucHien)
                .Take(20)
                .ToListAsync();
            return View(log);
        }

        public async Task<IActionResult> QuanLyDanhGia()
        {
            var conn = _context.Database.GetDbConnection();
            var result = new List<dynamic>();

            try
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.OpenAsync();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
            SELECT 
                dg.MaDanhGia,
                dg.MaKhachHang,
                dg.SoSao,
                dg.NoiDungDanhGia,
                dg.NgayDanhGia,
                ISNULL(kh.HoTen, 'Khách vãng lai (ID: ' + CAST(dg.MaKhachHang AS VARCHAR) + ')') AS HoTen,
                ISNULL(kh.Email, 'N/A') AS Email,
                CASE 
                    WHEN dg.SoSao = 5 THEN N'Rất hài lòng'
                    WHEN dg.SoSao = 4 THEN N'Hài lòng'
                    WHEN dg.SoSao = 3 THEN N'Bình thường'
                    WHEN dg.SoSao = 2 THEN N'Không hài lòng'
                    WHEN dg.SoSao = 1 THEN N'Rất không hài lòng'
                    ELSE N'Chưa chấm'
                END AS MucDoHaiLong
            FROM DanhGiaSanPham dg
            LEFT JOIN KhachHang kh ON dg.MaKhachHang = kh.MaKhachHang
            ORDER BY dg.NgayDanhGia DESC";

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new
                    {
                        MaDanhGia = reader.GetInt32("MaDanhGia"),
                        MaKhachHang = reader.IsDBNull("MaKhachHang") ? (int?)null : reader.GetInt32("MaKhachHang"),
                        SoSao = reader.GetInt32("SoSao"),
                        NoiDungDanhGia = reader.GetString("NoiDungDanhGia"),
                        NgayDanhGia = reader.GetDateTime("NgayDanhGia"),
                        HoTen = reader.GetString("HoTen"),
                        Email = reader.GetString("Email"),
                        MucDoHaiLong = reader.GetString("MucDoHaiLong")
                    });
                }
            }
            catch (Exception ex)
            {
                // Nếu lỗi → hiện thông báo để debug
                TempData["Error"] = "Lỗi kết nối DB: " + ex.Message;
            }

            return View(result);
        }

        // GET: Hiển thị form sửa khách hàng
        [HttpGet]
        public async Task<IActionResult> CapNhatKhachHang(int id)
        {
            var kh = await _context.KhachHang.FindAsync(id);
            if (kh == null) return NotFound();

            ViewBag.KhachHang = kh;
            return View(kh);
        }

        // POST: Lưu thông tin đã sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatKhachHang(int id, KhachHang khachHang)
        {
            if (id != khachHang.MaKhachHang)
            {
                TempData["Error"] = "Khách hàng không hợp lệ!";
                return RedirectToAction("DanhSachKhachHang");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(khachHang);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Đã cập nhật thành công khách hàng {khachHang.HoTen}!";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi cập nhật: " + ex.Message;
                }
                return RedirectToAction("XemDanhGia", new { id = id });
            }

            ViewBag.KhachHang = khachHang;
            return View(khachHang);
        }
    }
}
