create database Final_PH55482
go
use Final_PH55482
go
CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY,
    RoleName NVARCHAR(50) NOT NULL -- Guest, Customer, Admin
);
INSERT INTO Roles (RoleName)
VALUES ('Guest'), ('Customer'), ('Admin');
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(255),
    RoleId INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleId)
);

INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, RoleId)
VALUES 
('Admin User', 'admin@site.com', 'hashed_pw', '0123456789', 'Hà Nội', 3),
('Khách Ẩn Danh', 'guest@example.com', 'hashed_pw', '0900000000', 'TPHCM', 1),
('Nguyễn Văn A', 'nva@gmail.com', 'hashed_pw', '0987654321', 'Đà Nẵng', 2);


CREATE TABLE Categories (
    CategoryId INT PRIMARY KEY IDENTITY,
    CategoryName NVARCHAR(100) NOT NULL
);

INSERT INTO Categories (CategoryName)
VALUES ('Pizza'), ('Burger'), ('Nước uống');


CREATE TABLE Products (
    ProductId INT PRIMARY KEY IDENTITY,
    ProductName NVARCHAR(100) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    Description NVARCHAR(MAX),
    ImageUrl NVARCHAR(255),
    CategoryId INT FOREIGN KEY REFERENCES Categories(CategoryId)
);

INSERT INTO Products (ProductName, Price, Description, ImageUrl, CategoryId)
VALUES 
('Pizza Hải sản', 120000, 'Pizza với tôm và mực', 'pizza.jpg', 1),
('Burger bò phô mai', 45000, 'Bánh mì kẹp bò và phô mai', 'burger.jpg', 2),
('Coca-Cola', 15000, 'Nước ngọt có gas', 'coca.jpg', 3);


CREATE TABLE Combos (
    ComboId INT PRIMARY KEY IDENTITY,
    ComboName NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL
);
INSERT INTO Combos (ComboName, Price)
VALUES ('Combo 1 người', 150000);


CREATE TABLE ComboDetails (
    ComboDetailId INT PRIMARY KEY IDENTITY,
    ComboId INT FOREIGN KEY REFERENCES Combos(ComboId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId)
);
INSERT INTO ComboDetails (ComboId, ProductId)
VALUES (1, 1), (1, 3);


CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    OrderDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(50) -- Chưa giao, Đang giao, Đã giao
);
INSERT INTO Orders (UserId, OrderDate, Status)
VALUES (3, GETDATE(), 'Chưa giao');


CREATE TABLE OrderDetails (
    OrderDetailId INT PRIMARY KEY IDENTITY,
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10, 2) NOT NULL
);
INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice)
VALUES 
(1, 1, 1, 120000),  -- 1 Pizza Hải sản
(1, 3, 2, 15000);   -- 2 Coca-Cola


CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY,
    OrderId INT UNIQUE FOREIGN KEY REFERENCES Orders(OrderId),
    PaymentDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(10,2),
    PaymentMethod NVARCHAR(50) -- Momo, VNPAY, COD,...
);

INSERT INTO Payments (OrderId, PaymentDate, Amount, PaymentMethod)
VALUES (1, GETDATE(), 150000, 'Momo');

