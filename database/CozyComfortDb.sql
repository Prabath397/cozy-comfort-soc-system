IF DB_ID(N'CozyComfortDb') IS NULL
BEGIN
    CREATE DATABASE CozyComfortDb;
END
GO

USE CozyComfortDb;
GO

IF OBJECT_ID('dbo.NotificationMessages', 'U') IS NOT NULL DROP TABLE dbo.NotificationMessages;
IF OBJECT_ID('dbo.ServiceRequests', 'U') IS NOT NULL DROP TABLE dbo.ServiceRequests;
IF OBJECT_ID('dbo.CustomerOrders', 'U') IS NOT NULL DROP TABLE dbo.CustomerOrders;
IF OBJECT_ID('dbo.InventoryItems', 'U') IS NOT NULL DROP TABLE dbo.InventoryItems;
IF OBJECT_ID('dbo.BlanketModels', 'U') IS NOT NULL DROP TABLE dbo.BlanketModels;
GO

CREATE TABLE dbo.BlanketModels
(
    Id INT NOT NULL PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Material NVARCHAR(120) NOT NULL,
    Size NVARCHAR(60) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    ProductionCapacityPerDay INT NOT NULL,
    LeadTimeDays INT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,
    Description NVARCHAR(500) NOT NULL
);

CREATE TABLE dbo.InventoryItems
(
    Id INT NOT NULL PRIMARY KEY,
    OwnerType NVARCHAR(60) NOT NULL,
    OwnerName NVARCHAR(120) NOT NULL,
    BlanketModelId INT NOT NULL,
    Quantity INT NOT NULL,
    CONSTRAINT FK_InventoryItems_BlanketModels FOREIGN KEY (BlanketModelId) REFERENCES dbo.BlanketModels(Id)
);

CREATE TABLE dbo.CustomerOrders
(
    Id INT NOT NULL PRIMARY KEY,
    CustomerName NVARCHAR(120) NOT NULL,
    CustomerEmail NVARCHAR(160) NOT NULL,
    BlanketModelId INT NOT NULL,
    Quantity INT NOT NULL,
    TotalAmount DECIMAL(18, 2) NOT NULL,
    Status NVARCHAR(80) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    CustomerNotified BIT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_CustomerOrders_BlanketModels FOREIGN KEY (BlanketModelId) REFERENCES dbo.BlanketModels(Id)
);

CREATE TABLE dbo.ServiceRequests
(
    Id INT NOT NULL PRIMARY KEY,
    SourceRole NVARCHAR(60) NOT NULL,
    TargetRole NVARCHAR(60) NOT NULL,
    BlanketModelId INT NOT NULL,
    Quantity INT NOT NULL,
    RelatedOrderId INT NULL,
    Status NVARCHAR(80) NOT NULL,
    Notes NVARCHAR(800) NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NOT NULL,
    CONSTRAINT FK_ServiceRequests_BlanketModels FOREIGN KEY (BlanketModelId) REFERENCES dbo.BlanketModels(Id),
    CONSTRAINT FK_ServiceRequests_CustomerOrders FOREIGN KEY (RelatedOrderId) REFERENCES dbo.CustomerOrders(Id)
);

CREATE TABLE dbo.NotificationMessages
(
    Id INT NOT NULL PRIMARY KEY,
    Role NVARCHAR(60) NOT NULL,
    Title NVARCHAR(160) NOT NULL,
    Message NVARCHAR(500) NOT NULL,
    IsRead BIT NOT NULL,
    CreatedAt DATETIME2 NOT NULL
);
GO

INSERT INTO dbo.BlanketModels
    (Id, Name, Material, Size, Price, ProductionCapacityPerDay, LeadTimeDays, ImageUrl, Description)
VALUES
    (1, 'CloudWeave Classic', 'Cotton fleece', 'Queen', 64.99, 80, 2, 'https://images.unsplash.com/photo-1583847268964-b28dc8f51f92?auto=format&fit=crop&w=900&q=80', 'Soft everyday blanket for bedrooms and guest rooms.'),
    (2, 'Alpine Wool Luxe', 'Merino wool', 'King', 119.50, 35, 5, 'https://images.unsplash.com/photo-1540574163026-643ea20ade25?auto=format&fit=crop&w=900&q=80', 'Premium warm blanket for cold weather and boutique stores.'),
    (3, 'Bamboo Breeze', 'Bamboo blend', 'Double', 79.00, 60, 3, 'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?auto=format&fit=crop&w=900&q=80', 'Lightweight breathable blanket for warm climates.'),
    (4, 'Kids Snuggle', 'Hypoallergenic microfiber', 'Single', 39.95, 100, 2, 'https://images.unsplash.com/photo-1616046229478-9901c5536a45?auto=format&fit=crop&w=900&q=80', 'Colorful child-friendly blanket with easy care fabric.'),
    (5, 'Hotel Comfort Pro', 'Cotton-polyester blend', 'Queen', 54.75, 120, 4, 'https://images.unsplash.com/photo-1595526114035-0d45ed16cfbf?auto=format&fit=crop&w=900&q=80', 'Durable bulk blanket designed for hotels and repeat washing.'),
    (6, 'Thermal Travel Throw', 'Thermal acrylic', 'Throw', 29.99, 150, 1, 'https://images.unsplash.com/photo-1519710164239-da123dc03ef4?auto=format&fit=crop&w=900&q=80', 'Compact throw blanket for travel, camping, and gift packs.');

INSERT INTO dbo.InventoryItems
    (Id, OwnerType, OwnerName, BlanketModelId, Quantity)
VALUES
    (1, 'Seller', 'Cozy Retail Store', 1, 7),
    (2, 'Seller', 'Cozy Retail Store', 2, 1),
    (3, 'Seller', 'Cozy Retail Store', 3, 4),
    (4, 'Seller', 'Cozy Retail Store', 4, 10),
    (5, 'Seller', 'Cozy Retail Store', 5, 2),
    (6, 'Seller', 'Cozy Retail Store', 6, 8),
    (7, 'Distributor', 'Metro Blanket Distributors', 1, 50),
    (8, 'Distributor', 'Metro Blanket Distributors', 2, 8),
    (9, 'Distributor', 'Metro Blanket Distributors', 3, 20),
    (10, 'Distributor', 'Metro Blanket Distributors', 4, 40),
    (11, 'Distributor', 'Metro Blanket Distributors', 5, 5),
    (12, 'Distributor', 'Metro Blanket Distributors', 6, 60),
    (13, 'Manufacturer', 'Cozy Comfort Factory', 1, 300),
    (14, 'Manufacturer', 'Cozy Comfort Factory', 2, 35),
    (15, 'Manufacturer', 'Cozy Comfort Factory', 3, 220),
    (16, 'Manufacturer', 'Cozy Comfort Factory', 4, 500),
    (17, 'Manufacturer', 'Cozy Comfort Factory', 5, 180),
    (18, 'Manufacturer', 'Cozy Comfort Factory', 6, 420);
GO
