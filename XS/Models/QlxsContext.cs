using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace XS.Models;

public partial class QlxsContext : DbContext
{
    public QlxsContext()
    {
    }

    public QlxsContext(DbContextOptions<QlxsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DanhMucMien> DanhMucMiens { get; set; }

    public virtual DbSet<KetQuaXoSo> KetQuaXoSos { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DanhMucMien>(entity =>
        {
            entity.HasKey(e => e.Mien).HasName("PK__danh_muc__7C218883C8AA1508");

            entity.ToTable("danh_muc_mien");

            entity.Property(e => e.Mien)
                .HasMaxLength(50)
                .HasColumnName("mien");
        });

        modelBuilder.Entity<KetQuaXoSo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ket_qua___3213E83F498CE540");

            entity.ToTable("ket_qua_xo_so");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Giai)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("giai");
            entity.Property(e => e.Mien)
                .HasMaxLength(50)
                .HasColumnName("mien");
            entity.Property(e => e.NgayQuay).HasColumnName("ngay_quay");
            entity.Property(e => e.SoTrung)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("so_trung");
            entity.Property(e => e.Thu)
                .HasMaxLength(20)
                .HasColumnName("thu");
            entity.Property(e => e.Tinh)
                .HasMaxLength(100)
                .HasColumnName("tinh");

            entity.HasOne(d => d.MienNavigation).WithMany(p => p.KetQuaXoSos)
                .HasForeignKey(d => d.Mien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kqxs_mien");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__khach_ha__3213E83F5F6EAF1C");

            entity.ToTable("khach_hang");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GioMua)
                .HasPrecision(0)
                .HasDefaultValueSql("(CONVERT([time](0),getdate()))")
                .HasColumnName("gio_mua");
            entity.Property(e => e.Mien)
                .HasMaxLength(50)
                .HasColumnName("mien");
            entity.Property(e => e.NgayMua)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("ngay_mua");
            entity.Property(e => e.NoiDung)
                .HasMaxLength(255)
                .HasColumnName("noi_dung");
            entity.Property(e => e.SoDanh)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("so_danh");
            entity.Property(e => e.SoTien)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("so_tien");
            entity.Property(e => e.TenKhach)
                .HasMaxLength(100)
                .HasColumnName("ten_khach");
            entity.Property(e => e.Tinh)
                .HasMaxLength(100)
                .HasColumnName("tinh");

            entity.HasOne(d => d.MienNavigation).WithMany(p => p.KhachHangs)
                .HasForeignKey(d => d.Mien)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kh_mien");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
