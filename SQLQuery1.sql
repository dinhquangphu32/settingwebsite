create database QLXS
go

use QLXS
go

DROP TABLE IF EXISTS khach_hang;
DROP TABLE IF EXISTS ket_qua_xo_so;
DROP TABLE IF EXISTS danh_muc_mien;

-- BẢNG 1: Bảng chuẩn hóa 3 miền (Làm cầu nối Khóa ngoại)
CREATE TABLE danh_muc_mien (
    mien NVARCHAR(50) PRIMARY KEY
);

-- Nạp sẵn 3 miền chuẩn
INSERT INTO danh_muc_mien (mien) VALUES (N'Miền Bắc'), (N'Miền Trung'), (N'Miền Nam');

-- BẢNG 2: Bảng kết quả xổ số (Gắn chặt với danh_muc_mien)
CREATE TABLE ket_qua_xo_so (
    id INT IDENTITY(1,1) PRIMARY KEY,
    mien NVARCHAR(50) NOT NULL,
    ngay_quay DATE NOT NULL,
    thu NVARCHAR(20) NOT NULL,
    tinh NVARCHAR(100) NULL,             -- Miền Bắc để NULL, Trung/Nam điền tên tỉnh
    giai VARCHAR(10) NOT NULL,
    so_trung VARCHAR(6) NOT NULL,
    
    -- Ràng buộc khóa ngoại bắt buộc đúng tên miền
    CONSTRAINT fk_kqxs_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien)
);

-- BẢNG 3: Bảng khách hàng (Gắn chặt với danh_muc_mien và tối ưu cột để dò số)
CREATE TABLE khach_hang (
    id INT IDENTITY(1,1) PRIMARY KEY,
    ten_khach NVARCHAR(100) NOT NULL,
    mien NVARCHAR(50) NOT NULL,          -- Bắt buộc khớp với danh_muc_mien
    tinh NVARCHAR(100) NULL,             -- Bắt buộc nhập nếu là Nam/Trung; Miền Bắc để NULL
    so_danh VARCHAR(6) NOT NULL,         -- Tách riêng con số khách đánh (VD: '37', '864') để máy dò nhanh
    noi_dung NVARCHAR(255) NOT NULL,     -- Nội dung chi tiết (VD: N'Bao lô 2 số', N'Đầu đuôi')
    so_tien DECIMAL(15, 2) NOT NULL,
    ngay_mua DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    gio_mua TIME(0) NOT NULL DEFAULT CAST(GETDATE() AS TIME(0)),
    
    -- Ràng buộc khóa ngoại bắt buộc đúng tên miền
    CONSTRAINT fk_kh_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien),
    
    -- Ràng buộc khóa chặt ngày mua là ngày hiện tại
    CONSTRAINT chk_ngay_mua_hien_tai CHECK (ngay_mua = CAST(GETDATE() AS DATE)),
    
    -- Ràng buộc logic: Miền Bắc thì không cần tỉnh, Miền Nam/Trung bắt buộc phải có tỉnh
    CONSTRAINT chk_tinh_theo_mien CHECK (
        (mien = N'Miền Bắc' AND tinh IS NULL) OR 
        (mien IN (N'Miền Trung', N'Miền Nam') AND tinh IS NOT NULL)
    )
);

ALTER TABLE khach_hang DROP CONSTRAINT IF EXISTS chk_tinh_theo_mien;
ALTER TABLE khach_hang ADD CONSTRAINT chk_mien_bac_khong_tinh 
CHECK (mien <> N'Miền Bắc' OR tinh IS NULL);



-- Xóa bảng cũ nếu đã tạo
DROP TABLE IF EXISTS lich_dai_xsmn;
DROP TABLE IF EXISTS lich_dai;

-- Tạo bảng quy chuẩn lịch đài dùng chung cho cả Miền Nam & Miền Trung
CREATE TABLE lich_dai (
    mien NVARCHAR(50) NOT NULL,          -- N'Miền Nam' hoặc N'Miền Trung'
    thu NVARCHAR(20) NOT NULL,           -- N'Thứ 2' ... N'Chủ Nhật'
    thu_tu_cot INT NOT NULL,             -- 1: Đài chính, 2: Đài phụ, 3: Đài ba, 4: Đài 4 (Đài cuối)
    vi_tri_dai NVARCHAR(50) NOT NULL,
    tinh NVARCHAR(100) NOT NULL,
    PRIMARY KEY (mien, thu, thu_tu_cot),
    CONSTRAINT fk_lichdai_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien)
);

-- Nạp sẵn toàn bộ lịch cố định MIỀN NAM (22 lượt/tuần)
INSERT INTO lich_dai (mien, thu, thu_tu_cot, vi_tri_dai, tinh) VALUES
(N'Miền Nam', N'Thứ 2', 1, N'Đài chính', N'TP HCM'), (N'Miền Nam', N'Thứ 2', 2, N'Đài phụ', N'Đồng Tháp'), (N'Miền Nam', N'Thứ 2', 3, N'Đài ba', N'Cà Mau'),
(N'Miền Nam', N'Thứ 3', 1, N'Đài chính', N'Bến Tre'), (N'Miền Nam', N'Thứ 3', 2, N'Đài phụ', N'Vũng Tàu'), (N'Miền Nam', N'Thứ 3', 3, N'Đài ba', N'Bạc Liêu'),
(N'Miền Nam', N'Thứ 4', 1, N'Đài chính', N'Đồng Nai'), (N'Miền Nam', N'Thứ 4', 2, N'Đài phụ', N'Cần Thơ'), (N'Miền Nam', N'Thứ 4', 3, N'Đài ba', N'Sóc Trăng'),
(N'Miền Nam', N'Thứ 5', 1, N'Đài chính', N'Tây Ninh'), (N'Miền Nam', N'Thứ 5', 2, N'Đài phụ', N'An Giang'), (N'Miền Nam', N'Thứ 5', 3, N'Đài ba', N'Bình Thuận'),
(N'Miền Nam', N'Thứ 6', 1, N'Đài chính', N'Vĩnh Long'), (N'Miền Nam', N'Thứ 6', 2, N'Đài phụ', N'Bình Dương'), (N'Miền Nam', N'Thứ 6', 3, N'Đài ba', N'Trà Vinh'),
(N'Miền Nam', N'Thứ 7', 1, N'Đài chính', N'TP HCM'), (N'Miền Nam', N'Thứ 7', 2, N'Đài phụ', N'Long An'), (N'Miền Nam', N'Thứ 7', 3, N'Đài ba', N'Bình Phước'), (N'Miền Nam', N'Thứ 7', 4, N'Đài 4', N'Hậu Giang'),
(N'Miền Nam', N'Chủ Nhật', 1, N'Đài chính', N'Tiền Giang'), (N'Miền Nam', N'Chủ Nhật', 2, N'Đài phụ', N'Kiên Giang'), (N'Miền Nam', N'Chủ Nhật', 3, N'Đài ba', N'Đà Lạt');

-- Nạp sẵn toàn bộ lịch cố định MIỀN TRUNG (17 lượt/tuần)
INSERT INTO lich_dai (mien, thu, thu_tu_cot, vi_tri_dai, tinh) VALUES
(N'Miền Trung', N'Thứ 2', 1, N'Đài chính', N'Phú Yên'), (N'Miền Trung', N'Thứ 2', 2, N'Đài phụ', N'Huế'),
(N'Miền Trung', N'Thứ 3', 1, N'Đài chính', N'Đắk Lắk'), (N'Miền Trung', N'Thứ 3', 2, N'Đài phụ', N'Quảng Nam'),
(N'Miền Trung', N'Thứ 4', 1, N'Đài chính', N'Đà Nẵng'), (N'Miền Trung', N'Thứ 4', 2, N'Đài phụ', N'Khánh Hòa'),
(N'Miền Trung', N'Thứ 5', 1, N'Đài chính', N'Quảng Bình'), (N'Miền Trung', N'Thứ 5', 2, N'Đài phụ', N'Bình Định'), (N'Miền Trung', N'Thứ 5', 3, N'Đài ba', N'Quảng Trị'),
(N'Miền Trung', N'Thứ 6', 1, N'Đài chính', N'Gia Lai'), (N'Miền Trung', N'Thứ 6', 2, N'Đài phụ', N'Ninh Thuận'),
(N'Miền Trung', N'Thứ 7', 1, N'Đài chính', N'Đà Nẵng'), (N'Miền Trung', N'Thứ 7', 2, N'Đài phụ', N'Quảng Ngãi'), (N'Miền Trung', N'Thứ 7', 3, N'Đài ba', N'Đắk Nông'),
(N'Miền Trung', N'Chủ Nhật', 1, N'Đài chính', N'Khánh Hòa'), (N'Miền Trung', N'Chủ Nhật', 2, N'Đài phụ', N'Kon Tum'), (N'Miền Trung', N'Chủ Nhật', 3, N'Đài ba', N'Huế');
