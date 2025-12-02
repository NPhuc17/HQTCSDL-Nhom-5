USE master
GO


IF EXISTS (SELECT name FROM sys.databases WHERE name = N'CuaHangDienThoai')
    DROP DATABASE CuaHangDienThoai
GO

CREATE DATABASE CuaHangDienThoai
GO

USE CuaHangDienThoai
GO


CREATE TABLE DanhMuc (
    MaDanhMuc INT PRIMARY KEY IDENTITY(1,1),
    TenDanhMuc NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(1000)
)
GO

CREATE TABLE ThuongHieu (
    MaThuongHieu INT PRIMARY KEY IDENTITY(1,1),
    TenThuongHieu NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(1000)
)
GO

CREATE TABLE SanPham (
    MaSanPham INT PRIMARY KEY IDENTITY(1,1),
    TenSanPham NVARCHAR(255) NOT NULL,
    GiaTien DECIMAL(18, 2) NOT NULL CHECK (GiaTien >= 0),
    SoLuongTon INT NOT NULL CHECK (SoLuongTon >= 0),
    MoTa NVARCHAR(1000),
    MaDanhMuc INT,
    MaThuongHieu INT,
    DuongDanHinh NVARCHAR(255),
    NgayThem DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaDanhMuc) REFERENCES DanhMuc(MaDanhMuc),
    FOREIGN KEY (MaThuongHieu) REFERENCES ThuongHieu(MaThuongHieu)
)
GO

CREATE TABLE KhachHang (
    MaKhachHang INT PRIMARY KEY IDENTITY(1,1),
    HoTen NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    DienThoai NVARCHAR(20),
    DiaChi NVARCHAR(255),
    MatKhauHash NVARCHAR(255),
    NgayDangKy DATETIME DEFAULT GETDATE()
)
GO

CREATE TABLE DonHang (
    MaDonHang INT PRIMARY KEY IDENTITY(1,1),
    MaKhachHang INT,
    NgayDatHang DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    TinhTrangDonHang NVARCHAR(50), 
    DiaChiGiaoHang NVARCHAR(255),
    TinhTrangThanhToan NVARCHAR(50), 
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
)
GO

CREATE TABLE ChiTietDonHang (
    MaChiTietDonHang INT PRIMARY KEY IDENTITY(1,1),
    MaDonHang INT,
    MaSanPham INT,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL CHECK (DonGia >= 0),
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
)
GO

CREATE TABLE ThanhToan (
    MaThanhToan INT PRIMARY KEY IDENTITY(1,1),
    MaDonHang INT,
    NgayThanhToan DATETIME DEFAULT GETDATE(),
    PhuongThucThanhToan NVARCHAR(50),
    SoTien DECIMAL(18, 2) NOT NULL CHECK (SoTien > 0),
    TinhTrangThanhToan NVARCHAR(50), 
    FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang)
)
GO

CREATE TABLE DanhGiaSanPham (
    MaDanhGia INT PRIMARY KEY IDENTITY(1,1),
    MaSanPham INT,
    MaKhachHang INT,
    SoSao INT CHECK (SoSao >= 1 AND SoSao <= 5),
    NoiDungDanhGia NVARCHAR(1000),
    NgayDanhGia DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang)
)
GO

CREATE TABLE NhaCungCap (
    MaNhaCungCap INT PRIMARY KEY IDENTITY(1,1),
    TenNhaCungCap NVARCHAR(255) NOT NULL,
    DiaChi NVARCHAR(255),
    DienThoai NVARCHAR(20),
    Email NVARCHAR(255)
)
GO

CREATE TABLE DonDatHang (
    MaDonDatHang INT PRIMARY KEY IDENTITY(1,1),
    MaNhaCungCap INT,
    NgayDatHang DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TinhTrang NVARCHAR(50),
    FOREIGN KEY (MaNhaCungCap) REFERENCES NhaCungCap(MaNhaCungCap)
)
GO

CREATE TABLE ChiTietDonDatHang (
    MaChiTietDonDatHang INT PRIMARY KEY IDENTITY(1,1),
    MaDonDatHang INT,
    MaSanPham INT,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 2) NOT NULL CHECK (DonGia >= 0),
    FOREIGN KEY (MaDonDatHang) REFERENCES DonDatHang(MaDonDatHang),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
)
GO


CREATE TABLE LichSuHoatDong (
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(100),
    VaiTro NVARCHAR(100),
    HanhDong NVARCHAR(255),
    NoiDung NVARCHAR(1000),
    NgayThucHien DATETIME DEFAULT GETDATE()
)
GO

CREATE TABLE VaiTro (
    MaVaiTro INT PRIMARY KEY IDENTITY(1,1),
    TenVaiTro NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(500)
)
GO

CREATE TABLE TaiKhoanQuanTri (
    MaTaiKhoan INT PRIMARY KEY IDENTITY(1,1),
    TenDangNhap NVARCHAR(100) NOT NULL UNIQUE,
    MatKhauHash NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(255),
    Email NVARCHAR(255) UNIQUE,
    MaVaiTro INT,
    HoatDong BIT DEFAULT 1,
    FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro)
)
GO

CREATE TABLE Quyen (
    MaQuyen INT PRIMARY KEY IDENTITY(1,1),
    TenQuyen NVARCHAR(100) NOT NULL UNIQUE,
    MoTa NVARCHAR(500)
)
GO

CREATE TABLE VaiTro_Quyen (
    MaVaiTro INT,
    MaQuyen INT,
    PRIMARY KEY (MaVaiTro, MaQuyen),
    FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro),
    FOREIGN KEY (MaQuyen) REFERENCES Quyen(MaQuyen)
)
GO


ALTER TABLE DonHang ADD MaNhanVienDuyet INT
GO
ALTER TABLE DonHang ADD CONSTRAINT FK_DonHang_NhanVien FOREIGN KEY (MaNhanVienDuyet) REFERENCES TaiKhoanQuanTri(MaTaiKhoan)
GO
ALTER TABLE DonDatHang ADD MaNhanVienTao INT
GO
ALTER TABLE DonDatHang ADD CONSTRAINT FK_DonDatHang_NhanVien FOREIGN KEY (MaNhanVienTao) REFERENCES TaiKhoanQuanTri(MaTaiKhoan)
GO


INSERT INTO DanhMuc (TenDanhMuc, MoTa) VALUES 
(N'Điện thoại thông minh', N'Điện thoại thông minh với các tính năng hiện đại'),
(N'Máy tính bảng', N'Máy tính bảng phục vụ học tập và công việc'),
(N'Laptop', N'Laptop các thương hiệu nổi tiếng phục vụ công việc và giải trí'),
(N'Phụ kiện điện thoại', N'Phụ kiện đi kèm cho các dòng điện thoại và máy tính bảng'),
(N'Đồng hồ thông minh', N'Đồng hồ thông minh kết nối với điện thoại để theo dõi sức khỏe')
GO

INSERT INTO ThuongHieu (TenThuongHieu, MoTa) VALUES 
(N'Apple', N'Apple - Thương hiệu nổi tiếng với các sản phẩm cao cấp'),
(N'Samsung', N'Samsung - Thương hiệu điện tử hàng đầu'),
(N'Xiaomi', N'Xiaomi - Thương hiệu điện tử giá cả phải chăng'),
(N'Sony', N'Sony - Thương hiệu với các sản phẩm âm thanh và điện tử nổi bật'),
(N'Huawei', N'Huawei - Thương hiệu smartphone và thiết bị điện tử từ Trung Quốc')
GO

INSERT INTO SanPham (TenSanPham, GiaTien, SoLuongTon, MoTa, MaDanhMuc, MaThuongHieu) VALUES 
(N'iPhone 13 Pro Max', 34990000, 50, N'iPhone 13 Pro Max mới nhất của Apple', 1, 1),
(N'Samsung Galaxy S22', 21990000, 70, N'Điện thoại Samsung Galaxy S22 với camera chất lượng', 1, 2),
(N'Xiaomi Mi 11', 12990000, 100, N'Điện thoại Xiaomi Mi 11, hiệu năng tốt, giá hợp lý', 1, 3),
(N'iPad Pro 11 inch', 23990000, 60, N'Máy tính bảng iPad Pro 11 inch với màn hình tuyệt đẹp', 2, 1),
(N'Samsung Galaxy Tab S7', 17990000, 80, N'Máy tính bảng Galaxy Tab S7 của Samsung', 2, 2),
(N'Macbook Pro 13 inch', 44990000, 30, N'Laptop Macbook Pro 13 inch với hiệu năng mạnh mẽ', 3, 1),
(N'Dell XPS 13', 22990000, 40, N'Laptop Dell XPS 13, siêu nhẹ và mạnh mẽ', 3, 2),
(N'Sony WH-1000XM4', 7990000, 150, N'Tai nghe Sony WH-1000XM4, chống ồn tuyệt vời', 4, 4),
(N'Apple Watch Series 7', 9990000, 200, N'Đồng hồ thông minh Apple Watch Series 7', 5, 1),
(N'Samsung Galaxy Watch 4', 7990000, 100, N'Đồng hồ thông minh Samsung Galaxy Watch 4', 5, 2)
GO

INSERT INTO KhachHang (HoTen, Email, DienThoai, DiaChi) VALUES 
(N'Nguyễn Văn A', 'nguyenvana@gmail.com', '0901234567', N'Hà Nội'),
(N'Trần Thị B', 'tranb@gmail.com', '0912345678', N'Hồ Chí Minh'),
(N'Lê Quang C', 'lequangc@gmail.com', '0923456789', N'Đà Nẵng'),
(N'Phan Thị D', 'phanthid@gmail.com', '0934567890', N'Cần Thơ'),
(N'Bùi Minh E', 'buiminhe@gmail.com', '0945678901', N'Hải Phòng')
GO

INSERT INTO DonHang (MaKhachHang, TongTien, TinhTrangDonHang, DiaChiGiaoHang, TinhTrangThanhToan) VALUES 
(1, 34990000, N'Đang xử lý', N'Hà Nội', N'Chưa thanh toán'),
(2, 17990000, N'Đã giao', N'Hồ Chí Minh', N'Đã thanh toán'),
(3, 12990000, N'Đang xử lý', N'Đà Nẵng', N'Chưa thanh toán'),
(4, 23990000, N'Đang xử lý', N'Cần Thơ', N'Chưa thanh toán'),
(5, 22990000, N'Đã giao', N'Hải Phòng', N'Đã thanh toán')
GO

INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGia) VALUES 
(1, 1, 1, 34990000),
(2, 2, 1, 21990000),
(3, 3, 1, 12990000),
(4, 4, 1, 23990000),
(5, 5, 1, 22990000)
GO

INSERT INTO ThanhToan (MaDonHang, PhuongThucThanhToan, SoTien, TinhTrangThanhToan) VALUES 
(1, N'Thẻ tín dụng', 34990000, N'Đang xử lý'),
(2, N'Ví điện tử', 17990000, N'Thành công'),
(3, N'Chuyển khoản', 12990000, N'Đang xử lý'),
(4, N'Thẻ tín dụng', 23990000, N'Chưa thanh toán'),
(5, N'Ví điện tử', 22990000, N'Thành công')
GO

INSERT INTO DanhGiaSanPham (MaSanPham, MaKhachHang, SoSao, NoiDungDanhGia) VALUES 
(1, 1, 5, N'Sản phẩm tuyệt vời! Chất lượng không có gì để chê.'),
(2, 2, 4, N'Sản phẩm tốt nhưng thiết kế có thể đẹp hơn.'),
(3, 3, 4, N'Màn hình sắc nét, hiệu năng ổn nhưng giá hơi cao.'),
(4, 4, 5, N'Màn hình tuyệt vời, máy chạy mượt mà, rất hài lòng!'),
(5, 5, 3, N'Chất lượng khá tốt nhưng giá hơi cao, cần cải thiện pin.')
GO

INSERT INTO NhaCungCap (TenNhaCungCap, DiaChi, DienThoai, Email) VALUES 
(N'Apple Inc.', 'Cupertino, California, USA', '1800-1234', 'apple@apple.com'),
(N'Samsung Electronics', 'Seoul, South Korea', '1800-5678', 'samsung@samsung.com'),
(N'Xiaomi Inc.', 'Beijing, China', '1800-1111', 'xiaomi@xiaomi.com'),
(N'Sony Corporation', 'Tokyo, Japan', '1800-2222', 'sony@sony.com'),
(N'Huawei Technologies', 'Shenzhen, China', '1800-3333', 'huawei@huawei.com')
GO

INSERT INTO DonDatHang (MaNhaCungCap, TongTien, TinhTrang) VALUES 
(1, 500000000, N'Đang xử lý'),
(2, 350000000, N'Đã nhận'),
(3, 300000000, N'Đã nhận'),
(4, 450000000, N'Đang xử lý'),
(5, 600000000, N'Đang xử lý')
GO

INSERT INTO ChiTietDonDatHang (MaDonDatHang, MaSanPham, SoLuong, DonGia) VALUES 
(1, 1, 100, 34990000),
(2, 2, 70, 21990000),
(3, 3, 150, 12990000),
(4, 4, 60, 23990000),
(5, 5, 40, 22990000)
GO

INSERT INTO VaiTro (TenVaiTro, MoTa) VALUES
(N'Admin', N'Quản trị viên cao nhất, có toàn bộ quyền'),
(N'NhanVienKho', N'Quản lý sản phẩm và nhà cung cấp'),
(N'NhanVienBanHang', N'Quản lý đơn hàng và khách hàng'),
(N'NhanVienKeToan', N'Quản lý tài chính, thanh toán'),
(N'NhanVienCSSK', N'Chăm sóc khách hàng, quản lý đánh giá')
GO

INSERT INTO TaiKhoanQuanTri (TenDangNhap, MatKhauHash, HoTen, Email, MaVaiTro) VALUES
(N'admin_nhomtruong', 'hash_admin', N'Tên Nhóm Trưởng', 'nhomtruong@email.com', 1),
(N'user_kho1', 'hash_kho', N'Nhân Viên Kho', 'kho@email.com', 2),
(N'user_banhang1', 'hash_banhang', N'Nhân Viên Bán Hàng', 'banhang@email.com', 3),
(N'user_ketoan1', 'hash_ketoan', N'Nhân Viên Kế Toán', 'ketoan@email.com', 4),
(N'user_cssk1', 'hash_cssk', N'Nhân Viên CSSK', 'cssk@email.com', 5)
GO

INSERT INTO Quyen (TenQuyen, MoTa) VALUES
('QL_SanPham_Xem', N'Xem danh sách sản phẩm'),
('QL_SanPham_Them', N'Thêm sản phẩm mới'),
('QL_SanPham_Sua', N'Sửa thông tin sản phẩm'),
('QL_SanPham_Xoa', N'Xóa sản phẩm'),
('QL_DonHang_Xem', N'Xem danh sách đơn hàng'),
('QL_DonHang_Duyet', N'Duyệt/Xử lý đơn hàng'),
('QL_TaiKhoan_Xem', N'Xem danh sách tài khoản quản trị'),
('QL_TaiKhoan_PhanQuyen', N'Phân quyền tài khoản quản trị')
GO

INSERT INTO VaiTro_Quyen (MaVaiTro, MaQuyen) VALUES
(1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8),
(2, 1), (2, 2), (2, 3), 
(3, 1), (3, 5), (3, 6), 
(4, 5),
(5, 1), (5, 5)
GO


-- Trigger tự động cập nhật tổng tiền đơn hàng khi chi tiết thay đổi
CREATE TRIGGER trg_CapNhatTongTienDonHang
ON ChiTietDonHang
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE DonHang
    SET TongTien = ISNULL((SELECT SUM(DonGia * SoLuong) FROM ChiTietDonHang WHERE MaDonHang = DonHang.MaDonHang), 0)
    WHERE MaDonHang IN (SELECT MaDonHang FROM inserted) OR MaDonHang IN (SELECT MaDonHang FROM deleted)
END
GO

-- Proc demo transaction locking
CREATE PROCEDURE sp_Admin_Demo_Locking
    @MaSanPham INT,
    @GiaMoi DECIMAL(18,2)
AS
BEGIN
    BEGIN TRANSACTION
        UPDATE SanPham 
        SET GiaTien = @GiaMoi 
        WHERE MaSanPham = @MaSanPham
        
        WAITFOR DELAY '00:00:15'
    COMMIT TRANSACTION
END
GO
--  ADMIN

-- Hàm thống kê doanh thu theo ngày
CREATE FUNCTION fn_Admin_ThongKeDoanhThu (@TuNgay DATE, @DenNgay DATE)
RETURNS @BaoCao TABLE (
    Ngay DATE,
    SoDonHang INT,
    TongDoanhThu DECIMAL(18,2)
)
AS
BEGIN
    INSERT INTO @BaoCao
    SELECT CAST(NgayDatHang AS DATE), COUNT(MaDonHang), SUM(TongTien)
    FROM DonHang
    WHERE NgayDatHang BETWEEN @TuNgay AND @DenNgay
    GROUP BY CAST(NgayDatHang AS DATE)
    RETURN
END
GO

-- Trigger Audit thay đổi tài khoản
CREATE TRIGGER trg_Admin_AuditTaiKhoan
ON TaiKhoanQuanTri
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
    SELECT SYSTEM_USER, 'Admin', 'Thay đổi tài khoản', 
           CONCAT(N'Đã tác động vào UserID: ', d.MaTaiKhoan, N' - ', d.TenDangNhap)
    FROM deleted d
END
GO

-- Proc tạo tài khoản an toàn
CREATE PROCEDURE sp_Admin_TaoTaiKhoan_AnToan
    @TenDangNhap NVARCHAR(50),
    @MatKhau NVARCHAR(50),
    @HoTen NVARCHAR(100),
    @Email NVARCHAR(100),
    @MaVaiTro INT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF EXISTS (SELECT 1 FROM TaiKhoanQuanTri WHERE TenDangNhap = @TenDangNhap)
        BEGIN
            ROLLBACK TRANSACTION;
            PRINT N'Lỗi: Tên đăng nhập đã tồn tại!';
            RETURN;
        END

        INSERT INTO TaiKhoanQuanTri (TenDangNhap, MatKhauHash, HoTen, Email, MaVaiTro)
        VALUES (@TenDangNhap, @MatKhau, @HoTen, @Email, @MaVaiTro);

        DECLARE @NewUserID INT = SCOPE_IDENTITY();

        INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
        VALUES (SYSTEM_USER, 'Admin', 'Tạo User Mới', CONCAT(N'Đã tạo user: ', @TenDangNhap, N' với RoleID: ', @MaVaiTro));

        IF @Email NOT LIKE '%@%'
        BEGIN
             RAISERROR(N'Email không hợp lệ, hủy thao tác!', 16, 1);
        END

        COMMIT TRANSACTION;
        PRINT N'Thành công: Đã tạo tài khoản ID ' + CAST(@NewUserID AS NVARCHAR);
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        DECLARE @ErrorMessage NVARCHAR(4000);
        SELECT @ErrorMessage = ERROR_MESSAGE();
        RAISERROR(@ErrorMessage, 16, 1);
    END CATCH
END
GO

--  KHO (QUẢN LÝ SẢN PHẨM & TỒN KHO)

-- Proc cập nhật thông tin sản phẩm
CREATE PROCEDURE sp_UpdateSanPham
    @MaSanPham INT,
    @TenSanPham NVARCHAR(255),
    @GiaTien DECIMAL(18, 2),
    @MaDanhMuc INT,
    @MaThuongHieu INT,
    @SoLuongTon INT 
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE SanPham
        SET 
            TenSanPham = @TenSanPham,
            GiaTien = @GiaTien,
            MaDanhMuc = @MaDanhMuc,
            MaThuongHieu = @MaThuongHieu,
            SoLuongTon = @SoLuongTon 
        WHERE MaSanPham = @MaSanPham;
    END TRY
    BEGIN CATCH
        THROW; 
    END CATCH
END
GO

-- Trigger cập nhật số lượng tồn kho 
CREATE TRIGGER trg_CapNhatTonKhoKhiNhap
ON DonDatHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 
               FROM inserted i
               INNER JOIN deleted d ON i.MaDonDatHang = d.MaDonDatHang
               WHERE i.TinhTrang = N'Đã nhận' 
                 AND d.TinhTrang <> N'Đã nhận') 
    BEGIN
        UPDATE sp
        SET SoLuongTon = sp.SoLuongTon + ctdh.SoLuong
        FROM SanPham sp
        INNER JOIN ChiTietDonDatHang ctdh ON sp.MaSanPham = ctdh.MaSanPham
        INNER JOIN inserted i ON ctdh.MaDonDatHang = i.MaDonDatHang;
        INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
        SELECT 
            SYSTEM_USER, 
            N'NhanVienKho', 
            N'Nhập kho tự động', 
            CONCAT(N'Đã tăng tồn kho cho Đơn đặt hàng ID: ', i.MaDonDatHang)
        FROM inserted i;

    END
END
GO

-- Hàm tính tổng tiền đơn hàng (Sử dụng để tính toán nhanh)
CREATE FUNCTION fn_TinhTongTienDonHang (@MaDonHang INT)
RETURNS DECIMAL(18, 2)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18, 2);
    SELECT @TongTien = ISNULL(SUM(DonGia * SoLuong), 0)
    FROM ChiTietDonHang
    WHERE MaDonHang = @MaDonHang;
    RETURN @TongTien;
END
GO

-- BÁN HÀNG (QUẢN LÝ ĐƠN HÀNG)


-- Trigger ghi log khi duyệt đơn hàng
CREATE TRIGGER trg_BanHang_AuditDuyetDonHang
ON DonHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
    SELECT 
        SYSTEM_USER,
        N'NVBanHang',
        N'Duyệt đơn hàng',
        CONCAT(
            N'Đơn hàng ID ', d.MaDonHang,
            N' của khách hàng ID ', d.MaKhachHang,
            N' chuyển trạng thái từ "', d.TinhTrangDonHang,
            N'" sang "', i.TinhTrangDonHang, N'".'
        )
    FROM deleted d
    JOIN inserted i ON d.MaDonHang = i.MaDonHang
    WHERE d.TinhTrangDonHang <> i.TinhTrangDonHang;
END
GO

-- Proc thêm chi tiết đơn hàng (Có kiểm tra giá và tồn tại)
CREATE PROCEDURE sp_BanHang_ThemChiTietDonHang
    @MaDonHang INT,
    @MaSanPham INT,
    @SoLuong INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @SoLuong <= 0
    BEGIN
        RAISERROR(N'Số lượng phải > 0!', 16, 1);
        RETURN;
    END

    DECLARE @DonGia DECIMAL(18,2);
    SELECT @DonGia = GiaTien FROM SanPham WHERE MaSanPham = @MaSanPham;

    IF @DonGia IS NULL
    BEGIN
        RAISERROR(N'Sản phẩm không tồn tại!', 16, 1);
        RETURN;
    END

    INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGia)
    VALUES (@MaDonHang, @MaSanPham, @SoLuong, @DonGia);

    INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
    VALUES (SYSTEM_USER, N'NVBanHang', N'Thêm chi tiết đơn hàng',
            CONCAT(N'Đơn hàng ID ', @MaDonHang, 
                   N' thêm sản phẩm ID ', @MaSanPham,
                   N' số lượng ', @SoLuong));
END
GO

-- Proc xem toàn bộ đơn hàng kèm tên khách
CREATE PROCEDURE sp_BanHang_XemToanBoDonHang
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        dh.MaDonHang,
        kh.HoTen AS TenKhachHang,
        dh.NgayDatHang,
        dh.TongTien,
        dh.TinhTrangDonHang,
        dh.TinhTrangThanhToan
    FROM DonHang dh
    JOIN KhachHang kh ON dh.MaKhachHang = kh.MaKhachHang
    ORDER BY dh.NgayDatHang DESC;
END
GO

-- Hàm lọc đơn chưa thanh toán
CREATE FUNCTION fn_BanHang_DonChuaThanhToan (@MaKhachHang INT)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        MaDonHang, NgayDatHang, TongTien, TinhTrangThanhToan
    FROM DonHang
    WHERE MaKhachHang = @MaKhachHang
      AND TinhTrangThanhToan = N'Chưa thanh toán'
);
GO

-- KẾ TOÁN (QUẢN LÝ THANH TOÁN & DOANH THU)

-- Trigger đồng bộ trạng thái thanh toán từ bảng ThanhToan -> DonHang
CREATE TRIGGER trg_CapNhatTinhTrangThanhToan
ON ThanhToan
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE DonHang
    SET TinhTrangThanhToan = 
        CASE 
            WHEN t.TinhTrangThanhToan = N'Thành công' THEN N'Đã thanh toán'
            WHEN t.TinhTrangThanhToan = N'Đang xử lý' THEN N'Đang thanh toán'
            ELSE N'Chưa thanh toán'
        END
    FROM DonHang dh
    JOIN inserted t ON dh.MaDonHang = t.MaDonHang;
END;
GO

-- Proc thêm thanh toán (Kiểm tra trùng lặp)
CREATE PROCEDURE sp_ThemThanhToan_KeToan
    @MaDonHang INT,
    @PhuongThuc NVARCHAR(50),
    @SoTien DECIMAL(18,2),
    @TinhTrang NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    IF NOT EXISTS (SELECT 1 FROM DonHang WHERE MaDonHang = @MaDonHang)
    BEGIN
        PRINT N'❌ Đơn hàng không tồn tại!';
        RETURN;
    END
   
    IF EXISTS (SELECT 1 FROM DonHang WHERE MaDonHang = @MaDonHang AND TinhTrangThanhToan = N'Đã thanh toán')
    BEGIN
        PRINT N'❌ Đơn hàng đã thanh toán, không thể thêm thanh toán mới.';
        RETURN;
    END

    INSERT INTO ThanhToan (MaDonHang, PhuongThucThanhToan, SoTien, TinhTrangThanhToan)
    VALUES (@MaDonHang, @PhuongThuc, @SoTien, @TinhTrang);

    PRINT N'✅ Thêm thanh toán thành công!';
END;
GO

-- Hàm tính tổng tiền thực thu của đơn hàng
CREATE FUNCTION fn_TongTienThanhToan(@MaDonHang INT)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18,2);
    SELECT @TongTien = SUM(SoTien)
    FROM ThanhToan
    WHERE MaDonHang = @MaDonHang
      AND TinhTrangThanhToan = N'Thành công';
    RETURN ISNULL(@TongTien, 0);
END;
GO

-- Proc báo cáo thanh toán theo tháng
CREATE PROCEDURE sp_BaoCaoThanhToan_TheoThang
    @Nam INT,
    @Thang INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        dh.MaDonHang,
        kh.HoTen AS KhachHang,
        SUM(tt.SoTien) AS TongTienThanhToan,
        MAX(tt.NgayThanhToan) AS NgayCuoiThanhToan
    FROM ThanhToan tt
    JOIN DonHang dh ON tt.MaDonHang = dh.MaDonHang
    JOIN KhachHang kh ON dh.MaKhachHang = kh.MaKhachHang
    WHERE MONTH(tt.NgayThanhToan) = @Thang AND YEAR(tt.NgayThanhToan) = @Nam
          AND tt.TinhTrangThanhToan = N'Thành công'
    GROUP BY dh.MaDonHang, kh.HoTen
    ORDER BY TongTienThanhToan DESC;
END;
GO


-- CSSK (CHĂM SÓC KHÁCH HÀNG)


-- Trigger ghi log khi xóa đánh giá
CREATE TRIGGER trg_CSSK_AuditDanhGiaXoa
ON DanhGiaSanPham
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO LichSuHoatDong (TenDangNhap, VaiTro, HanhDong, NoiDung)
    SELECT 
        SYSTEM_USER, 
        N'NVCSSK', 
        N'Xóa đánh giá sản phẩm',
        CONCAT(N'Xóa đánh giá ID ', d.MaDanhGia, 
               N' của khách hàng ID ', d.MaKhachHang, 
               N' - Sản phẩm ID ', d.MaSanPham,
               N' (', d.SoSao, N' sao)')
    FROM deleted d;
END
GO

-- Procedure xem đơn hàng của khách (để hỗ trợ tư vấn)
CREATE PROCEDURE sp_CSSK_XemDonHangKhachHang
    @MaKhachHang INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE MaKhachHang = @MaKhachHang)
    BEGIN
        RAISERROR(N'Khách hàng không tồn tại!', 16, 1);
        RETURN;
    END
    SELECT 
        MaDonHang, NgayDatHang, TongTien, TinhTrangDonHang, 
        TinhTrangThanhToan, DiaChiGiaoHang
    FROM DonHang 
    WHERE MaKhachHang = @MaKhachHang
    ORDER BY NgayDatHang DESC;
END
GO

-- Hàm lọc đánh giá tốt (>= 3 sao)
CREATE FUNCTION fn_CSSK_DanhGiaTot_Hon_3Sao (@MaKhachHang INT)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        dg.MaDanhGia, dg.MaSanPham, sp.TenSanPham, dg.SoSao, 
        dg.NoiDungDanhGia, dg.NgayDanhGia,
        CASE WHEN dg.SoSao = 5 THEN N'Rất hài lòng'
             WHEN dg.SoSao = 4 THEN N'Hài lòng'
             WHEN dg.SoSao = 3 THEN N'Bình thường' END AS MucDoHaiLong
    FROM DanhGiaSanPham dg
    INNER JOIN SanPham sp ON dg.MaSanPham = sp.MaSanPham
    WHERE dg.MaKhachHang = @MaKhachHang AND dg.SoSao >= 3
);
GO

-- Hàm lọc đánh giá xấu (< 3 sao)
CREATE FUNCTION fn_CSSK_DanhGiaXau_Duoi_3Sao (@MaKhachHang INT)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        dg.MaDanhGia, dg.MaSanPham, sp.TenSanPham, dg.SoSao, 
        dg.NoiDungDanhGia, dg.NgayDanhGia,
        CASE WHEN dg.SoSao = 2 THEN N'Không hài lòng'
             WHEN dg.SoSao = 1 THEN N'Rất không hài lòng' END AS MucDoHaiLong
    FROM DanhGiaSanPham dg
    INNER JOIN SanPham sp ON dg.MaSanPham = sp.MaSanPham
    WHERE dg.MaKhachHang = @MaKhachHang AND dg.SoSao < 3
);
GO


-- BẢO MẬT & PHÂN QUYỀN (SECURITY)


USE master
GO

-- 1. Tạo Login (Tài khoản cấp Server)
IF NOT EXISTS (SELECT * FROM sys.sql_logins WHERE name = 'login_admin')
    CREATE LOGIN login_admin WITH PASSWORD = N'admin@', DEFAULT_DATABASE = CuaHangDienThoai
IF NOT EXISTS (SELECT * FROM sys.sql_logins WHERE name = 'login_kho')
    CREATE LOGIN login_kho WITH PASSWORD = N'123', DEFAULT_DATABASE = CuaHangDienThoai
IF NOT EXISTS (SELECT * FROM sys.sql_logins WHERE name = 'login_banhang')
    CREATE LOGIN login_banhang WITH PASSWORD = N'123', DEFAULT_DATABASE = CuaHangDienThoai
IF NOT EXISTS (SELECT * FROM sys.sql_logins WHERE name = 'login_ketoan')
    CREATE LOGIN login_ketoan WITH PASSWORD = N'123', DEFAULT_DATABASE = CuaHangDienThoai
IF NOT EXISTS (SELECT * FROM sys.sql_logins WHERE name = 'login_cssk')
    CREATE LOGIN login_cssk WITH PASSWORD = N'123', DEFAULT_DATABASE = CuaHangDienThoai
GO

USE CuaHangDienThoai
GO


CREATE ROLE role_QuanTriVien
CREATE ROLE role_NVKho
CREATE ROLE role_NVBanHang
CREATE ROLE role_NVKeToan
CREATE ROLE role_NVCSSK
GO

alter 

GRANT CONTROL TO role_QuanTriVien
GO

-- Quyền cho KHO
GRANT SELECT, INSERT, UPDATE ON SanPham TO role_NVKho
GRANT SELECT, INSERT, UPDATE ON NhaCungCap TO role_NVKho
GRANT SELECT, INSERT, UPDATE ON DonDatHang TO role_NVKho
GRANT SELECT, INSERT, UPDATE ON ChiTietDonDatHang TO role_NVKho
GRANT SELECT, INSERT, UPDATE ON DanhMuc TO role_NVKho
GRANT SELECT, INSERT, UPDATE ON ThuongHieu TO role_NVKho
GRANT SELECT ON LichSuHoatDong TO role_NVKho
DENY SELECT ON KhachHang TO role_NVKho
DENY SELECT ON DonHang TO role_NVKho
-- Quyền chạy Proc/Func của Kho
GRANT EXECUTE ON sp_UpdateSanPham TO role_NVKho;
GRANT INSERT, UPDATE, DELETE ON ChiTietDonHang TO role_NVKho; 
GRANT EXECUTE ON fn_TinhTongTienDonHang TO role_NVKho;
GO

-- Quyền cho BÁN HÀNG
GRANT SELECT, UPDATE ON DonHang TO role_NVBanHang
GRANT SELECT, INSERT ON ChiTietDonHang TO role_NVBanHang
GRANT SELECT, INSERT, UPDATE ON KhachHang TO role_NVBanHang
GRANT SELECT ON SanPham TO role_NVBanHang
DENY INSERT, UPDATE, DELETE ON SanPham TO role_NVBanHang
DENY SELECT ON DonDatHang TO role_NVBanHang
-- Quyền chạy Proc/Func của Bán Hàng
GRANT EXECUTE ON sp_BanHang_ThemChiTietDonHang TO role_NVBanHang
GRANT EXECUTE ON sp_BanHang_XemToanBoDonHang   TO role_NVBanHang
GRANT SELECT  ON fn_BanHang_DonChuaThanhToan   TO role_NVBanHang
GO

-- Quyền cho KẾ TOÁN
GRANT SELECT ON DonHang TO role_NVKeToan
GRANT SELECT ON ChiTietDonHang TO role_NVKeToan
GRANT SELECT, INSERT, UPDATE ON ThanhToan TO role_NVKeToan
GRANT SELECT ON DonDatHang TO role_NVKeToan
DENY INSERT, UPDATE, DELETE ON SanPham TO role_NVKeToan
-- Quyền chạy Proc/Func của Kế Toán
GRANT EXECUTE ON dbo.fn_TongTienThanhToan TO role_NVKeToan;
GRANT EXECUTE ON dbo.sp_ThemThanhToan_KeToan TO role_NVKeToan;
GRANT EXECUTE ON dbo.sp_BaoCaoThanhToan_TheoThang TO role_NVKeToan;
GO

-- Quyền cho CSSK
GRANT SELECT, UPDATE ON KhachHang TO role_NVCSSK
GRANT SELECT, DELETE ON DanhGiaSanPham TO role_NVCSSK
GRANT SELECT ON DonHang TO role_NVCSSK
DENY SELECT ON NhaCungCap TO role_NVCSSK
-- Quyền chạy Proc/Func của CSSK
GRANT EXECUTE ON sp_CSSK_XemDonHangKhachHang           TO role_NVCSSK
GRANT SELECT ON fn_CSSK_DanhGiaTot_Hon_3Sao           TO role_NVCSSK
GRANT SELECT ON fn_CSSK_DanhGiaXau_Duoi_3Sao          TO role_NVCSSK
GRANT SELECT ON LichSuHoatDong TO role_NVCSSK
GO

--Tạo User và gán vào Role

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'user_admin')
    CREATE USER user_admin FOR LOGIN login_admin
ALTER ROLE role_QuanTriVien ADD MEMBER user_admin

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'user_kho')
    CREATE USER user_kho FOR LOGIN login_kho
ALTER ROLE role_NVKho ADD MEMBER user_kho

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'user_banhang')
    CREATE USER user_banhang FOR LOGIN login_banhang
ALTER ROLE role_NVBanHang ADD MEMBER user_banhang

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'user_ketoan')
    CREATE USER user_ketoan FOR LOGIN login_ketoan
ALTER ROLE role_NVKeToan ADD MEMBER user_ketoan

IF NOT EXISTS (SELECT * FROM sys.database_principals WHERE name = 'user_cssk')
    CREATE USER user_cssk FOR LOGIN login_cssk
ALTER ROLE role_NVCSSK ADD MEMBER user_cssk
GO



ALTER ROLE role_NVKho ADD MEMBER user_ketoan
GO

USE master;
GO
CREATE LOGIN BinhTQ WITH PASSWORD = N'123'; 
GO
USE CuaHangDienThoai;
GO
CREATE USER nv_kho_01 FOR LOGIN nv_kho_01;
ALTER ROLE role_NVKho ADD MEMBER nv_kho_01; 
GO


INSERT INTO DanhGiaSanPham (MaSanPham, MaKhachHang, SoSao, NoiDungDanhGia, NgayDanhGia) VALUES
(1, 1, 5, N'Sản phẩm tuyệt vời! Chất lượng không có gì để chê.', '2025-12-01 12:38:46'),
(2, 1, 4, N'Sản phẩm tốt nhưng thiếu tế có thể đẹp hơn.', '2025-12-01 12:38:46'),
(3, 3, 4, N'Mạnh bình sắc nét, hiệu năng ổn nhưng giá hơi cao.', '2025-12-01 12:38:46'),
(4, 4, 5, N'Màn hình tuyệt vời, máy chạy mượt mà, rất hài lòng!', '2025-12-01 12:38:46');