CREATE DATABASE Btl_Quanlydiemhocsinh
GO

USE Btl_Quanlydiemhocsinh
GO

----Bảng tài khoản
create table Taikhoan 
(
	iMatk int identity(1,1)primary key,
	Tennguoidung nvarchar(30),
	Tentaikhoan varchar(50),
    matkhau varchar(50),
	loaitaikhoan int ,
	Maxx varchar (20)
	--0 admin Hieu trưởng
	--1 Giao vien
	--2 sinh vien
)
--insert dữ liệu cho bảng tài khoản
insert into Taikhoan values
      (N'Bùi Quang Việt Hùng','bqvhung','1201',0,'HT01'),

	  (N'Bùi Hà Mi','buihami','hami123',1,'GV01'),
      (N'Trần Thế Anh','trantheanh','theanh96',1,'GV02'),
	  (N'Nguyễn Huy Hoàng','nguyenhuyhoang','hoang123',1,'GV03'),
	  (N'Lam Trung Toan','tamtrungtoan','Toan123',1,'GV04'),
	  (N'Huynh Túc Trí','huynhtuctri','Tri123',1,'GV05'),
	  (N'Lê Thi Minh Nguyệt','lethiminhnguyet','Nguyet123',1,'GV06'),

	  (N'Bảo Vy','baovy','vy123',2,'HS01'),
	  (N'Anh Minh','anhminh','minh123',2,'HS22')
--xoá dữ liệu bảng tài khoản
delete Taikhoan

--Bảng năm học
CREATE TABLE Namhoc
(
	Manam VARCHAR(6) NOT NULL PRIMARY KEY,
	Tennamhoc NVARCHAR(30) NOT NULL
)
--insret dữ liệu bảng năm học
INSERT INTO Namhoc VALUES('NH2122', '2021-2022')
INSERT INTO Namhoc VALUES('NH2223', '2022-2023')
INSERT INTO Namhoc VALUES('NH2324', '2023-2024')

--Bảng học kỳ
CREATE TABLE Hocky
(
	Mahocky VARCHAR(3) NOT NULL PRIMARY KEY,
	Tenhocky NVARCHAR(30) NOT NULL,
	Heso INT,
	CONSTRAINT CK_Hocky CHECK(CAST(RIGHT(Mahocky, 1) AS INT) BETWEEN 1 AND 3)
)
--insert dữ liệu bảng học kỳ
INSERT INTO Hocky VALUES('HK1', N'Học Kỳ 1', 1)
INSERT INTO Hocky VALUES('HK2', N'Học Kỳ 2', 2)

--Bảng khối lớp
CREATE TABLE Khoi
(
	Makhoi VARCHAR(6) NOT NULL PRIMARY KEY,
	Tenkhoi NVARCHAR(30) NOT NULL,
	Chiso int,
)
--insert dữ liệu bảng khối
INSERT INTO Khoi VALUES('Khoi6', N'Khối 6','6')
INSERT INTO Khoi VALUES('Khoi7', N'Khối 7','7')
INSERT INTO Khoi VALUES('Khoi8', N'Khối 8','8')
INSERT INTO Khoi VALUES('Khoi9', N'Khối 9','9')

--Bảng môn
CREATE TABLE Monhoc
(
	Mamon VARCHAR(6) NOT NULL PRIMARY KEY,
	Tenmonhoc NVARCHAR(30) NOT NULL,
	Sotiet INT NOT NULL,
	Heso INT NOT NULL
)
--insert dữ liệu bảng môn
INSERT INTO Monhoc VALUES('MH01', N'Toán', 90, 2)
INSERT INTO Monhoc VALUES('MH02', N'Vật Lý', 60, 1)
INSERT INTO Monhoc VALUES('MH03', N'Hóa Học', 60, 1)
INSERT INTO Monhoc VALUES('MH04', N'Sinh Học', 60, 1)
INSERT INTO Monhoc VALUES('MH05', N'Lịch Sử', 45, 1)
INSERT INTO Monhoc VALUES('MH06', N'Địa Lý', 45, 1)
INSERT INTO Monhoc VALUES('MH07', N'Ngữ Văn', 90, 2)
INSERT INTO Monhoc VALUES('MH08', N'Giáo dục công dân', 30, 1)
INSERT INTO Monhoc VALUES('MH09', N'Thể Dục', 30, 1)

--Bảng giáo viên
CREATE TABLE Giaovien
(
	MaGV VARCHAR(6) NOT NULL PRIMARY KEY,
	TenGV NVARCHAR(30) NOT NULL,
	Gioitinh NVARCHAR(10) NOT NULL,
	Ngaysinh DATE,
	Diachi NVARCHAR(50) NOT NULL,
	Sodt NVARCHAR(15) NOT NULL,
	Mamon VARCHAR(6) NOT NULL,
	CONSTRAINT FK_Giaovien_Monhoc FOREIGN KEY(Mamon) REFERENCES Monhoc(Mamon)
)
--insert dữ liệu bảng giáo viên
INSERT INTO Giaovien VALUES('GV01', N'Bùi Hà Mi',N'Nữ','09/09/1995', N'Tây Hồ', '0975058876', 'MH01')
INSERT INTO Giaovien VALUES('GV02', N'Trần Thế Anh', N'Nam','02/01/1999', N'Long Biên', '0976630315', 'MH02')
INSERT INTO Giaovien VALUES('GV03', N'Nguyễn Huy Hoàng',N'Nam','02/08/1997', N'Cầu Giấy', '0699015456', 'MH03')
INSERT INTO Giaovien VALUES('GV04', N'Lam Trung Toan',N'Nam', '05/12/2000', N'Thanh Xuân', '0845241566', 'MH04')
INSERT INTO Giaovien VALUES('GV05', N'Huynh Túc Trí',N'Nam', '07/09/1996',N'Hoàng Mai', '0123456789', 'MH05')
INSERT INTO Giaovien VALUES('GV06', N'Lê Thi Minh Nguyệt',N'Nữ', '08/06/2000', N'Hoàn Kiếm', '0123456789', 'MH06')
INSERT INTO Giaovien VALUES('HT01', N'Bùi Quang Việt Hùng',N'Nam', '09/27/2000', N'Thanh Xuân', '0123456789', 'MH09')

--Bảng lớp học
CREATE TABLE Lop
(
	Malop VARCHAR(10) NOT NULL PRIMARY KEY,
	Tenlop NVARCHAR(30) NOT NULL,
	Makhoi VARCHAR(6) NOT NULL,
	Manam VARCHAR(6) NOT NULL,
	Ngaybatdau DATE,
	Makieulop BIT,
	MaGV VARCHAR(6) NOT NULL,
 
	CONSTRAINT FK_Lop_Khoi FOREIGN KEY(Makhoi) REFERENCES Khoi(Makhoi),
	CONSTRAINT FK_Lop_Namhoc FOREIGN KEY(Manam) REFERENCES Namhoc(Manam),
	CONSTRAINT FK_Lop_Giaovien FOREIGN KEY(MaGV) REFERENCES Giaovien(MaGV)
)
--insert dữ liệu bảng lớp học
INSERT INTO Lop VALUES('61N2122', '6A1', 'Khoi6', 'NH2122', '09/09/2021','0', 'GV06')
INSERT INTO Lop VALUES('62N2122', '6A2', 'Khoi6', 'NH2122', '09/09/2021','1', 'GV05')
INSERT INTO Lop VALUES('71N2122', '7A1', 'Khoi7', 'NH2122', '09/09/2021','0', 'GV04')
INSERT INTO Lop VALUES('72N2122', '7A2', 'Khoi7', 'NH2122', '09/09/2021','1', 'GV03')
INSERT INTO Lop VALUES('81N2122', '8A1', 'Khoi8', 'NH2122', '09/09/2021','0', 'GV02')
INSERT INTO Lop VALUES('82N2122', '8A2', 'Khoi8', 'NH2122', '09/09/2021','1', 'GV01')
INSERT INTO Lop VALUES('91N2122', '9A1', 'Khoi9', 'NH2122', '09/09/2021','0', 'GV01')
INSERT INTO Lop VALUES('92N2122', '9A2', 'Khoi9', 'NH2122', '09/09/2021','1', 'GV02')

INSERT INTO Lop VALUES('61N2223', '6A1', 'Khoi6', 'NH2223', '09/09/2022','0', 'GV03')
INSERT INTO Lop VALUES('62N2223', '6A2', 'Khoi6', 'NH2223', '09/09/2022','1', 'GV04')
INSERT INTO Lop VALUES('71N2223', '7A1', 'Khoi7', 'NH2223', '09/09/2022','0', 'GV05')
INSERT INTO Lop VALUES('72N2223', '7A2', 'Khoi7', 'NH2223', '09/09/2022','1', 'GV06')
INSERT INTO Lop VALUES('81N2223', '8A1', 'Khoi8', 'NH2223', '09/09/2022','0', 'GV06')
INSERT INTO Lop VALUES('82N2223', '8A2', 'Khoi8', 'NH2223', '09/09/2022','1', 'GV05')
INSERT INTO Lop VALUES('91N2223', '9A1', 'Khoi9', 'NH2223', '09/09/2022','0', 'GV04')
INSERT INTO Lop VALUES('92N2223', '9A2', 'Khoi9', 'NH2223', '09/09/2022','1', 'GV03')

INSERT INTO Lop VALUES('61N2324', '6A1', 'Khoi6', 'NH2324', '09/09/2023','0', 'GV02')
INSERT INTO Lop VALUES('62N2324', '6A2', 'Khoi6', 'NH2324', '09/09/2023','1', 'GV01')
INSERT INTO Lop VALUES('71N2324', '7A1', 'Khoi7', 'NH2324', '09/09/2023','0', 'GV01')
INSERT INTO Lop VALUES('72N2324', '7A2', 'Khoi7', 'NH2324', '09/09/2023','1', 'GV02')
INSERT INTO Lop VALUES('81N2324', '8A1', 'Khoi8', 'NH2324', '09/09/2023','0', 'GV03')
INSERT INTO Lop VALUES('82N2324', '8A2', 'Khoi8', 'NH2324', '09/09/2023','1', 'GV04')
INSERT INTO Lop VALUES('91N2324', '9A1', 'Khoi9', 'NH2324', '09/09/2023','0', 'GV05')
INSERT INTO Lop VALUES('92N2324', '9A2', 'Khoi9', 'NH2324', '09/09/2023','1', 'GV06')

--Bảng học sinh
CREATE TABLE Hocsinh
(
	Mahs VARCHAR(6) NOT NULL PRIMARY KEY,
	Tenhs NVARCHAR(30) NOT NULL,
	Ngaysinh DATE,
	Gioitinh NVARCHAR(10) NOT NULL,
	Diachi NVARCHAR(50) NOT NULL,
	Dantoc NVARCHAR(30) NOT NULL,
	--Malop VARCHAR(10),
)
--insert dữ liệu bảng học sinh
insert into Hocsinh values
            ('HS39',N'Cao Cường','12-11-2010','Nam',N'Hà Nội','Kinh'),
			('HS05',N'Linh Chi','11-11-2010',N'Nữ',N'Thanh Hóa','Kinh'),
			('HS06',N'Thanh Hà','12-08-2010',N'Nữ',N'Nam Định','Kinh'),
			('HS22',N'Anh Minh','10-08-2011',N'Nữ',N'Hà Tây','Kinh'),
			('HS26',N'Hải Đăng','03-02-2012',N'Nữ',N'Bắc Ninh','Kinh'),

			('HS32',N'Quang Mạnh','11-09-2010',N'Nữ',N'Hà Nội','Kinh'),
			('HS12',N'Ái Nhi','02-02-2012',N'Nam',N'Thanh Hóa','Kinh'),
			('HS27',N'Thái Hưng','06-05-2011',N'Nam',N'Bắc Ninh','Kinh'),
			('HS19',N'Hữu Tâm','01-01-2013',N'Nam',N'Bắc Ninh','Kinh'),
			('HS36',N'Trọng Nam','11-02-2013',N'Nữ',N'Bắc Ninh','Kinh'),
			
			('HS35',N'Anh Dũng','09-07-2011',N'Nam',N'Bắc Ninh','Kinh'),
			('HS30',N'Thành Công','03-02-2012',N'Nam',N'Bắc Ninh','Kinh'),
			('HS24',N'Quang Khải','09-12-2013',N'Nữ',N'Bắc Ninh','Kinh'),
			('HS15',N'Đức Việt','11-11-2011',N'Nữ',N'Bắc Ninh','Kinh'),
			('HS13',N'Đức Tài','11-02-2012',N'Nữ',N'Bắc Ninh','Kinh'),
			
			('HS31',N'Mạnh Đức','10-10-2010',N'Nam',N'Hà Nội','Kinh'),
			('HS03',N'Gia Hân','11-10-2011',N'Nữ',N'Nam Định','Kinh'),
			('HS07',N'Bích Hà','01-02-2012',N'Nam',N'Nam Định','Kinh'),
			('HS23',N'Minh Quang','12-01-2013',N'Nữ',N'Nam Định','Kinh'),
			('HS29',N'Huy Hoàng','11-03-2012',N'Nam',N'Bắc Giang','Kinh'),
			
			('HS28',N'Khải Quang','11-03-2012',N'Nam',N'Bắc Giang','Kinh'),
			('HS01',N'Bảo Vy','01-03-2011',N'Nam',N'Bắc Giang','Kinh'),
			('HS04',N'Khả Hân','02-03-2013',N'Nam',N'Nam Định','Kinh'),
			('HS25',N'Chí Thanh','10-03-2012',N'Nam',N'Hà Nội','Kinh'),
			('HS21',N'Đăng Khoa','11-07-2010',N'Nam',N'Bắc Giang','Kinh'),
			
			('HS16',N'Đức Uy','10-07-2013',N'Nam',N'Hà Nội','Kinh'),
			('HS02',N'Cát Tường','11-08-2011',N'Nữ',N'Hà Nội','Kinh'),
			('HS08',N'Thanh Thúy','12-07-2012',N'Nữ',N'Hà Nội','Kinh'),
			('HS09',N'Tú Uyên','11-11-2010',N'Nữ',N'Hà Nội','Kinh'),
			('HS10',N'Minh Tuệ','10-12-2011',N'Nam',N'Hà Nội','Kinh'),
			
			('HS11',N'Bảo Ngọc','10-10-2010',N'Nam',N'Hà Nội','Kinh'),
			('HS14',N'Bảo Đức','12-04-2011',N'Nữ',N'Hà Nội','Kinh'),
			('HS17',N'Hữu Đức','10-07-2012',N'Nam',N'Hà Nội','Kinh'),
			('HS18',N'Hữu Nghĩa','03-10-2013',N'Nam',N'Hà Nội','Kinh'),
			('HS20',N'Khoa Đăng','10-01-2011',N'Nam',N'Hà Nội','Kinh'),
			
			('HS33',N'Chí Kiên','01-01-2012',N'Nam',N'Thanh hóa','Kinh'),
			('HS34',N'Lâm Dũng','02-11-2013',N'Nữ',N'Thanh hóa','Kinh'),
			('HS37',N'Thanh Tùng','10-06-2012',N'Nữ',N'Thanh hóa','Kinh'),
			('HS38',N'Chiến Thắng','11-01-2011',N'Nữ',N'Thanh hóa','Kinh'),
			('HS40',N'Hùng Cường','08-12-2010',N'Nam',N'Thanh hóa','Kinh')

--Tạo bảng Hocsinh_Lop để phân học sinh vào các lớp 
CREATE TABLE Hocsinh_Lop (
    Mahs VARCHAR(6) NOT NULL,
    Malop VARCHAR(10),
    PRIMARY KEY (Mahs, MaLop),
    FOREIGN KEY (Mahs) REFERENCES Hocsinh(Mahs),
    FOREIGN KEY (MaLop) REFERENCES Lop(MaLop)
);
ALTER TABLE Hocsinh_Lop ADD CONSTRAINT fk_hocsinh FOREIGN KEY (Mahs) REFERENCES Hocsinh(Mahs);

--Insert dữ liệu cho bảng Hocsinh_Lop
INSERT INTO Hocsinh_Lop (Mahs, Malop)
SELECT DISTINCT
    hs.Mahs,
    lop.Malop
FROM
    Hocsinh hs
    INNER JOIN Lop lop ON DATEDIFF(DAY, hs.Ngaysinh, lop.Ngaybatdau) BETWEEN 13.5 * 365 AND 14 * 365
    INNER JOIN Khoi k ON lop.Makhoi = k.Makhoi
WHERE
    (hs.Gioitinh = N'Nam' AND lop.Makieulop = 0 AND k.Chiso = 9)
    OR
    (hs.Gioitinh = N'Nữ' AND lop.Makieulop = 1 AND k.Chiso = 9)

UNION

SELECT DISTINCT
    hs.Mahs,
    lop.Malop
FROM
    Hocsinh hs
    INNER JOIN Lop lop ON DATEDIFF(DAY, hs.Ngaysinh, lop.Ngaybatdau) BETWEEN 12.5 * 365 AND 13.5 * 365
    INNER JOIN Khoi k ON lop.Makhoi = k.Makhoi
WHERE
    (hs.Gioitinh = N'Nam' AND lop.Makieulop = 0 AND k.Chiso = 8)
    OR
    (hs.Gioitinh = N'Nữ' AND lop.Makieulop = 1 AND k.Chiso = 8)

UNION

SELECT DISTINCT
    hs.Mahs,
    lop.Malop
FROM
    Hocsinh hs
    INNER JOIN Lop lop ON DATEDIFF(DAY, hs.Ngaysinh, lop.Ngaybatdau) BETWEEN 11.5 * 365 AND 12.5 * 365
    INNER JOIN Khoi k ON lop.Makhoi = k.Makhoi
WHERE
    (hs.Gioitinh = N'Nam' AND lop.Makieulop = 0 AND k.Chiso = 7)
    OR
    (hs.Gioitinh = N'Nữ' AND lop.Makieulop = 1 AND k.Chiso = 7)

UNION

SELECT DISTINCT
    hs.Mahs,
    lop.Malop
FROM
    Hocsinh hs
    INNER JOIN Lop lop ON DATEDIFF(DAY, hs.Ngaysinh, lop.Ngaybatdau) BETWEEN 10.5 * 365 AND 11.5 * 365
    INNER JOIN Khoi k ON lop.Makhoi = k.Makhoi
WHERE
    (hs.Gioitinh = N'Nam' AND lop.Makieulop = 0 AND k.Chiso = 6)
    OR
    (hs.Gioitinh = N'Nữ' AND lop.Makieulop = 1 AND k.Chiso = 6)




--Bảng loại điểm
CREATE TABLE Loaidiem
(
	Maloai VARCHAR(6) NOT NULL PRIMARY KEY,
	Tenloaidiem NVARCHAR(30) NOT NULL,
	Heso INT NOT NULL
)
--insert dữ liệu bảng loại điểm
INSERT INTO Loaidiem VALUES('LD01', N'Kiểm tra miệng', 1)
INSERT INTO Loaidiem VALUES('LD02', N'Kiểm tra 15 phút', 1)
INSERT INTO Loaidiem VALUES('LD03', N'Kiểm tra 1 tiết', 2)
INSERT INTO Loaidiem VALUES('LD04', N'Thi học kỳ', 1)

--Bảng điểm
CREATE TABLE Diem
(
	Stt INT IDENTITY PRIMARY KEY,
	Mahs VARCHAR(6) NOT NULL,
	Mamon VARCHAR(6) NOT NULL,
	Mahocky VARCHAR(3) NOT NULL,
	Manam VARCHAR(6) NOT NULL,
	Malop VARCHAR(10) NOT NULL,
	Maloai VARCHAR(6) NOT NULL,
	Diem FLOAT NOT NULL,
 
	CONSTRAINT FK_Diem_Hocsinh FOREIGN KEY(Mahs) REFERENCES Hocsinh(Mahs),
	CONSTRAINT FK_Diem_Monhoc FOREIGN KEY(Mamon) REFERENCES Monhoc(Mamon),
	CONSTRAINT FK_Diem_Hocky FOREIGN KEY(Mahocky) REFERENCES Hocky(Mahocky),
	CONSTRAINT FK_Diem_Namhoc FOREIGN KEY(Manam) REFERENCES Namhoc(Manam),
	CONSTRAINT FK_Diem_Lop FOREIGN KEY(Malop) REFERENCES Lop(Malop),
	CONSTRAINT FK_Diem_Loaidiem FOREIGN KEY(Maloai) REFERENCES Loaidiem(Maloai),
	CONSTRAINT CK_Diem CHECK(Diem BETWEEN 0 AND 10)
)
--insert dữ liệu bảng điểm
INSERT INTO Diem (Mahs, Mamon, Mahocky, Manam, Malop, Maloai, Diem) VALUES
('HS39', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD01', 8.5),
('HS39', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD02', 7.2),
('HS39', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD03', 9.0),
('HS39', 'MH01', 'HK1', 'NH2122', '61N2223', 'LD04', 8.0),

('HS01', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD01', 8.0),
('HS01', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD02', 7.0),
('HS01', 'MH01', 'HK1', 'NH2122', '61N2122', 'LD03', 6.5),
('HS01', 'MH01', 'HK1', 'NH2122', '61N2223', 'LD04', 7.0),

('HS22', 'MH07', 'HK1', 'NH2223', '62N2223', 'LD01', 7.0),
('HS22', 'MH07', 'HK1', 'NH2223', '62N2223', 'LD02', 8.2),
('HS22', 'MH07', 'HK1', 'NH2223', '62N2223', 'LD03', 6.5),
('HS22', 'MH07', 'HK1', 'NH2223', '62N2223', 'LD04', 9.3),
('HS22', 'MH07', 'HK2', 'NH2223', '62N2223', 'LD03', 7.8);

CREATE TABLE Thi
(
	ID VARCHAR(6) NOT NULL,
	Tensv NVARCHAR(30) NOT NULL,
	Lop VARCHAR(10) NOT NULL,
	Tenmon VARCHAR(20) NOT NULL,
	Diemthi FLOAT NOT NULL,
 
	CONSTRAINT FK_Thi_Hocsinh1 FOREIGN KEY(ID) REFERENCES Hocsinh(Mahs),
	CONSTRAINT FK_Thi_Lop1 FOREIGN KEY(Lop) REFERENCES Lop(Malop),
	CONSTRAINT CK_Diem1 CHECK(DIemthi BETWEEN 0 AND 10)
)

SELECT * FROM Thi
SELECT * FROM Thi WHERE 1=1 AND Thi.Tenmon = 'Toán'



--xoá dữ liệu bảng điểm
delete Diem

--Bảng phân công
/*
CREATE TABLE Phancong
(
	Stt INT IDENTITY PRIMARY KEY,
	Manam VARCHAR(6) NOT NULL,
	Malop VARCHAR(10) NOT NULL,
	Mamon VARCHAR(6) NOT NULL,
	MaGV VARCHAR(6) NOT NULL,
 
	CONSTRAINT FK_Phancong_Namhoc FOREIGN KEY(Manam) REFERENCES Namhoc(Manam),
	CONSTRAINT FK_Phancong_Lop FOREIGN KEY(Malop) REFERENCES Lop(Malop),
	CONSTRAINT FK_Phancong_Monhoc FOREIGN KEY(Mamon) REFERENCES Monhoc(Mamon),
	CONSTRAINT FK_Phancong_Giaovien FOREIGN KEY(MaGV) REFERENCES Giaovien(MaGV)
)
*/

-- kiểm tra xem các học sinh học lớp nào 
SELECT hs.Mahs, hs.Tenhs, hs.Ngaysinh, hs.Gioitinh, hs.Diachi, hs.Dantoc, hl.Malop, l.Tenlop
FROM Hocsinh hs
INNER JOIN Hocsinh_Lop hl ON hs.Mahs = hl.Mahs
INNER JOIN Lop l ON hl.Malop = l.Malop;

--Kiểm tra xem các học sinh thuộc lớp 
SELECT *
FROM Hocsinh
WHERE Mahs IN (SELECT Mahs FROM Hocsinh_Lop WHERE Malop = '61N2122');

--Kiểm tra xem học sinh này theo học những lớp nào
SELECT Lop.*
FROM Lop
JOIN Hocsinh_Lop ON Lop.Malop = Hocsinh_Lop.Malop
WHERE Hocsinh_Lop.Mahs = 'HS01';


------------------------------------------------------------------------------------------------------------

---PROC ĐĂNG NHẬP
go
CREATE proc [dbo].[Dangnhaptk]
(@Tendn varchar(30),@Matkhau varchar(50))
as
begin
	select * from Taikhoan where Tentaikhoan=@Tendn
	COLLATE SQL_Latin1_General_CP1_CS_AS
	and matkhau=@Matkhau 
	COLLATE SQL_Latin1_General_CP1_CS_AS;
end
go

---PROC QUÊN MẬT KHẨU
create proc Quenmatkhau
(@Matkhaumoi nvarchar(50),@Tenuser nvarchar(30),@tentaikhoan nvarchar(30))
as
begin
update Taikhoan set matkhau=@Matkhaumoi where Tennguoidung=@Tenuser and Tentaikhoan=@tentaikhoan
end
go

--PROC THÔNG TIN TÀI KHOẢN
create proc Thongtintaikhoan
(@Tennguoidung nvarchar(40))
as
begin
		declare @loaitaikhoan int;
	select @loaitaikhoan=loaitaikhoan from Taikhoan where Tennguoidung=@Tennguoidung;
	if(@loaitaikhoan=1)
	begin
	select * from Taikhoan join Giaovien on Taikhoan.Maxx=Giaovien.MaGV where @Tennguoidung=Tennguoidung
	end
	else if(@loaitaikhoan=2)
	begin
	select * from Taikhoan join Hocsinh on Taikhoan.Maxx=Hocsinh.Mahs where @Tennguoidung=Tennguoidung 
	end
	else if(@loaitaikhoan=0)
	begin
	select * from Taikhoan join Giaovien on Taikhoan.Maxx=Giaovien.MaGV where @Tennguoidung=Tennguoidung 
	end
	end
go

---PROC UPDATE THÔNG TIN TÀI KHOẢN
create proc updatethongtin
	(@Tendangnhap nvarchar(30),@matkhau nvarchar(30),@ngaysinh date,@Tennguoidung nvarchar(50))
	as
	begin
		declare @loaitaikhoan int;
	select @loaitaikhoan=loaitaikhoan from Taikhoan where Tennguoidung=@Tennguoidung;
	update Taikhoan set Tentaikhoan=@Tendangnhap ,matkhau=@matkhau  where Tennguoidung=@Tennguoidung
	if(@loaitaikhoan=2)
	begin
	
	update Hocsinh set Ngaysinh=@ngaysinh from Taikhoan where Hocsinh.Mahs=Taikhoan.Maxx and Tennguoidung=@Tennguoidung
	end
	else
	update Giaovien set Ngaysinh=@ngaysinh from Taikhoan where Giaovien.MaGV=Taikhoan.Maxx and Tennguoidung=@Tennguoidung
	end
	go

	
-- tạo proc thông tin tài khoản 1
CREATE PROCEDURE Thongtintaikhoan1
(
    @Tennguoidung NVARCHAR(40),
    @max NVARCHAR(10)
)
AS
BEGIN
    DECLARE @loaitaikhoan INT;

    SELECT @loaitaikhoan = loaitaikhoan
    FROM Taikhoan
    WHERE Tennguoidung = @Tennguoidung;

    IF @loaitaikhoan = 1 OR @loaitaikhoan = 0
    BEGIN
        SELECT T.*, @max AS Maxx
        FROM Taikhoan T
        JOIN Giaovien G ON T.Maxx = G.MaGV
        WHERE @Tennguoidung = Tennguoidung;
    END
    ELSE IF @loaitaikhoan = 2
    BEGIN
        SELECT T.*, @max AS Maxx
        FROM Taikhoan T
        JOIN Hocsinh H ON T.Maxx = H.Mahs
        WHERE @Tennguoidung = Tennguoidung;
    END
END



--Giáo viên
create view view_giaovien_monhoc_lop as
select gv.MaGV,
		gv.TenGV,
		gv.Gioitinh,
		gv.Ngaysinh,
		gv.Diachi,
		mh.Mamon,
		mh.Tenmonhoc
from Giaovien gv
join Monhoc mh on gv.Mamon = mh.Mamon

go

create proc searchGiaoVien 
@MaGV varchar(6) = null,
@TenGV nvarchar(30) = null,
@GioiTinh nvarchar(10) = null,
@Tenmonhoc nvarchar(30) = null
as
begin
 SELECT  * 
    FROM view_giaovien_monhoc_lop
    WHERE (@MaGV IS NULL OR MaGV = @MaGV)
        AND (@TenGV IS NULL OR TenGV LIKE '%' + @TenGV + '%')
        AND (@GioiTinh IS NULL OR GioiTinh = @GioiTinh)
        AND (@Tenmonhoc IS NULL OR Tenmonhoc LIKE '%' + @Tenmonhoc + '%')
   end

   exec  searchGiaoVien  'HT01'
go

-- Môn học
create view view_Monhoc as
select * from Monhoc

select * from view_Monhoc

create proc searchMonHoc
@mamh varchar(6) = null,
@tenmh nvarchar(30) = null,
@sotiet int = null,
@heso int = null
as
begin
	select * from view_Monhoc
	 WHERE (@mamh IS NULL OR Mamon = @mamh)
        AND (@tenmh IS NULL OR Tenmonhoc LIKE '%' + @tenmh + '%')
        AND (@sotiet IS NULL OR Sotiet = @sotiet)
        AND (@heso IS NULL OR Heso LIKE @heso )
end


--Tạo proc tìm kiếm lớp học
Create PROCEDURE Search_Lop
    @Malop VARCHAR(10) = NULL,
    @Tenlop NVARCHAR(30) = NULL,
    @Makhoi VARCHAR(6) = NULL,
    @Manam VARCHAR(6) = NULL,
    @MaGV VARCHAR(6) = NULL
AS
BEGIN
    SELECT Malop AS [Mã lớp học], Tenlop AS [Tên lớp học],
           Makhoi AS [Mã khối], Manam AS [Mã năm], Ngaybatdau AS [Ngày bắt đầu],
           Makieulop AS [Mã kiểu lớp], MaGV AS [Mã giáo viên]
    FROM Lop
    WHERE (@Malop IS NULL OR Malop LIKE '%' + @Malop + '%')
          AND (@Tenlop IS NULL OR Tenlop LIKE '%' + @Tenlop + '%')
          AND (@Makhoi IS NULL OR Makhoi LIKE '%' + @Makhoi + '%')
          AND (@Manam IS NULL OR Manam LIKE '%' + @Manam + '%')
          AND (@MaGV IS NULL OR MaGV LIKE '%' + @MaGV + '%')
END
--Kiểm thử
exec Search_Lop '','','','','GV01'


select * from Giaovien
-- Tạo view bảng học sinh để in báo cáo
CREATE VIEW View_Hocsinh_Lop_Namhoc AS
SELECT 
    hs.Mahs,
    hs.Tenhs,
    hs.Ngaysinh,
    hs.Gioitinh,
    hs.Diachi,
    hs.Dantoc,
    lh.Malop,
    lh.Tenlop,
    nh.Manam,
    nh.Tennamhoc
FROM 
    Hocsinh hs
    JOIN Hocsinh_Lop hsl ON hs.Mahs = hsl.Mahs
    JOIN Lop lh ON hsl.Malop = lh.Malop
    JOIN Namhoc nh ON lh.Manam = nh.Manam;

--Lọc báo cáo có điều kiện cho bảng học sinh
CREATE PROCEDURE SearchHocSinh
    @Mahs VARCHAR(10) = NULL,
    @Tenhs NVARCHAR(50) = NULL,
    @Gioitinh NVARCHAR(10) = NULL,
    @Diachi NVARCHAR(100) = NULL,
    @Dantoc NVARCHAR(50) = NULL,
    @Tennamhoc NVARCHAR(50) = NULL,
    @Tenlop NVARCHAR(50) = NULL
AS
BEGIN
    SELECT *
    FROM View_Hocsinh_Lop_Namhoc
    WHERE (@Mahs IS NULL OR Mahs = @Mahs)
        AND (@Tenhs IS NULL OR Tenhs LIKE '%' + @Tenhs + '%')
        AND (@Gioitinh IS NULL OR Gioitinh = @Gioitinh)
        AND (@Diachi IS NULL OR Diachi LIKE '%' + @Diachi + '%')
        AND (@Dantoc IS NULL OR Dantoc LIKE '%' + @Dantoc + '%')
        AND (@Tennamhoc IS NULL OR Tennamhoc = @Tennamhoc)
        AND (@Tenlop IS NULL OR Tenlop LIKE '%' + @Tenlop + '%');
END


-- Tạo view bảng điểm để in báo cáo
CREATE VIEW BangDiemView AS
SELECT 
    Diem.Mahs AS [Mã học sinh],
    Hocsinh.Tenhs AS [Tên học sinh],
    Monhoc.Tenmonhoc AS [Tên môn],
    Lop.Tenlop AS [Tên Lớp],
    Khoi.Tenkhoi AS [Tên khối],
    Hocky.Tenhocky AS [Tên học kỳ],
    Namhoc.Tennamhoc AS [Năm học],
    MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS [Điểm miệng],
    MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS [Điểm 15p],
    MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS [Điểm 1 tiết],
    MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS [Điểm thi],
    (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
     MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
     MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
     MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS [Điểm trung bình],
    CASE 
        WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' 
        WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' 
        WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
              MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' 
        ELSE N'Yếu' 
    END AS [Xếp loại] 
FROM 
    Diem
INNER JOIN 
    Hocsinh ON Diem.Mahs = Hocsinh.Mahs
INNER JOIN 
    Lop ON Diem.Malop = Lop.Malop
INNER JOIN 
    Namhoc ON Diem.Manam = Namhoc.Manam
INNER JOIN 
    Monhoc ON Diem.Mamon = Monhoc.Mamon
INNER JOIN 
    Hocky ON Diem.Mahocky = Hocky.Mahocky
INNER JOIN 
    Khoi ON Lop.Makhoi = Khoi.Makhoi
INNER JOIN 
    Loaidiem ON Diem.Maloai = Loaidiem.Maloai
GROUP BY 
    Diem.Mahs,
    Hocsinh.Tenhs,
    Monhoc.Tenmonhoc,
    Lop.Tenlop,
    Khoi.Tenkhoi,
    Hocky.Tenhocky,
    Namhoc.Tennamhoc;
-- kiểm tra dữ liệu bảng điểm
SELECT * FROM BangDiemView

 -- kiểm tra xem có bao nhiêu học sinh thuộc lớp mà giáo viên này dạy
 SELECT HS.Mahs AS [Mã học sinh], HS.Tenhs AS [Tên học sinh],
 HS.Ngaysinh AS [Ngày sinh], HS.Gioitinh AS [Giới tính], 
 HS.Diachi AS [Địa chỉ],HS.Dantoc AS [Dân tộc] 
 FROM Hocsinh HS JOIN Hocsinh_Lop HL ON HS.Mahs = HL.Mahs 
 JOIN Lop L ON HL.Malop = L.Malop WHERE L.MaGV = 'GV01'

--Tạo proc tìm lớp học
 create proc Tim_hocsinh
  @MaGV varchar(6)
  as
  SELECT HS.Mahs AS [Mã học sinh], HS.Tenhs AS [Tên học sinh], 
       HS.Ngaysinh AS [Ngày sinh], HS.Gioitinh AS [Giới tính], 
       HS.Diachi AS [Địa chỉ], HS.Dantoc AS [Dân tộc] 
  FROM Hocsinh HS 
  JOIN Hocsinh_Lop HL ON HS.Mahs = HL.Mahs 
  JOIN Lop L ON HL.Malop = L.Malop 
  WHERE L.MaGV = @MaGV;
--Kiểm thử
exec Tim_hocsinh 'GV01'

--Tạo proc tìm lớp học
 create proc Tim_lophoc2
 @MaGV varchar(6)
 as
 SELECT DISTINCT Namhoc.Tennamhoc [Tên năm học], Lop.Tenlop AS [Tên lớp]  FROM 
 Hocsinh_Lop  JOIN Lop ON Hocsinh_Lop.Malop = Lop.Malop 
 JOIN Namhoc ON Lop.Manam = Namhoc.Manam WHERE Lop.MaGV = @MaGV
 --Kiểm thử
 exec Tim_lophoc2 'GV01'

 --Tạo proc tìm lớp học
 create proc Tim_lophoc3
 @Manam varchar(6),
 @MaGV varchar(6)
 as
 SELECT DISTINCT Namhoc.Tennamhoc [Tên năm học], Lop.Tenlop AS [Tên lớp]   FROM 
 Hocsinh_Lop  JOIN Lop ON Hocsinh_Lop.Malop = Lop.Malop 
 JOIN Namhoc ON Lop.Manam = Namhoc.Manam WHERE Lop.MaGV = @MaGV
 AND Namhoc.Manam = @Manam
 --Kiểm thử
 exec Tim_lophoc3 'NH2324','GV01'




--tạo và update proc tìm kiếm điểm theo sinh viên
Create PROCEDURE Tim_diem_theo_sinhvien
    @mahs varchar(6),
    @tennh nvarchar(30)
AS
BEGIN
    SELECT Diem.Mahs AS [Mã học sinh], 
           Hocsinh.Tenhs AS [Tên học sinh], 
           Monhoc.Tenmonhoc AS [Tên môn],
           MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) AS [Điểm miệng], 
           MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) AS [Điểm 15p], 
           MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) AS [Điểm 1 tiết], 
           MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) AS [Điểm thi], 
           (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 +
            MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
            MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
            MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 AS [Điểm trung bình], 
           CASE 
               WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 +
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 8 THEN N'Giỏi' 
               WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 7 THEN N'Khá' 
               WHEN (MAX(CASE WHEN Loaidiem.Maloai = 'LD01' THEN Diem.Diem ELSE 0 END) * 1 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD02' THEN Diem.Diem ELSE 0 END) * 1 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD03' THEN Diem.Diem ELSE 0 END) * 2 + 
                     MAX(CASE WHEN Loaidiem.Maloai = 'LD04' THEN Diem.Diem ELSE 0 END) * 6) / 10 >= 5 THEN N'Trung bình' 
               ELSE N'Yếu' 
           END AS [Xếp loại] 
    FROM Diem 
    INNER JOIN Hocsinh ON Diem.Mahs = Hocsinh.Mahs 
    INNER JOIN Monhoc ON Diem.Mamon = Monhoc.Mamon 
    INNER JOIN Loaidiem ON Diem.Maloai = Loaidiem.Maloai 
    INNER JOIN Namhoc ON Diem.Manam = Namhoc.Manam 
    WHERE Diem.Mahs = @mahs AND Namhoc.Tennamhoc = @tennh 
    GROUP BY Diem.Mahs, Hocsinh.Tenhs, Monhoc.Tenmonhoc;
END
--Kiểm thử
exec Tim_diem_theo_sinhvien 'HS01',N'2021-2022'

/*
--Tạo proc tìm điểm học sinh theo điều kiện
Create PROCEDURE SearchStudents
    @MaGV VARCHAR(6) = NULL,
    @Tenhocky NVARCHAR(30) = NULL,
    @Khoi NVARCHAR(30) = NULL,
    @Tenlop NVARCHAR(30) = NULL,
    @Tenmonhoc NVARCHAR(30) = NULL,
    @Tennamhoc NVARCHAR(30) = NULL,
    @DiemTB_a FLOAT = NULL,
    @DiemTB_b FLOAT = NULL,
    @XepLoai NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [Mã học sinh], 
        [Tên học sinh], 
        [Tên môn], 
        [Tên Lớp], 
        [Tên khối], 
        [Tên học kỳ], 
        [Năm học],
        [Điểm miệng],
        [Điểm 15p],
        [Điểm 1 tiết],
        [Điểm thi],
        [Điểm trung bình],
        [Xếp loại]
    FROM BangDiemView
    WHERE (@MaGV IS NULL OR [Mã học sinh] IN (SELECT Mahs
                                               FROM Hocsinh_Lop
                                               WHERE Malop IN (SELECT Malop
                                                                FROM Lop
                                                                WHERE MaGV = @MaGV)))
      AND (@Tenhocky IS NULL OR [Tên học kỳ] = @Tenhocky)
      AND (@Khoi IS NULL OR [Tên khối] = @Khoi)
      AND (@Tenlop IS NULL OR [Tên Lớp] = @Tenlop)
      AND (@Tenmonhoc IS NULL OR [Tên môn] = @Tenmonhoc)
      AND (@Tennamhoc IS NULL OR [Năm học] = @Tennamhoc)
      AND (@DiemTB_a IS NULL OR [Điểm trung bình] >= @DiemTB_a)
      AND (@DiemTB_b IS NULL OR [Điểm trung bình] <= @DiemTB_b)
      AND (@XepLoai IS NULL OR [Xếp loại] = @XepLoai)
END

exec SearchStudents '','','','',N'Toán','','','',''
*/

create view 