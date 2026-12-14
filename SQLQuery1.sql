-- 1. Xóa các bảng cũ nếu đã tồn tại (xóa bảng con trước, bảng cha sau)
DROP TABLE IF EXISTS khach_hang;
DROP TABLE IF EXISTS ket_qua_xo_so;
DROP TABLE IF EXISTS lich_dai;
DROP TABLE IF EXISTS lich_dai_xsmn;
DROP TABLE IF EXISTS danh_muc_mien;

-- BẢNG 1: Bảng chuẩn hóa 3 miền (Làm cầu nối Khóa ngoại)
CREATE TABLE danh_muc_mien (
    mien NVARCHAR(50) PRIMARY KEY
);

INSERT INTO danh_muc_mien (mien) VALUES 
(N'Miền Bắc'), 
(N'Miền Trung'), 
(N'Miền Nam');

-- BẢNG 2: Bảng kết quả xổ số
CREATE TABLE ket_qua_xo_so (
    id INT IDENTITY(1,1) PRIMARY KEY,
    mien NVARCHAR(50) NOT NULL,
    ngay_quay DATE NOT NULL,
    thu NVARCHAR(20) NOT NULL,
    tinh NVARCHAR(100) NULL,
    giai VARCHAR(10) NOT NULL,
    so_trung VARCHAR(6) NOT NULL,
    CONSTRAINT fk_kqxs_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien)
);

-- BẢNG 3: Bảng khách hàng (Đã tối ưu múi giờ Việt Nam UTC+7 cho server Somee)
CREATE TABLE khach_hang (
    id INT IDENTITY(1,1) PRIMARY KEY,
    ten_khach NVARCHAR(100) NOT NULL,
    mien NVARCHAR(50) NOT NULL,
    tinh NVARCHAR(100) NULL,
    so_danh VARCHAR(6) NOT NULL,
    noi_dung NVARCHAR(255) NOT NULL,
    so_tien DECIMAL(15, 2) NOT NULL,
    ngay_mua DATE NOT NULL DEFAULT CAST(DATEADD(HOUR, 7, GETUTCDATE()) AS DATE),
    gio_mua TIME(0) NOT NULL DEFAULT CAST(DATEADD(HOUR, 7, GETUTCDATE()) AS TIME(0)),
    
    CONSTRAINT fk_kh_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien),
    CONSTRAINT chk_mien_bac_khong_tinh CHECK (mien <> N'Miền Bắc' OR tinh IS NULL)
);

-- BẢNG 4: Bảng quy chuẩn lịch đài dùng chung cho cả Miền Nam & Miền Trung
CREATE TABLE lich_dai (
    mien NVARCHAR(50) NOT NULL,
    thu NVARCHAR(20) NOT NULL,
    thu_tu_cot INT NOT NULL,
    vi_tri_dai NVARCHAR(50) NOT NULL,
    tinh NVARCHAR(100) NOT NULL,
    PRIMARY KEY (mien, thu, thu_tu_cot),
    CONSTRAINT fk_lichdai_mien FOREIGN KEY (mien) REFERENCES danh_muc_mien(mien)
);

-- Nạp sẵn lịch cố định MIỀN NAM
INSERT INTO lich_dai (mien, thu, thu_tu_cot, vi_tri_dai, tinh) VALUES
(N'Miền Nam', N'Thứ 2', 1, N'Đài chính', N'TP HCM'), (N'Miền Nam', N'Thứ 2', 2, N'Đài phụ', N'Đồng Tháp'), (N'Miền Nam', N'Thứ 2', 3, N'Đài ba', N'Cà Mau'),
(N'Miền Nam', N'Thứ 3', 1, N'Đài chính', N'Bến Tre'), (N'Miền Nam', N'Thứ 3', 2, N'Đài phụ', N'Vũng Tàu'), (N'Miền Nam', N'Thứ 3', 3, N'Đài ba', N'Bạc Liêu'),
(N'Miền Nam', N'Thứ 4', 1, N'Đài chính', N'Đồng Nai'), (N'Miền Nam', N'Thứ 4', 2, N'Đài phụ', N'Cần Thơ'), (N'Miền Nam', N'Thứ 4', 3, N'Đài ba', N'Sóc Trăng'),
(N'Miền Nam', N'Thứ 5', 1, N'Đài chính', N'Tây Ninh'), (N'Miền Nam', N'Thứ 5', 2, N'Đài phụ', N'An Giang'), (N'Miền Nam', N'Thứ 5', 3, N'Đài ba', N'Bình Thuận'),
(N'Miền Nam', N'Thứ 6', 1, N'Đài chính', N'Vĩnh Long'), (N'Miền Nam', N'Thứ 6', 2, N'Đài phụ', N'Bình Dương'), (N'Miền Nam', N'Thứ 6', 3, N'Đài ba', N'Trà Vinh'),
(N'Miền Nam', N'Thứ 7', 1, N'Đài chính', N'TP HCM'), (N'Miền Nam', N'Thứ 7', 2, N'Đài phụ', N'Long An'), (N'Miền Nam', N'Thứ 7', 3, N'Đài ba', N'Bình Phước'), (N'Miền Nam', N'Thứ 7', 4, N'Đài 4', N'Hậu Giang'),
(N'Miền Nam', N'Chủ Nhật', 1, N'Đài chính', N'Tiền Giang'), (N'Miền Nam', N'Chủ Nhật', 2, N'Đài phụ', N'Kiên Giang'), (N'Miền Nam', N'Chủ Nhật', 3, N'Đài ba', N'Đà Lạt');

-- Nạp sẵn lịch cố định MIỀN TRUNG
INSERT INTO lich_dai (mien, thu, thu_tu_cot, vi_tri_dai, tinh) VALUES
(N'Miền Trung', N'Thứ 2', 1, N'Đài chính', N'Phú Yên'), (N'Miền Trung', N'Thứ 2', 2, N'Đài phụ', N'Huế'),
(N'Miền Trung', N'Thứ 3', 1, N'Đài chính', N'Đắk Lắk'), (N'Miền Trung', N'Thứ 3', 2, N'Đài phụ', N'Quảng Nam'),
(N'Miền Trung', N'Thứ 4', 1, N'Đài chính', N'Đà Nẵng'), (N'Miền Trung', N'Thứ 4', 2, N'Đài phụ', N'Khánh Hòa'),
(N'Miền Trung', N'Thứ 5', 1, N'Đài chính', N'Quảng Bình'), (N'Miền Trung', N'Thứ 5', 2, N'Đài phụ', N'Bình Định'), (N'Miền Trung', N'Thứ 5', 3, N'Đài ba', N'Quảng Trị'),
(N'Miền Trung', N'Thứ 6', 1, N'Đài chính', N'Gia Lai'), (N'Miền Trung', N'Thứ 6', 2, N'Đài phụ', N'Ninh Thuận'),
(N'Miền Trung', N'Thứ 7', 1, N'Đài chính', N'Đà Nẵng'), (N'Miền Trung', N'Thứ 7', 2, N'Đài phụ', N'Quảng Ngãi'), (N'Miền Trung', N'Thứ 7', 3, N'Đài ba', N'Đắk Nông'),
(N'Miền Trung', N'Chủ Nhật', 1, N'Đài chính', N'Khánh Hòa'), (N'Miền Trung', N'Chủ Nhật', 2, N'Đài phụ', N'Kon Tum'), (N'Miền Trung', N'Chủ Nhật', 3, N'Đài ba', N'Huế');
