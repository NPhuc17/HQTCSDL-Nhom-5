using System;
using System.Collections.Generic;
using CSKH_Vu.Models;
using Microsoft.EntityFrameworkCore;

namespace CSKH_Vu.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<KhachHang> KhachHang { get; set; } = null!;
    public virtual DbSet<DonHang> DonHang { get; set; } = null!;
    public virtual DbSet<DanhGiaSanPham> DanhGiaSanPham { get; set; } = null!;
    public virtual DbSet<LichSuHoatDong> LichSuHoatDong { get; set; } = null!;

 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DanhGiaSanPham>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia).HasName("PK__DanhGiaS__AA9515BF98DFEC50");

            entity.ToTable("DanhGiaSanPham", tb => tb.HasTrigger("trg_CSSK_AuditDanhGiaXoa"));

            entity.Property(e => e.NgayDanhGia).HasColumnType("datetime");
            entity.Property(e => e.NoiDungDanhGia).HasMaxLength(1000);

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.DanhGiaSanPhams)
                .HasForeignKey(d => d.MaKhachHang)
                .HasConstraintName("FK__DanhGiaSa__MaKha__31EC6D26");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DonHang__129584AD6A9BF446");

            entity.ToTable("DonHang", tb => tb.HasTrigger("trg_BanHang_AuditDuyetDonHang"));

            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(255);
            entity.Property(e => e.NgayDatHang).HasColumnType("datetime");
            entity.Property(e => e.TinhTrangDonHang).HasMaxLength(50);
            entity.Property(e => e.TinhTrangThanhToan).HasMaxLength(50);
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaKhachHangNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaKhachHang)
                .HasConstraintName("FK__DonHang__MaKhach__21B6055D");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.MaKhachHang).HasName("PK__KhachHan__88D2F0E5D4CE7FD4");

            entity.ToTable("KhachHang");

            entity.HasIndex(e => e.Email, "UQ__KhachHan__A9D1053444E96CC4").IsUnique();

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.DienThoai).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.HoTen).HasMaxLength(255);
            entity.Property(e => e.MatKhauHash).HasMaxLength(255);
            entity.Property(e => e.NgayDangKy).HasColumnType("datetime");
        });

        modelBuilder.Entity<LichSuHoatDong>(entity =>
        {
            entity.HasKey(e => e.MaLichSu).HasName("PK__LichSuHo__C443222A4219AB0C");

            entity.ToTable("LichSuHoatDong");

            entity.Property(e => e.HanhDong).HasMaxLength(255);
            entity.Property(e => e.NgayThucHien).HasColumnType("datetime");
            entity.Property(e => e.NoiDung).HasMaxLength(1000);
            entity.Property(e => e.TenDangNhap).HasMaxLength(100);
            entity.Property(e => e.VaiTro).HasMaxLength(100);
        });

        modelBuilder.Entity<DanhGiaTotViewModel>().HasNoKey();
        modelBuilder.Entity<DanhGiaXauViewModel>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
