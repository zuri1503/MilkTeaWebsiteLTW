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
(N'hokhoa153', N'Khoa07@', N'Hồ Nguyễn Đăng Khoa', N'2500017501', N'Quận 12, TP.HCM');
GO

INSERT INTO Categories (CategoryName) VALUES
(N'Trà sữa'),
(N'Trà trái cây'),
(N'Sữa tươi đường đen'),
(N'Matcha & Đá xay');
GO

INSERT INTO Products (CategoryId, ProductName, Price, Description) VALUES
(1, N'Trà sữa thái xanh', 28000, N'Trà thái xanh đậm vị, thơm mùi thảo mộc đặc trưng kết hợp sữa béo và thạch rau câu.'),
(1, N'Trà sữa sương sáo', 27000, N'Trà sữa nguyên vị thanh nhẹ kết hợp sương sáo đen mát lạnh, giải nhiệt cực tốt.'),
(1, N'Trà sữa phô mai tươi', 36000, N'Trà sữa béo mịn ăn kèm viên thạch phô mai tươi béo ngậy tan chảy trong miệng.'),
(1, N'Trà sữa gạo rang', 34000, N'Hương trà gạo rang Nhật Bản thơm bùi độc đáo kết hợp sữa tươi và trân châu trắng.'),
(2, N'Trà đào mật ong', 33000, N'Hồng trà ủ lạnh hòa quyện cùng vị đào thơm mát, mật ong dịu nhẹ và miếng đào ngâm giòn.'),
(2, N'Trà vải hạt chia', 32000, N'Trà nhài thanh mát kết hợp vải thiều ngọt dịu và hạt chia bổ dưỡng.'),
(3, N'Sữa tươi trân châu đường đen', 35000, N'Sữa tươi thanh trùng kết hợp sốt đường đen nấu chậm và trân châu dẻo mềm thơm ngọt.'),
(4, N'Matcha kem phô mai', 38000, N'Bột matcha Nhật Bản đậm vị phủ lớp kem phô mai mặn béo mịn màng.');
GO

SELECT * FROM Accounts;
SELECT * FROM Categories;
SELECT * FROM Products;
GO
