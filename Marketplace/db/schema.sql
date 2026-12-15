USE MarketplaceDB;
GO
CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO
CREATE TABLE Sellers (
    SellerID INT IDENTITY(1,1) PRIMARY KEY,
    SellerName NVARCHAR(100) NOT NULL UNIQUE,
    Rating DECIMAL(3, 2) NOT NULL DEFAULT 5.00 CHECK (Rating >= 1.00 AND Rating <= 5.00)
);
GO
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Phone NVARCHAR(20) NOT NULL,
    RoleID INT NOT NULL,
    SellerID INT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) 
        REFERENCES Roles(RoleID) ON DELETE CASCADE,
    CONSTRAINT FK_Users_Sellers FOREIGN KEY (SellerID) 
        REFERENCES Sellers(SellerID) ON DELETE SET NULL
);
GO
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO
CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(30) NOT NULL UNIQUE,
    Title NVARCHAR(150) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Price DECIMAL(10, 2) NOT NULL CHECK (Price > 0),
    Discount INT NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 90),
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    CategoryID INT NOT NULL,
    SellerID INT NOT NULL,
    ImagePath NVARCHAR(255) NULL,
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) 
        REFERENCES Categories(CategoryID) ON DELETE CASCADE,
    CONSTRAINT FK_Products_Sellers FOREIGN KEY (SellerID) 
        REFERENCES Sellers(SellerID) ON DELETE CASCADE
);
GO
CREATE TABLE Reviews (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NOT NULL,
    UserID INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
    Comment NVARCHAR(1000) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_Products FOREIGN KEY (ProductID) 
        REFERENCES Products(ProductID) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_Users FOREIGN KEY (UserID) 
        REFERENCES Users(UserID) ON DELETE CASCADE
);
GO
CREATE TABLE PickupPoints (
    PickupPointID INT IDENTITY(1,1) PRIMARY KEY,
    City NVARCHAR(100) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    WorkHours NVARCHAR(100) NOT NULL
);
GO
CREATE TABLE OrderStatuses (
    StatusID INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(50) NOT NULL UNIQUE
);
GO
CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    PickupPointID INT NOT NULL,
    StatusID INT NOT NULL,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(12, 2) NOT NULL CHECK (TotalAmount >= 0),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) 
        REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointID) 
        REFERENCES PickupPoints(PickupPointID) ON DELETE CASCADE,
    CONSTRAINT FK_Orders_OrderStatuses FOREIGN KEY (StatusID) 
        REFERENCES OrderStatuses(StatusID) ON DELETE CASCADE
);
GO
CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PriceAtPurchase DECIMAL(10, 2) NOT NULL CHECK (PriceAtPurchase >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) 
        REFERENCES Orders(OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductID) 
        REFERENCES Products(ProductID) ON DELETE NO ACTION
);
GO
INSERT INTO Roles (RoleName) VALUES 
(N'Администратор'),
(N'Пользователь'),
(N'Продавец');
GO
INSERT INTO Sellers (SellerName, Rating) VALUES
(N'ТехноМир Официальный', 4.92),
(N'Nordic Home Store', 4.85),
(N'UrbanStyle Brand', 4.70),
(N'СпортПрофи РФ', 4.88),
(N'SmartGadgets', 4.65);
GO
INSERT INTO Users (Login, PasswordHash, FullName, Email, Phone, RoleID, SellerID) VALUES
(N'admin', N'8C6976E5B5410415BDE908BD4DEE15DFB167A9C873FC4BB8A81F6F2AB448A918', N'Аксёнов Алексей Сергеевич', N'admin@marketplace.ru', N'+7 (999) 111-22-33', 1, NULL),
(N'ivanov', N'E606E38B0D8C19B24CF0EE3808183162EA7CD63FF7912DBB22B5E803286B4446', N'Иванов Дмитрий Петрович', N'ivanov.dp@mail.ru', N'+7 (916) 234-56-78', 2, NULL),
(N'smirnova', N'E606E38B0D8C19B24CF0EE3808183162EA7CD63FF7912DBB22B5E803286B4446', N'Смирнова Елена Викторовна', N'elena.smirnova@yandex.ru', N'+7 (925) 876-54-32', 2, NULL),
(N'seller', N'E606E38B0D8C19B24CF0EE3808183162EA7CD63FF7912DBB22B5E803286B4446', N'Козлов Артём Николаевич', N'seller@technomir.ru', N'+7 (903) 555-44-33', 3, 1);
GO
INSERT INTO Categories (CategoryName) VALUES
(N'Электроника'),
(N'Бытовая техника'),
(N'Одежда и обувь'),
(N'Дом и интерьер'),
(N'Спорт и отдых');
GO
INSERT INTO Products (Article, Title, Description, Price, Discount, StockQuantity, CategoryID, SellerID, ImagePath) VALUES
(N'MP-10001', N'Беспроводные наушники SoundPro ANC', N'Полноразмерные Bluetooth-наушники с активным шумоподавлением и автономностью до 40 часов.', 8990.00, 15, 25, 1, 1, N'res\Headphones.jpg'),
(N'MP-10002', N'Смарт-часы FitPulse Ultra', N'AMOLED-экран 1.78", измерение пульса и кислорода, влагозащита IP68, 100 спортивных режимов.', 6490.00, 20, 40, 1, 5, N'res\smartwatch.jpg'),
(N'MP-10003', N'Механическая клавиатура KeyMaster RGB', N'Игровая клавиатура на красных линейных переключателях с настраиваемой подсветкой.', 5290.00, 10, 18, 1, 1, N'res\keyboard.jpg'),
(N'MP-10004', N'Внешний аккумулятор PowerBank 20000 мАч', N'Поддержка быстрой зарядки PD 22.5 Вт, цифровой дисплей уровня заряда, 3 разъема.', 2490.00, 0, 60, 1, 5, N'res\powerbank.jpg'),
(N'MP-20001', N'Робот-пылесос CleanBot Laser S7', N'Лидар-навигация, сухая и влажная уборка, управление со смартфона, мощность всасывания 4000 Па.', 24990.00, 25, 12, 2, 1, N'res\robot_cleaner.jpg'),
(N'MP-20002', N'Кофеварка рожковая Barista Home', N'Давление помпы 15 бар, встроенный капучинатор для пышной молочной пенки, подогрев чашек.', 11990.00, 15, 9, 2, 2, N'res\cofevarka.jpg'),
(N'MP-20003', N'Умный электрический чайник ThermoGlass', N'Корпус из закаленного стекла, выбор температуры нагрева от 40 до 100 градусов, объем 1.7 л.', 3290.00, 5, 34, 2, 2, N'res\smartchainik.jpg'),
(N'MP-30001', N'Худи оверсайз базовое хлопковое', N'Плотность футера 340 г/м², 100% хлопок, свободный крой, цвет графитовый.', 3490.00, 30, 50, 3, 3, N'res\Hoody.jpg'),
(N'MP-30002', N'Кроссовки городские AirWalk Run', N'Легкая амортизирующая подошва ЭВА, дышащий текстильный верх для повседневной носки.', 5990.00, 20, 22, 3, 3, N'res\sneakers.jpg'),
(N'MP-30003', N'Рюкзак городской водоотталкивающий 22 л', N'Отделение для ноутбука до 15.6", скрытый карман антивор, анатомическая спинка.', 2890.00, 0, 30, 3, 3, N'res\Bag.jpg'),
(N'MP-40001', N'Настольная светодиодная лампа Minimal', N'Сенсорное управление, 3 режима цветовой температуры, гибкая стойка, защита зрения.', 1890.00, 10, 45, 4, 2, N'res\Lamp.jpg'),
(N'MP-40002', N'Набор керамической посуды Scandi (12 предметов)', N'Матовая глазурь, подходит для посудомоечной машины и СВЧ, на 4 персоны.', 4590.00, 15, 16, 4, 2, N'res\KeramicDish.jpg'),
(N'MP-40003', N'Плед вязаный крупной вязки 150х200 см', N'Мягкий гипоаллергенный акрил с добавлением шерсти мериноса, молочный оттенок.', 2790.00, 25, 28, 4, 2, N'res\Rug.jpg'),
(N'MP-50001', N'Коврик для йоги и фитнеса TPE 6 мм', N'Двухслойный нескользящий материал без запаха, ремень для переноски в комплекте.', 1590.00, 0, 55, 5, 4, N'res\kovrik.jpg'),
(N'MP-50002', N'Набор разборных гантелей 2x10 кг', N'Прорезиненные диски с антикоррозийным покрытием, стальной гриф с насечкой.', 4990.00, 10, 14, 5, 4, N'res\dumbbells.jpg');
GO

-- Пункты выдачи заказов (ПВЗ)
INSERT INTO PickupPoints (City, Address, WorkHours) VALUES
(N'Москва', N'ул. Тверская, д. 12, стр. 1', N'09:00 – 22:00 ежедневно'),
(N'Москва', N'пр-т Рязанский, д. 45, корп. 2', N'10:00 – 21:00 ежедневно'),
(N'Москва', N'ул. Профсоюзная, д. 78', N'09:00 – 21:00 ежедневно'),
(N'Санкт-Петербург', N'Невский проспект, д. 88', N'09:00 – 22:00 ежедневно'),
(N'Казань', N'ул. Баумана, д. 51', N'10:00 – 21:00 ежедневно');
GO

-- Статусы заказов
INSERT INTO OrderStatuses (StatusName) VALUES
(N'Оформлен'),
(N'В пути в ПВЗ'),
(N'Готов к выдаче'),
(N'Выдан'),
(N'Отменён');
GO
INSERT INTO Orders (UserID, PickupPointID, StatusID, OrderDate, TotalAmount) VALUES
(2, 1, 4, DATEADD(DAY, -10, GETDATE()), 12833.50),
(3, 2, 4, DATEADD(DAY, -7, GETDATE()), 18742.50),
(2, 1, 3, DATEADD(DAY, -3, GETDATE()), 7235.00),
(3, 4, 2, DATEADD(DAY, -1, GETDATE()), 8792.00),
(2, 3, 1, GETDATE(), 4491.00);
GO
INSERT INTO OrderItems (OrderID, ProductID, Quantity, PriceAtPurchase) VALUES
(1, 1, 1, 7641.50),
(1, 2, 1, 5192.00),
(2, 5, 1, 18742.50),
(3, 8, 2, 2443.00),
(3, 4, 1, 2349.00),
(4, 9, 1, 4792.00),
(4, 12, 1, 4000.00),
(5, 15, 1, 4491.00);
GO
INSERT INTO Reviews (ProductID, UserID, Rating, Comment, CreatedAt) VALUES
(1, 2, 5, N'Отличный звук и шумодав, батарею держат почти неделю при ежедневном использовании.', DATEADD(DAY, -5, GETDATE())),
(2, 2, 4, N'Хорошие часы за свои деньги, экран яркий, уведомления приходят без задержек.', DATEADD(DAY, -4, GETDATE())),
(5, 3, 5, N'Пылесос супер! Карту квартиры построил с первого раза, убирает очень чисто.', DATEADD(DAY, -2, GETDATE())),
(8, 2, 5, N'Плотный качественный хлопок, после стирки не сел. Буду брать еще в другом цвете.', DATEADD(DAY, -1, GETDATE()));
GO

