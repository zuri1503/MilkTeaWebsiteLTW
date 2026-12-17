CREATE DATABASE [2500017501];
GO

USE [2500017501];
GO

CREATE TABLE Accounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL
);
GO

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryId INT NOT NULL,
    ProductName NVARCHAR(200) NOT NULL,
    Price INT NOT NULL,
    Description NVARCHAR(MAX) NULL,
    ImagePath NVARCHAR(255) NULL,
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);
GO

CREATE TABLE Invoices (
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    AccountId INT NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    ReceiverName NVARCHAR(100) NULL,
    Phone NVARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    TotalAmount INT NOT NULL,
    CONSTRAINT FK_Invoices_Accounts FOREIGN KEY (AccountId) REFERENCES Accounts(AccountId)
);
GO

CREATE TABLE InvoiceItems (
    InvoiceItemId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId INT NOT NULL,
    ProductId INT NOT NULL,
    Size NVARCHAR(20) NULL,
    SugarLevel NVARCHAR(30) NULL,
    IceLevel NVARCHAR(30) NULL,
    Topping NVARCHAR(100) NULL,
    Quantity INT NOT NULL,
    UnitPrice INT NOT NULL,
    CONSTRAINT FK_InvoiceItems_Invoices FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId),
    CONSTRAINT FK_InvoiceItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId)
);
GO

INSERT INTO Accounts (Username, Password, FullName, Phone, Address) VALUES
(N'username', N'password', N'Tester', N'0123456789', N'Quận 5, TP.HCM'),
(N'admin', N'admin', N'Quản trị hệ thống', N'0901234567', N'Quận 4, TP.HCM'),
(N'khoa07', N'2007', N'Hồ Nguyễn Đăng Khoa', N'2500017501', N'Quận 12, TP.HCM');
GO

INSERT INTO Categories (CategoryName) VALUES
(N'Trà sữa'),
(N'Trà trái cây'),
(N'Sữa tươi & Matcha'),
(N'Đá xay & Kem tươi');
GO

INSERT INTO Products (CategoryId, ProductName, Price, Description, ImagePath) VALUES
(1, N'Trà sữa truyền thống', 28000, N'Hồng trà ủ đậm vị hòa quyện cùng sữa béo mịn, ngọt dịu và mát lạnh.', N'~/Content/Images/product-1.jpg'),
(1, N'Trà sữa oải hương', 34000, N'Trà sữa thơm nhẹ hương hoa oải hương thư giãn, vị sữa mịn màng tinh tế.', N'~/Content/Images/product-2.jpg'),
(1, N'Trà sữa thái đỏ', 30000, N'Trà thái đỏ thơm nồng đặc trưng kết hợp sữa đặc béo ngậy và đá mát.', N'~/Content/Images/product-3.jpg'),
(1, N'Trà sữa vani kem sữa', 35000, N'Trà sữa phân tầng đẹp mắt kết hợp sữa tươi thơm hương vani dịu nhẹ.', N'~/Content/Images/product-4.jpg'),
(2, N'Trà chanh tươi bạc hà', 27000, N'Hồng trà thanh mát kết hợp chanh tươi cắt lát và lá bạc hà giải nhiệt.', N'~/Content/Images/product-5.jpg'),
(2, N'Trà vải bạc hà', 33000, N'Trà nhài ủ lạnh kết hợp trái vải ngọt thanh và hương bạc hà sảng khoái.', N'~/Content/Images/product-6.jpg'),
(2, N'Trà dâu tây tươi', 35000, N'Trà trái cây tươi mát kết hợp dâu tây cắt lát chua ngọt tự nhiên.', N'~/Content/Images/product-7.jpg'),
(2, N'Trà đào cam sả', 34000, N'Trà đen ủ lạnh hòa quyện vị đào ngọt dịu, hương cam sả thơm mát.', N'~/Content/Images/product-8.jpg'),
(3, N'Sữa tươi đường đen', 36000, N'Sữa tươi thanh trùng kết hợp sốt đường đen caramel sánh mịn đầy cuốn hút.', N'~/Content/Images/product-9.jpg'),
(3, N'Caramel Macchiato kem tươi', 40000, N'Sữa tươi phân tầng espresso phủ kem tươi béo mịn và sốt caramel vàng óng.', N'~/Content/Images/product-10.jpg'),
(3, N'Matcha Latte Nhật Bản', 38000, N'Bột matcha Nhật Bản nguyên chất đánh mịn cùng sữa tươi béo thanh.', N'~/Content/Images/product-11.jpg'),
(3, N'Trà xanh Matcha sữa', 36000, N'Vị trà xanh matcha thanh tao đậm hương trà, ít ngọt dễ uống.', N'~/Content/Images/product-12.jpg'),
(4, N'Xoài đá xay kem cheese', 39000, N'Xoài chín xay mịn mát lạnh, phủ lớp kem phô mai mặn béo và lá bạc hà.', N'~/Content/Images/product-13.jpg'),
(4, N'Socola đá xay', 38000, N'Socola đậm vị xay mịn bông xốp cùng sữa lạnh, thơm ngậy khó cưỡng.', N'~/Content/Images/product-14.jpg'),
(4, N'Dâu tây đá xay kem tươi', 39000, N'Dâu tây sữa đá xay màu hồng dịu mắt, phủ kem tươi và dâu tây tươi.', N'~/Content/Images/product-15.jpg'),
(4, N'Việt quất đá xay', 39000, N'Sinh tố việt quất đá xay đậm vị trái cây tự nhiên, chua ngọt mát lạnh.', N'~/Content/Images/product-16.jpg');
GO

SELECT * FROM Accounts;
SELECT * FROM Categories;
SELECT * FROM Products;
GO
