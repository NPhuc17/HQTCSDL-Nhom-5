-- Kiểm tra và tạo cơ sở dữ liệu nếu chưa có
IF NOT EXISTS (SELECT name FROM master.dbo.sysdatabases WHERE name = N'TechMobileDB')
CREATE DATABASE TechMobileDB
GO

USE TechMobileDB
GO

-- 1. Bảng Sản phẩm
CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Brand NVARCHAR(50) NOT NULL,
    BasePrice DECIMAL(18, 0) NOT NULL,
    ImageUrl VARCHAR(255),
    Description NVARCHAR(MAX),
    Rating DECIMAL(2, 1) DEFAULT 0
);

-- 2. Bảng Biến thể (Variants)
CREATE TABLE ProductVariants (
    VariantID INT PRIMARY KEY IDENTITY(1,1),
    ProductID INT NOT NULL,
    Storage VARCHAR(50) NOT NULL, -- Ví dụ: 128GB
    Color NVARCHAR(50) NOT NULL,   -- Ví dụ: Đen Titan
    Price DECIMAL(18, 0) NOT NULL,
    OriginalPrice DECIMAL(18, 0),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

-- 3. Bảng Đơn hàng
CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 0) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Phone VARCHAR(20) NOT NULL,
    Address NVARCHAR(255),
    State VARCHAR(50),
    Status NVARCHAR(50) DEFAULT N'Đang xử lý'
);

-- 4. Bảng Chi tiết Đơn hàng
CREATE TABLE OrderDetails (
    OrderDetailID INT PRIMARY KEY IDENTITY(1,1),
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    VariantID INT NULL, -- Cho phép NULL nếu không có biến thể cụ thể
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);

USE TechMobileDB
GO



-- 1. CHÈN SẢN PHẨM CƠ BẢN VÀO BẢNG 'Products'

-- iPhone 16 Pro (ID: 1)
INSERT INTO Products (Name, Brand, BasePrice, ImageUrl, Description, Rating)
VALUES (N'iPhone 16 Pro', N'Apple', 26990000,
        '~/Content/Images/iphone-16-pro.png',
        N'iPhone 16 Pro với chip A18 Pro và thiết kế Titanium cao cấp.',
        4.5);

-- OPPO Reno12
INSERT INTO Products (Name, Brand, BasePrice, ImageUrl, Description, Rating)
VALUES (N'OPPO Reno12', N'Oppo', 11990000,
        '~/Content/Images/oppo-reno12.png',
        N'Thiết kế thời thượng, camera AI vượt trội.',
        4.2);

-- Samsung Galaxy A55
INSERT INTO Products (Name, Brand, BasePrice, ImageUrl, Description, Rating)
VALUES (N'Samsung Galaxy A55', N'Samsung', 11090000,
        '~/Content/Images/samsung-galaxy-a55.png',
        N'Màn hình AMOLED, pin bền bỉ.',
        4.0);

-- iPhone 15 Plus
INSERT INTO Products (Name, Brand, BasePrice, ImageUrl, Description, Rating)
VALUES (N'iPhone 15 Plus', N'Apple', 22200000,
        '~/Content/Images/iphone-15-plus.png',
        N'Mạnh mẽ, màn hình lớn hơn.',
        4.3);

-- 2. CHÈN BIẾN THỂ VÀO BẢNG 'ProductVariants'

-- Biến thể cho iPhone 16 Pro (ProductID = 1)
INSERT INTO ProductVariants (ProductID, Storage, Color, Price, OriginalPrice)
VALUES 
    (1, '128GB', N'Đen Titan', 26990000, 29990000),
    (1, '256GB', N'Đen Titan', 29990000, 32990000),
    (1, '128GB', N'Titan Trắng', 26990000, 29990000);

	INSERT INTO ProductVariants (ProductID, Storage, Color, Price, OriginalPrice)
VALUES 
    (2, '256GB', N'Xanh Ngọc', 11990000, NULL),
    (2, '512GB', N'Đen Thạch Anh', 13990000, 14990000);

	INSERT INTO ProductVariants (ProductID, Storage, Color, Price, OriginalPrice)
VALUES 
    (3, '128GB', N'Tím', 11090000, 11090000);

SET IDENTITY_INSERT ProductVariants OFF;
GO

-- Kiểm tra dữ liệu đã được chèn
SELECT * FROM Products;
SELECT * FROM ProductVariants;