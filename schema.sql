USE master;
GO

IF DB_ID('ShebaHubDB') IS NOT NULL
BEGIN
    ALTER DATABASE ShebaHubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ShebaHubDB;
END
GO

CREATE DATABASE ShebaHubDB;
GO

USE ShebaHubDB;
GO

CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(120) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Phone        NVARCHAR(20)  NOT NULL,
    Address      NVARCHAR(250) NOT NULL,
    Area         NVARCHAR(80)  NOT NULL,
    UserType     NVARCHAR(20)  NOT NULL CHECK (UserType IN ('SuperAdmin', 'Admin', 'Customer')),
    Status       NVARCHAR(20)  NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Pending', 'Suspended')),
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Categories (
    CategoryId   INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(80)  NOT NULL UNIQUE,
    Description  NVARCHAR(250) NULL,
    IsActive     BIT           NOT NULL DEFAULT 1
);

CREATE TABLE ServiceProviders (
    ProviderId        INT IDENTITY(1,1) PRIMARY KEY,
    OwnerId           INT           NOT NULL UNIQUE FOREIGN KEY REFERENCES Users(UserId),
    BusinessName      NVARCHAR(120) NOT NULL,
    PrimaryCategoryId INT           NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    ServiceArea       NVARCHAR(100) NOT NULL,
    ContactPhone      NVARCHAR(20)  NOT NULL,
    Bio               NVARCHAR(400) NULL,
    CommissionRate    DECIMAL(5,2)  NOT NULL DEFAULT 10.00 CHECK (CommissionRate >= 0 AND CommissionRate <= 50),
    Status            NVARCHAR(20)  NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Approved', 'Suspended')),
    CreatedAt         DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Services (
    ServiceId     INT IDENTITY(1,1) PRIMARY KEY,
    ProviderId    INT            NOT NULL FOREIGN KEY REFERENCES ServiceProviders(ProviderId),
    CategoryId    INT            NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    ServiceTitle  NVARCHAR(120)  NOT NULL,
    BasePrice     DECIMAL(10,2)  NOT NULL CHECK (BasePrice > 0),
    DailySlots    INT            NOT NULL CHECK (DailySlots >= 0),
    MinSlotsAlert INT            NOT NULL DEFAULT 2 CHECK (MinSlotsAlert >= 0),
    Description   NVARCHAR(500)  NULL,
    ImagePath     NVARCHAR(255)  NULL,
    IsAvailable   BIT            NOT NULL DEFAULT 1
);

CREATE TABLE OpenJobs (
    JobId          INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId     INT            NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    CategoryId     INT            NOT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    JobTitle       NVARCHAR(140)  NOT NULL,
    JobDescription NVARCHAR(600)  NOT NULL,
    ServiceArea    NVARCHAR(80)   NOT NULL,
    BudgetMin      DECIMAL(10,2)  NOT NULL CHECK (BudgetMin > 0),
    BudgetMax      DECIMAL(10,2)  NOT NULL,
    PreferredDate  DATE           NOT NULL,
    Status         NVARCHAR(20)   NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'Assigned', 'Completed', 'Cancelled')),
    CreatedAt      DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_OpenJobs_Budget CHECK (BudgetMax >= BudgetMin)
);

CREATE TABLE JobBids (
    BidId          INT IDENTITY(1,1) PRIMARY KEY,
    JobId          INT            NOT NULL FOREIGN KEY REFERENCES OpenJobs(JobId),
    ProviderId     INT            NOT NULL FOREIGN KEY REFERENCES ServiceProviders(ProviderId),
    BidAmount      DECIMAL(10,2)  NOT NULL CHECK (BidAmount > 0),
    EstimatedHours INT            NOT NULL CHECK (EstimatedHours > 0),
    ProposalNote   NVARCHAR(400)  NOT NULL,
    BidStatus      NVARCHAR(20)   NOT NULL DEFAULT 'Pending' CHECK (BidStatus IN ('Pending', 'Accepted', 'Rejected')),
    CreatedAt      DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_JobBids_Job_Provider UNIQUE (JobId, ProviderId)
);

CREATE TABLE Cart (
    CartId     INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT      NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    ServiceId  INT      NOT NULL FOREIGN KEY REFERENCES Services(ServiceId),
    Quantity   INT      NOT NULL CHECK (Quantity > 0),
    AddedDate  DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT UQ_Cart_Customer_Service UNIQUE (CustomerId, ServiceId)
);

CREATE TABLE Orders (
    OrderId            INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId         INT           NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    OrderDate          DATETIME      NOT NULL DEFAULT GETDATE(),
    TotalAmount        DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    PlatformCommission DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (PlatformCommission >= 0),
    PaymentMethod      NVARCHAR(30)  NOT NULL CHECK (PaymentMethod IN ('bKash', 'Nagad', 'Card', 'CashOnService')),
    OrderStatus        NVARCHAR(20)  NOT NULL DEFAULT 'Confirmed' CHECK (OrderStatus IN ('Confirmed', 'InProgress', 'Completed', 'Cancelled'))
);

CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId     INT           NOT NULL FOREIGN KEY REFERENCES Orders(OrderId),
    ServiceId   INT           NOT NULL FOREIGN KEY REFERENCES Services(ServiceId),
    ProviderId  INT           NOT NULL FOREIGN KEY REFERENCES ServiceProviders(ProviderId),
    Quantity    INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice   DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0),
    Subtotal    AS (Quantity * UnitPrice) PERSISTED
);

CREATE TABLE Reviews (
    ReviewId   INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT           NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    ServiceId  INT           NOT NULL FOREIGN KEY REFERENCES Services(ServiceId),
    ProviderId INT           NOT NULL FOREIGN KEY REFERENCES ServiceProviders(ProviderId),
    Rating     INT           NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment    NVARCHAR(500) NULL,
    ReviewDate DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Offers (
    OfferId         INT IDENTITY(1,1) PRIMARY KEY,
    ServiceId       INT           NOT NULL FOREIGN KEY REFERENCES Services(ServiceId),
    OfferTitle      NVARCHAR(100) NOT NULL,
    DiscountPercent DECIMAL(5,2)  NOT NULL CHECK (DiscountPercent > 0 AND DiscountPercent <= 90),
    StartDate       DATE          NOT NULL,
    EndDate         DATE          NOT NULL,
    CONSTRAINT CK_Offers_Dates CHECK (EndDate >= StartDate)
);
GO

INSERT INTO Users (FullName, Email, PasswordHash, Phone, Address, Area, UserType, Status) VALUES
('System Owner (Dev)', 'superadmin@shebahub.bd', 'hash_sa_123', '01700000001', 'House 12, Road 5, Banani', 'Banani', 'SuperAdmin', 'Active'),
('Rafiqul Islam', 'rafiq@dhakacool.bd', 'hash_adm_101', '01711223344', 'Shop 4, Mirpur-10 Circle', 'Mirpur', 'Admin', 'Active'),
('Nusrat Jahan', 'nusrat@cleanpro.bd', 'hash_adm_102', '01822334455', 'Suite 2B, Dhanmondi-27', 'Dhanmondi', 'Admin', 'Active'),
('Kamal Hossain', 'kamal@quickfix.bd', 'hash_adm_103', '01933445566', 'Plot 9, Sector 7, Uttara', 'Uttara', 'Admin', 'Pending'),
('Tanvir Ahmed', 'tanvir@customer.bd', 'hash_cus_201', '01611112222', 'Apt 5A, Bashundhara R/A', 'Bashundhara', 'Customer', 'Active'),
('Farhana Yasmin', 'farhana@customer.bd', 'hash_cus_202', '01722223333', 'House 18, Gulshan-2', 'Gulshan', 'Customer', 'Active'),
('Mehedi Hasan', 'mehedi@customer.bd', 'hash_cus_203', '01833334444', 'Flat 3C, Mohammadpur', 'Mohammadpur', 'Customer', 'Active'),
('Sadia Afrin', 'sadia@customer.bd', 'hash_cus_204', '01944445555', 'Road 11, Banani', 'Banani', 'Customer', 'Active');

INSERT INTO Categories (CategoryName, Description, IsActive) VALUES
('AC & Appliance Repair', 'Split/Window AC servicing, gas refill, fridge & washing machine repair', 1),
('Home Cleaning', 'Deep kitchen, bathroom, sofa, and full-apartment sanitization', 1),
('Plumbing & Sanitary', 'Pipe leak repair, water tank cleaning, tap & commode installation', 1),
('Electrical & Wiring', 'IPS/UPS setup, circuit breaker, fan, and home wiring', 1);

INSERT INTO ServiceProviders (OwnerId, BusinessName, PrimaryCategoryId, ServiceArea, ContactPhone, Bio, CommissionRate, Status) VALUES
(2, 'DhakaCool Experts', 1, 'Mirpur', '01711223344', 'Certified HVAC & AC technicians serving Dhaka North.', 10.00, 'Approved'),
(3, 'CleanPro BD', 2, 'Dhanmondi', '01822334455', 'Eco-friendly deep home and office cleaning crew.', 10.00, 'Approved'),
(4, 'QuickFix Plumbing', 3, 'Uttara', '01933445566', '24/7 emergency plumbing and sanitary specialists.', 12.00, 'Pending');

INSERT INTO Services (ProviderId, CategoryId, ServiceTitle, BasePrice, DailySlots, MinSlotsAlert, Description, ImagePath, IsAvailable) VALUES
(1, 1, 'Split AC Master Servicing (1-2 Ton)', 1200.00, 6, 2, 'Complete indoor/outdoor jet wash, filter & coil cleaning.', 'img/ac_master.png', 1),
(1, 1, 'AC Gas Refill (R32 / R410A)', 2800.00, 1, 2, 'Full refrigerant pressure check and top-up.', 'img/ac_gas.png', 1),
(2, 2, '3-Bedroom Apartment Deep Clean', 3500.00, 4, 2, '4-person team with steam & antibacterial treatment.', 'img/deep_clean.png', 1),
(2, 2, 'Sofa & Carpet Steam Shampoo', 1500.00, 5, 2, '5-seater fabric sofa deep extraction.', 'img/sofa_clean.png', 1),
(3, 3, 'Emergency Sink & Pipe Leak Fix', 800.00, 3, 2, 'Same-day pipe sealing and valve replacement.', 'img/plumbing.png', 1);

INSERT INTO OpenJobs (CustomerId, CategoryId, JobTitle, JobDescription, ServiceArea, BudgetMin, BudgetMax, PreferredDate, Status) VALUES
(5, 1, '2 Split ACs Not Cooling in Bashundhara', 'Both 1.5-ton Gree ACs blowing warm air. Need inspection + gas check.', 'Bashundhara', 2000.00, 4500.00, '2026-12-15', 'Open'),
(6, 2, 'Post-Renovation Full Duplex Cleaning', 'Dust and paint spot removal across 2,400 sq ft duplex.', 'Gulshan', 4000.00, 6500.00, '2026-12-16', 'Assigned'),
(7, 3, 'Overhead Water Tank Cleaning (2000L)', 'Need hygienic scrubbing and chlorination of rooftop tank.', 'Mohammadpur', 1200.00, 2000.00, '2026-12-17', 'Open');

INSERT INTO JobBids (JobId, ProviderId, BidAmount, EstimatedHours, ProposalNote, BidStatus) VALUES
(1, 1, 3200.00, 3, 'Can inspect both units tomorrow at 11 AM with R32 gauge.', 'Pending'),
(2, 2, 5200.00, 6, '5-member crew with industrial vacuum & scraper.', 'Accepted'),
(3, 3, 1500.00, 2, 'Food-grade disinfectant wash included.', 'Pending');

INSERT INTO Cart (CustomerId, ServiceId, Quantity) VALUES
(5, 1, 2),
(6, 4, 1),
(7, 3, 1);

INSERT INTO Orders (CustomerId, OrderDate, TotalAmount, PlatformCommission, PaymentMethod, OrderStatus) VALUES
(5, '2026-12-01 10:30:00', 2400.00, 240.00, 'bKash', 'Completed'),
(6, '2026-12-03 14:15:00', 3500.00, 350.00, 'Card', 'Completed'),
(7, '2026-12-05 09:45:00', 1500.00, 150.00, 'Nagad', 'Confirmed');

INSERT INTO OrderItems (OrderId, ServiceId, ProviderId, Quantity, UnitPrice) VALUES
(1, 1, 1, 2, 1200.00),
(2, 3, 2, 1, 3500.00),
(3, 4, 2, 1, 1500.00);

INSERT INTO Reviews (CustomerId, ServiceId, ProviderId, Rating, Comment) VALUES
(5, 1, 1, 5, 'Technicians arrived on time and cleaned both ACs thoroughly.'),
(6, 3, 2, 4, 'Very thorough kitchen and glass cleaning, slight delay on arrival.'),
(7, 4, 2, 5, 'Sofa looks brand new, zero chemical smell!');

INSERT INTO Offers (ServiceId, OfferTitle, DiscountPercent, StartDate, EndDate) VALUES
(1, 'Winter AC Tune-Up 15% Off', 15.00, '2026-12-01', '2026-12-31'),
(3, 'Year-End Deep Clean 20% Off', 20.00, '2026-12-05', '2026-12-25'),
(4, 'Weekend Sofa Care 10% Off', 10.00, '2026-12-01', '2026-12-20');
GO

SELECT UserId, FullName, UserType, Status
FROM Users
WHERE Email = 'rafiq@dhakacool.bd' AND PasswordHash = 'hash_adm_101' AND Status = 'Active';

SELECT s.ServiceId, s.ServiceTitle, c.CategoryName, sp.BusinessName, sp.ServiceArea, s.BasePrice
FROM Services s
JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
JOIN Categories c ON s.CategoryId = c.CategoryId
WHERE sp.Status = 'Approved' AND s.BasePrice BETWEEN 1000 AND 3000;

SELECT s.ServiceId, s.ServiceTitle, s.BasePrice, s.DailySlots, sp.BusinessName
FROM Services s
JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
JOIN Categories c ON s.CategoryId = c.CategoryId
WHERE c.CategoryName = 'AC & Appliance Repair'
  AND sp.ServiceArea = 'Mirpur'
  AND s.DailySlots > 0
  AND s.IsAvailable = 1;

SELECT s.ServiceId, s.ServiceTitle, s.Description, s.BasePrice, sp.BusinessName
FROM Services s
JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
WHERE sp.Status = 'Approved'
  AND (s.ServiceTitle LIKE '%AC%' OR s.Description LIKE '%AC%');

SELECT c.CartId, s.ServiceTitle, sp.BusinessName, c.Quantity, s.BasePrice,
       (c.Quantity * s.BasePrice) AS LineTotal
FROM Cart c
JOIN Services s ON c.ServiceId = s.ServiceId
JOIN ServiceProviders sp ON s.ProviderId = sp.ProviderId
WHERE c.CustomerId = 5;
GO
-- End of schema.sql
GO
BEGIN TRANSACTION;
-- This transaction is for order processing, not part of schema definition
    INSERT INTO Orders (CustomerId, TotalAmount, PlatformCommission, PaymentMethod, OrderStatus)
    VALUES (5, 2400.00, 240.00, 'bKash', 'Confirmed');

    DECLARE @NewOrderId INT = SCOPE_IDENTITY();

    INSERT INTO OrderItems (OrderId, ServiceId, ProviderId, Quantity, UnitPrice)
    SELECT @NewOrderId, c.ServiceId, s.ProviderId, c.Quantity, s.BasePrice
    FROM Cart c
    JOIN Services s ON c.ServiceId = s.ServiceId
    WHERE c.CustomerId = 5;

    UPDATE s
    SET s.DailySlots = s.DailySlots - c.Quantity
    FROM Services s
    JOIN Cart c ON s.ServiceId = c.ServiceId
    WHERE c.CustomerId = 5;

    DELETE FROM Cart WHERE CustomerId = 5;
COMMIT TRANSACTION;

SELECT sp.ProviderId, sp.BusinessName,
       COUNT(DISTINCT oi.OrderId) AS TotalOrders,
       SUM(oi.Subtotal) AS GrossRevenue,
       SUM(oi.Subtotal * (sp.CommissionRate / 100.0)) AS PlatformFee,
       SUM(oi.Subtotal * (1 - sp.CommissionRate / 100.0)) AS NetEarnings
FROM OrderItems oi
JOIN ServiceProviders sp ON oi.ProviderId = sp.ProviderId
WHERE sp.ProviderId = 1
GROUP BY sp.ProviderId, sp.BusinessName;

SELECT ServiceId, ServiceTitle, DailySlots, MinSlotsAlert
FROM Services
WHERE ProviderId = 1 AND DailySlots < MinSlotsAlert;

SELECT r.ReviewId, u.FullName AS ReviewerName, r.Rating, r.Comment, r.ReviewDate
FROM Reviews r
JOIN Users u ON r.CustomerId = u.UserId
WHERE r.ServiceId = 1
ORDER BY r.ReviewDate DESC;

SELECT sp.ProviderId, sp.BusinessName, COUNT(r.ReviewId) AS ReviewCount,
       AVG(CAST(r.Rating AS FLOAT)) AS AvgRating
FROM ServiceProviders sp
JOIN Reviews r ON sp.ProviderId = r.ProviderId
GROUP BY sp.ProviderId, sp.BusinessName
HAVING AVG(CAST(r.Rating AS FLOAT)) < 2.5;

UPDATE ServiceProviders SET Status = 'Suspended' WHERE ProviderId = 3;
UPDATE Users SET Status = 'Suspended'
WHERE UserId = (SELECT OwnerId FROM ServiceProviders WHERE ProviderId = 3);

SELECT o.OfferId, o.OfferTitle, s.ServiceTitle, s.BasePrice, o.DiscountPercent,
       ROUND(s.BasePrice * (1 - o.DiscountPercent / 100.0), 2) AS DiscountedPrice,
       o.StartDate, o.EndDate
FROM Offers o
JOIN Services s ON o.ServiceId = s.ServiceId
WHERE CAST(GETDATE() AS DATE) BETWEEN o.StartDate AND o.EndDate;

SELECT j.JobId, j.JobTitle, c.CategoryName, j.ServiceArea,
       j.BudgetMin, j.BudgetMax, j.PreferredDate,
       COUNT(b.BidId) AS TotalBids
FROM OpenJobs j
JOIN Categories c ON j.CategoryId = c.CategoryId
LEFT JOIN JobBids b ON j.JobId = b.JobId
WHERE j.Status = 'Open'
GROUP BY j.JobId, j.JobTitle, c.CategoryName, j.ServiceArea, j.BudgetMin, j.BudgetMax, j.PreferredDate;
GO

IF EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'sa' AND is_disabled = 0) BEGIN TRY EXEC sp_changedbowner 'sa'; END TRY BEGIN CATCH END CATCH
BEGIN
    BEGIN TRY
        EXEC sp_changedbowner 'sa';
    END TRY
    BEGIN CATCH
    END CATCH
END
GO

SELECT
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS ChildTable,
    COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS ChildColumn,
    OBJECT_NAME(fk.referenced_object_id) AS ParentTable,
    COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS ParentColumn
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
ORDER BY ChildTable, ForeignKeyName;
GO

