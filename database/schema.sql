/* ===============================================================
   AutoHubDB - Phase 2
   SCHEMA + OBJECTS (no data)
   Run this FIRST.
   =============================================================== */

------------------------------------------------------------
-- 0) Create / Recreate Database
------------------------------------------------------------
-- Switch to master to drop database safely
USE master;
GO

-- Close existing connections and drop database
IF DB_ID('AutoHubDB') IS NOT NULL
BEGIN
    -- Kill all active connections except current session
    DECLARE @kill VARCHAR(8000) = '';
    SELECT @kill = @kill + 'KILL ' + CONVERT(VARCHAR(5), session_id) + ';'
    FROM sys.dm_exec_sessions
    WHERE database_id = DB_ID('AutoHubDB')
      AND session_id <> @@SPID;  -- Exclude current session
    
    IF LEN(@kill) > 0
        EXEC(@kill);
    
    -- Set to single user and drop
    ALTER DATABASE AutoHubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AutoHubDB;
END;
GO

CREATE DATABASE AutoHubDB;
GO

ALTER DATABASE AutoHubDB SET RECOVERY SIMPLE;
GO

USE AutoHubDB;
GO

/* ===============================================================
   DROP ALL EXISTING OBJECTS (in dependency order)
   =============================================================== */

-- Drop triggers first
IF OBJECT_ID('dbo.trg_Review_InsteadOfInsert', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_Review_InsteadOfInsert;
IF OBJECT_ID('dbo.trg_OrderItem_Insert', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_OrderItem_Insert;
IF OBJECT_ID('dbo.trg_Listing_InsteadOfDelete', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_Listing_InsteadOfDelete;
IF OBJECT_ID('dbo.trg_Payment_Insert', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_Payment_Insert;
IF OBJECT_ID('dbo.trg_Listing_Status_Audit', 'TR') IS NOT NULL DROP TRIGGER dbo.trg_Listing_Status_Audit;
GO

-- Drop stored procedures
IF OBJECT_ID('dbo.sp_AcceptOffer', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_AcceptOffer;
IF OBJECT_ID('dbo.sp_GetUserStats', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetUserStats;
IF OBJECT_ID('dbo.sp_SearchActiveListings', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_SearchActiveListings;
IF OBJECT_ID('dbo.sp_GetValuationRange', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_GetValuationRange;
IF OBJECT_ID('dbo.sp_CreateOrder', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CreateOrder;
GO

-- Drop functions
IF OBJECT_ID('dbo.ufn_GetSellerListings', 'TF') IS NOT NULL DROP FUNCTION dbo.ufn_GetSellerListings;
IF OBJECT_ID('dbo.ufn_CalculateDiscountedPrice', 'FN') IS NOT NULL DROP FUNCTION dbo.ufn_CalculateDiscountedPrice;
IF OBJECT_ID('dbo.ufn_GetPartFitment', 'TF') IS NOT NULL DROP FUNCTION dbo.ufn_GetPartFitment;
IF OBJECT_ID('dbo.ufn_NormalizeCondition', 'FN') IS NOT NULL DROP FUNCTION dbo.ufn_NormalizeCondition;
GO

-- Drop views
IF OBJECT_ID('dbo.vwVehicleDetails', 'V') IS NOT NULL DROP VIEW dbo.vwVehicleDetails;
IF OBJECT_ID('dbo.vwOrderSummary', 'V') IS NOT NULL DROP VIEW dbo.vwOrderSummary;
IF OBJECT_ID('dbo.vwPartFitment', 'V') IS NOT NULL DROP VIEW dbo.vwPartFitment;
IF OBJECT_ID('dbo.vwActiveListings', 'V') IS NOT NULL DROP VIEW dbo.vwActiveListings;
GO

-- Drop indexes (non-clustered)
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ViewEvent_Listing' AND object_id = OBJECT_ID('dbo.ViewEvent')) DROP INDEX IX_ViewEvent_Listing ON dbo.ViewEvent;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PriceHistory_Listing' AND object_id = OBJECT_ID('dbo.PriceHistory')) DROP INDEX IX_PriceHistory_Listing ON dbo.PriceHistory;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Appraisal_Vehicle' AND object_id = OBJECT_ID('dbo.Appraisal')) DROP INDEX IX_Appraisal_Vehicle ON dbo.Appraisal;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Payment_OrderStatus' AND object_id = OBJECT_ID('dbo.Payment')) DROP INDEX IX_Payment_OrderStatus ON dbo.Payment;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Order_BuyerStatus' AND object_id = OBJECT_ID('dbo.[Order]')) DROP INDEX IX_Order_BuyerStatus ON dbo.[Order];
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'UX_Vehicle_VIN' AND object_id = OBJECT_ID('dbo.Vehicle')) DROP INDEX UX_Vehicle_VIN ON dbo.Vehicle;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Offer_ListingStatus' AND object_id = OBJECT_ID('dbo.Offer')) DROP INDEX IX_Offer_ListingStatus ON dbo.Offer;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Listing_StatusSeller' AND object_id = OBJECT_ID('dbo.Listing')) DROP INDEX IX_Listing_StatusSeller ON dbo.Listing;
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_User_Email' AND object_id = OBJECT_ID('dbo.[User]')) DROP INDEX IX_User_Email ON dbo.[User];
GO

-- Drop tables in reverse dependency order
IF OBJECT_ID('dbo.AuditLog', 'U') IS NOT NULL DROP TABLE dbo.AuditLog;
IF OBJECT_ID('dbo.Inspection', 'U') IS NOT NULL DROP TABLE dbo.Inspection;
IF OBJECT_ID('dbo.Appraisal', 'U') IS NOT NULL DROP TABLE dbo.Appraisal;
IF OBJECT_ID('dbo.ViewEvent', 'U') IS NOT NULL DROP TABLE dbo.ViewEvent;
IF OBJECT_ID('dbo.PriceHistory', 'U') IS NOT NULL DROP TABLE dbo.PriceHistory;
IF OBJECT_ID('dbo.Review', 'U') IS NOT NULL DROP TABLE dbo.Review;
IF OBJECT_ID('dbo.Shipment', 'U') IS NOT NULL DROP TABLE dbo.Shipment;
IF OBJECT_ID('dbo.Payment', 'U') IS NOT NULL DROP TABLE dbo.Payment;
IF OBJECT_ID('dbo.OrderItem', 'U') IS NOT NULL DROP TABLE dbo.OrderItem;
IF OBJECT_ID('dbo.[Order]', 'U') IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Offer', 'U') IS NOT NULL DROP TABLE dbo.Offer;
IF OBJECT_ID('dbo.ListingImage', 'U') IS NOT NULL DROP TABLE dbo.ListingImage;
IF OBJECT_ID('dbo.Listing', 'U') IS NOT NULL DROP TABLE dbo.Listing;
IF OBJECT_ID('dbo.PartFitment', 'U') IS NOT NULL DROP TABLE dbo.PartFitment;
IF OBJECT_ID('dbo.Part', 'U') IS NOT NULL DROP TABLE dbo.Part;
IF OBJECT_ID('dbo.PartCategory', 'U') IS NOT NULL DROP TABLE dbo.PartCategory;
IF OBJECT_ID('dbo.Vehicle', 'U') IS NOT NULL DROP TABLE dbo.Vehicle;
IF OBJECT_ID('dbo.ModelYear', 'U') IS NOT NULL DROP TABLE dbo.ModelYear;
IF OBJECT_ID('dbo.Model', 'U') IS NOT NULL DROP TABLE dbo.Model;
IF OBJECT_ID('dbo.Make', 'U') IS NOT NULL DROP TABLE dbo.Make;
IF OBJECT_ID('dbo.KYCVerification', 'U') IS NOT NULL DROP TABLE dbo.KYCVerification;
IF OBJECT_ID('dbo.Address', 'U') IS NOT NULL DROP TABLE dbo.Address;
IF OBJECT_ID('dbo.UserRole', 'U') IS NOT NULL DROP TABLE dbo.UserRole;
IF OBJECT_ID('dbo.Role', 'U') IS NOT NULL DROP TABLE dbo.Role;
IF OBJECT_ID('dbo.[User]', 'U') IS NOT NULL DROP TABLE dbo.[User];
GO

/* ===============================================================
   1) PARTITION FUNCTION & SCHEME  (for PriceHistory, ViewEvent)
   =============================================================== */

IF EXISTS (SELECT * FROM sys.partition_schemes WHERE name = 'psDateByMonth')
    DROP PARTITION SCHEME psDateByMonth;
IF EXISTS (SELECT * FROM sys.partition_functions WHERE name = 'pfDateByMonth')
    DROP PARTITION FUNCTION pfDateByMonth;
GO

-- Create partition function with explicit date values
DECLARE @y INT = YEAR(GETDATE());
DECLARE @sql NVARCHAR(MAX) = N'CREATE PARTITION FUNCTION pfDateByMonth (DATETIME2) AS RANGE RIGHT FOR VALUES (';

DECLARE @dateList NVARCHAR(MAX) = '';
DECLARE @d DATETIME2 = CAST(DATEFROMPARTS(@y-2, 1, 1) AS DATETIME2);
DECLARE @endDate DATETIME2 = DATEADD(MONTH, 60, @d);

WHILE @d < @endDate
BEGIN
    -- Use format 120 (ODBC canonical) to avoid T separator issues
    SET @dateList += '''' + CONVERT(VARCHAR(30), @d, 120) + ''',';
    SET @d = DATEADD(MONTH, 1, @d);
END

-- Remove trailing comma
IF LEN(@dateList) > 0
    SET @dateList = LEFT(@dateList, LEN(@dateList) - 1);

SET @sql += @dateList + N')';

EXEC sys.sp_executesql @sql;
GO

CREATE PARTITION SCHEME psDateByMonth
AS PARTITION pfDateByMonth
ALL TO ([PRIMARY]);
GO

/* ===============================================================
   2) CORE TABLES (User, Role, Address, KYC)
   =============================================================== */

CREATE TABLE dbo.[User] (
    user_id        INT IDENTITY(1,1) PRIMARY KEY,
    email          VARCHAR(256) NOT NULL UNIQUE,
    password_hash  VARBINARY(64) NOT NULL,
    full_name      NVARCHAR(120) NOT NULL,
    phone          VARCHAR(32) NULL,
    created_at     DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    status         VARCHAR(16) NOT NULL DEFAULT 'ACTIVE'
        CHECK (status IN ('ACTIVE','SUSPENDED','DELETED'))
);

CREATE TABLE dbo.Role (
    role_id   INT IDENTITY(1,1) PRIMARY KEY,
    role_name VARCHAR(64) NOT NULL UNIQUE
);

CREATE TABLE dbo.UserRole (
    user_id     INT NOT NULL,
    role_id     INT NOT NULL,
    assigned_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_UserRole PRIMARY KEY (user_id, role_id),
    CONSTRAINT FK_UserRole_User FOREIGN KEY (user_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_UserRole_Role FOREIGN KEY (role_id)
        REFERENCES dbo.Role(role_id)
);

CREATE TABLE dbo.Address (
    address_id   INT IDENTITY(1,1) PRIMARY KEY,
    user_id      INT NOT NULL,
    line1        NVARCHAR(120) NOT NULL,
    city         NVARCHAR(80) NOT NULL,
    state        NVARCHAR(80) NULL,
    country      NVARCHAR(80) NOT NULL,
    postal_code  NVARCHAR(20) NULL,
    is_default   BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Address_User FOREIGN KEY (user_id)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.KYCVerification (
    kyc_id       INT IDENTITY(1,1) PRIMARY KEY,
    user_id      INT NOT NULL,
    document_type VARCHAR(32) NOT NULL,
    doc_no       VARCHAR(64) NOT NULL,
    status       VARCHAR(16) NOT NULL
        CHECK (status IN ('PENDING','VERIFIED','REJECTED')),
    verified_at  DATETIME2 NULL,
    CONSTRAINT FK_KYC_User FOREIGN KEY (user_id)
        REFERENCES dbo.[User](user_id)
);

/* ===============================================================
   3) CATALOG / FITMENT (Make/Model/Year, Vehicle, Part, PartFitment)
   =============================================================== */

CREATE TABLE dbo.Make (
    make_id   INT IDENTITY(1,1) PRIMARY KEY,
    make_name NVARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE dbo.Model (
    model_id   INT IDENTITY(1,1) PRIMARY KEY,
    make_id    INT NOT NULL,
    model_name NVARCHAR(80) NOT NULL,
    CONSTRAINT FK_Model_Make FOREIGN KEY (make_id)
        REFERENCES dbo.Make(make_id)
);

CREATE TABLE dbo.ModelYear (
    modelyear_id INT IDENTITY(1,1) PRIMARY KEY,
    model_id     INT NOT NULL,
    [year]       INT NOT NULL
        CHECK ([year] BETWEEN 1980 AND YEAR(GETDATE()) + 1),
    CONSTRAINT FK_ModelYear_Model FOREIGN KEY (model_id)
        REFERENCES dbo.Model(model_id)
);

CREATE TABLE dbo.Vehicle (
    vehicle_id      INT IDENTITY(1,1) PRIMARY KEY,
    vin             VARCHAR(32) NULL,  -- UNIQUE constraint removed; using filtered unique index instead
    modelyear_id    INT NOT NULL,
    mileage_km      INT NOT NULL DEFAULT 0,
    fuel_type       VARCHAR(20) NOT NULL DEFAULT 'PETROL',
    transmission    VARCHAR(20) NOT NULL DEFAULT 'AUTO',
    body_type       VARCHAR(20) NOT NULL DEFAULT 'SEDAN',
    condition_grade TINYINT NOT NULL
        CHECK (condition_grade BETWEEN 1 AND 5),
    created_by      INT NOT NULL,
    created_at      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Vehicle_ModelYear FOREIGN KEY (modelyear_id)
        REFERENCES dbo.ModelYear(modelyear_id),
    CONSTRAINT FK_Vehicle_User FOREIGN KEY (created_by)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.PartCategory (
    category_id INT IDENTITY(1,1) PRIMARY KEY,
    parent_id   INT NULL,
    name        NVARCHAR(120) NOT NULL,
    CONSTRAINT FK_PartCategory_Parent FOREIGN KEY (parent_id)
        REFERENCES dbo.PartCategory(category_id)
);

CREATE TABLE dbo.Part (
    part_id     INT IDENTITY(1,1) PRIMARY KEY,
    sku         VARCHAR(64) NOT NULL UNIQUE,
    name        NVARCHAR(120) NOT NULL,
    brand       NVARCHAR(80) NULL,
    category_id INT NOT NULL,
    created_by  INT NOT NULL,
    created_at  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Part_Category FOREIGN KEY (category_id)
        REFERENCES dbo.PartCategory(category_id),
    CONSTRAINT FK_Part_User FOREIGN KEY (created_by)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.PartFitment (
    part_id      INT NOT NULL,
    modelyear_id INT NOT NULL,
    notes        NVARCHAR(200) NULL,
    CONSTRAINT PK_PartFitment PRIMARY KEY (part_id, modelyear_id),
    CONSTRAINT FK_PartFitment_Part FOREIGN KEY (part_id)
        REFERENCES dbo.Part(part_id),
    CONSTRAINT FK_PartFitment_ModelYear FOREIGN KEY (modelyear_id)
        REFERENCES dbo.ModelYear(modelyear_id)
);

/* ===============================================================
   4) COMMERCE TABLES (Listing, Offer, Order, Payment, Shipment, Review)
   =============================================================== */

CREATE TABLE dbo.Listing (
    listing_id    INT IDENTITY(1,1) PRIMARY KEY,
    seller_id     INT NOT NULL,
    item_type     VARCHAR(10) NOT NULL
        CHECK (item_type IN ('VEHICLE','PART')),
    vehicle_id    INT NULL,
    part_id       INT NULL,
    title         NVARCHAR(160) NOT NULL,
    [description] NVARCHAR(MAX) NULL,
    price_decimal DECIMAL(12,2) NOT NULL CHECK (price_decimal >= 0),
    currency      CHAR(3) NOT NULL DEFAULT 'USD',
    quantity      INT NOT NULL DEFAULT 1,
    [status]      VARCHAR(16) NOT NULL DEFAULT 'ACTIVE'
        CHECK ([status] IN ('ACTIVE','PENDING','SOLD','WITHDRAWN')),
    created_at    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Listing_User FOREIGN KEY (seller_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_Listing_Vehicle FOREIGN KEY (vehicle_id)
        REFERENCES dbo.Vehicle(vehicle_id),
    CONSTRAINT FK_Listing_Part FOREIGN KEY (part_id)
        REFERENCES dbo.Part(part_id),
    CONSTRAINT CK_Listing_TypePair CHECK (
        (item_type = 'VEHICLE' AND vehicle_id IS NOT NULL AND part_id IS NULL) OR
        (item_type = 'PART'    AND part_id   IS NOT NULL AND vehicle_id IS NULL)
    )
);

CREATE TABLE dbo.ListingImage (
    image_id   INT IDENTITY(1,1) PRIMARY KEY,
    listing_id INT NOT NULL,
    url        NVARCHAR(512) NOT NULL,
    is_primary BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ListingImage_Listing FOREIGN KEY (listing_id)
        REFERENCES dbo.Listing(listing_id)
);

CREATE TABLE dbo.Offer (
    offer_id     INT IDENTITY(1,1) PRIMARY KEY,
    listing_id   INT NOT NULL,
    buyer_id     INT NOT NULL,
    offer_amount DECIMAL(12,2) NOT NULL,
    currency     CHAR(3) NOT NULL DEFAULT 'USD',
    [status]     VARCHAR(16) NOT NULL
        CHECK ([status] IN ('PENDING','ACCEPTED','DECLINED','EXPIRED','WITHDRAWN')),
    created_at   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Offer_Listing FOREIGN KEY (listing_id)
        REFERENCES dbo.Listing(listing_id),
    CONSTRAINT FK_Offer_User FOREIGN KEY (buyer_id)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.[Order] (
    order_id           INT IDENTITY(1,1) PRIMARY KEY,
    buyer_id           INT NOT NULL,
    shipping_address_id INT NOT NULL,
    order_status       VARCHAR(16) NOT NULL DEFAULT 'PENDING'
        CHECK (order_status IN ('PENDING','PAID','SHIPPED','COMPLETED','CANCELLED')),
    order_total        DECIMAL(12,2) NOT NULL DEFAULT 0,
    created_at         DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Order_User FOREIGN KEY (buyer_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_Order_Address FOREIGN KEY (shipping_address_id)
        REFERENCES dbo.Address(address_id)
);

CREATE TABLE dbo.OrderItem (
    order_item_id       INT IDENTITY(1,1) PRIMARY KEY,
    order_id            INT NOT NULL,
    listing_id          INT NOT NULL,
    seller_id           INT NOT NULL,
    title_snapshot      NVARCHAR(160) NOT NULL,
    quantity            INT NOT NULL CHECK (quantity > 0),
    unit_price_snapshot DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_OrderItem_Order FOREIGN KEY (order_id)
        REFERENCES dbo.[Order](order_id),
    CONSTRAINT FK_OrderItem_Listing FOREIGN KEY (listing_id)
        REFERENCES dbo.Listing(listing_id),
    CONSTRAINT FK_OrderItem_User FOREIGN KEY (seller_id)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.Payment (
    payment_id    INT IDENTITY(1,1) PRIMARY KEY,
    order_id      INT NOT NULL,
    provider      VARCHAR(16) NOT NULL
        CHECK (provider IN ('STRIPE','CASH','BANK')),
    amount        DECIMAL(12,2) NOT NULL,
    currency      CHAR(3) NOT NULL DEFAULT 'USD',
    payment_status VARCHAR(16) NOT NULL
        CHECK (payment_status IN ('PENDING','AUTHORIZED','CAPTURED','REFUNDED','FAILED')),
    created_at    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Payment_Order FOREIGN KEY (order_id)
        REFERENCES dbo.[Order](order_id)
);

CREATE TABLE dbo.Shipment (
    shipment_id INT IDENTITY(1,1) PRIMARY KEY,
    order_id    INT NOT NULL,
    carrier     NVARCHAR(80) NULL,
    tracking_no NVARCHAR(120) NULL,
    [status]    VARCHAR(16) NOT NULL DEFAULT 'CREATED',
    shipped_at  DATETIME2 NULL,
    delivered_at DATETIME2 NULL,
    CONSTRAINT FK_Shipment_Order FOREIGN KEY (order_id)
        REFERENCES dbo.[Order](order_id)
);

CREATE TABLE dbo.Review (
    review_id        INT IDENTITY(1,1) PRIMARY KEY,
    reviewer_id      INT NOT NULL,
    reviewed_user_id INT NOT NULL,
    order_id         INT NOT NULL,
    rating           TINYINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    comment          NVARCHAR(800) NULL,
    created_at       DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Review_Reviewer FOREIGN KEY (reviewer_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_Review_Reviewed FOREIGN KEY (reviewed_user_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_Review_Order FOREIGN KEY (order_id)
        REFERENCES dbo.[Order](order_id),
    CONSTRAINT UQ_Review_OrderReviewer UNIQUE (order_id, reviewer_id)
);

/* ===============================================================
   5) ANALYTICS / VALUATION / AUDIT TABLES
   =============================================================== */

CREATE TABLE dbo.PriceHistory (
    pricehist_id  INT IDENTITY(1,1) NOT NULL,
    listing_id    INT NOT NULL,
    captured_at   DATETIME2 NOT NULL,
    price_decimal DECIMAL(12,2) NOT NULL,
    CONSTRAINT PK_PriceHistory PRIMARY KEY NONCLUSTERED (pricehist_id, captured_at),
    CONSTRAINT FK_PriceHistory_Listing FOREIGN KEY (listing_id)
        REFERENCES dbo.Listing(listing_id)
) ON psDateByMonth(captured_at);

CREATE CLUSTERED INDEX IX_PH_CapturedAt ON dbo.PriceHistory(captured_at)
ON psDateByMonth(captured_at);

CREATE TABLE dbo.ViewEvent (
    view_id    BIGINT IDENTITY(1,1) NOT NULL,
    listing_id INT NOT NULL,
    viewer_id  INT NULL,
    viewed_at  DATETIME2 NOT NULL,
    CONSTRAINT PK_ViewEvent PRIMARY KEY NONCLUSTERED (view_id, viewed_at),
    CONSTRAINT FK_ViewEvent_Listing FOREIGN KEY (listing_id)
        REFERENCES dbo.Listing(listing_id),
    CONSTRAINT FK_ViewEvent_User FOREIGN KEY (viewer_id)
        REFERENCES dbo.[User](user_id)
) ON psDateByMonth(viewed_at);

CREATE CLUSTERED INDEX IX_VE_ViewedAt ON dbo.ViewEvent(viewed_at)
ON psDateByMonth(viewed_at);

CREATE TABLE dbo.Appraisal (
    appraisal_id    INT IDENTITY(1,1) PRIMARY KEY,
    requester_id    INT NOT NULL,
    vehicle_id      INT NOT NULL,
    source          VARCHAR(16) NOT NULL
        CHECK (source IN ('AUTOALGO','HUMAN')),
    estimated_value DECIMAL(12,2) NOT NULL,
    confidence      DECIMAL(5,2) NOT NULL CHECK (confidence BETWEEN 0 AND 1),
    assessor_id     INT NULL,
    created_at      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Appraisal_Requester FOREIGN KEY (requester_id)
        REFERENCES dbo.[User](user_id),
    CONSTRAINT FK_Appraisal_Vehicle FOREIGN KEY (vehicle_id)
        REFERENCES dbo.Vehicle(vehicle_id),
    CONSTRAINT FK_Appraisal_Assessor FOREIGN KEY (assessor_id)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.Inspection (
    inspection_id INT IDENTITY(1,1) PRIMARY KEY,
    vehicle_id    INT NOT NULL,
    inspector_id  INT NOT NULL,
    report_url    NVARCHAR(512) NULL,
    score         INT NOT NULL CHECK (score BETWEEN 0 AND 100),
    notes         NVARCHAR(800) NULL,
    inspected_at  DATETIME2 NOT NULL,
    CONSTRAINT FK_Inspection_Vehicle FOREIGN KEY (vehicle_id)
        REFERENCES dbo.Vehicle(vehicle_id),
    CONSTRAINT FK_Inspection_Inspector FOREIGN KEY (inspector_id)
        REFERENCES dbo.[User](user_id)
);

CREATE TABLE dbo.AuditLog (
    audit_id  BIGINT IDENTITY(1,1) PRIMARY KEY,
    user_id   INT NULL,
    action    NVARCHAR(120) NOT NULL,
    entity    NVARCHAR(60) NOT NULL,
    entity_id BIGINT NOT NULL,
    [at]      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_AuditLog_User FOREIGN KEY (user_id)
        REFERENCES dbo.[User](user_id)
);

/* ===============================================================
   6) INDEXES (various types)
   =============================================================== */

CREATE INDEX IX_User_Email
    ON dbo.[User](email);

CREATE INDEX IX_Listing_StatusSeller
    ON dbo.Listing([status], seller_id)
    INCLUDE (price_decimal, created_at);

CREATE INDEX IX_Offer_ListingStatus
    ON dbo.Offer(listing_id, [status])
    INCLUDE (offer_amount, created_at);

CREATE UNIQUE INDEX UX_Vehicle_VIN
    ON dbo.Vehicle(vin)
    WHERE vin IS NOT NULL;   -- filtered index

-- Additional indexes (various types)
CREATE INDEX IX_Order_BuyerStatus
    ON dbo.[Order](buyer_id, order_status)
    INCLUDE (order_total, created_at);

CREATE INDEX IX_Payment_OrderStatus
    ON dbo.Payment(order_id, payment_status);

CREATE INDEX IX_Appraisal_Vehicle
    ON dbo.Appraisal(vehicle_id)
    INCLUDE (estimated_value, confidence, source);

CREATE INDEX IX_PriceHistory_Listing
    ON dbo.PriceHistory(listing_id, captured_at);

CREATE INDEX IX_ViewEvent_Listing
    ON dbo.ViewEvent(listing_id, viewed_at);

GO

/* ===============================================================
   7) VIEWS (2+)
   =============================================================== */
GO

CREATE VIEW dbo.vwActiveListings
AS
SELECT
    l.listing_id,
    l.title,
    l.price_decimal,
    l.currency,
    l.created_at,
    u.full_name AS seller_name,
    l.status
FROM dbo.Listing l
JOIN dbo.[User] u ON u.user_id = l.seller_id
WHERE l.[status] = 'ACTIVE';
GO

CREATE VIEW dbo.vwPartFitment
AS
SELECT
    p.part_id,
    p.sku,
    p.name,
    my.[year],
    m.model_name,
    mk.make_name
FROM dbo.Part p
JOIN dbo.PartFitment pf ON pf.part_id = p.part_id
JOIN dbo.ModelYear my   ON my.modelyear_id = pf.modelyear_id
JOIN dbo.Model m        ON m.model_id      = my.model_id
JOIN dbo.Make  mk       ON mk.make_id      = m.make_id;
GO

-- Additional views
CREATE VIEW dbo.vwOrderSummary
AS
SELECT
    o.order_id,
    o.order_status,
    o.order_total,
    o.created_at,
    u.full_name AS buyer_name,
    a.line1 + ', ' + a.city AS shipping_address
FROM dbo.[Order] o
JOIN dbo.[User] u ON u.user_id = o.buyer_id
JOIN dbo.Address a ON a.address_id = o.shipping_address_id;
GO

CREATE VIEW dbo.vwVehicleDetails
AS
SELECT
    v.vehicle_id,
    v.vin,
    v.mileage_km,
    v.condition_grade,
    mk.make_name,
    m.model_name,
    my.[year],
    v.fuel_type,
    v.transmission,
    v.body_type
FROM dbo.Vehicle v
JOIN dbo.ModelYear my ON my.modelyear_id = v.modelyear_id
JOIN dbo.Model m      ON m.model_id      = my.model_id
JOIN dbo.Make mk      ON mk.make_id      = m.make_id;
GO

/* ===============================================================
   8) FUNCTIONS (2+)
   =============================================================== */

-- Scalar function: normalize condition grade (1–5) to 0–1
CREATE OR ALTER FUNCTION dbo.ufn_NormalizeCondition (@grade TINYINT)
RETURNS DECIMAL(5,2)
AS
BEGIN
    RETURN CONVERT(DECIMAL(5,2), @grade / 5.0);
END;
GO

-- Inline table-valued function: get fitment for a given part
CREATE OR ALTER FUNCTION dbo.ufn_GetPartFitment (@part_id INT)
RETURNS TABLE
AS
RETURN
(
    SELECT mk.make_name, m.model_name, my.[year]
    FROM dbo.PartFitment pf
    JOIN dbo.ModelYear my ON my.modelyear_id = pf.modelyear_id
    JOIN dbo.Model m      ON m.model_id      = my.model_id
    JOIN dbo.Make  mk     ON mk.make_id      = m.make_id
    WHERE pf.part_id = @part_id
);
GO

-- Additional functions
-- Scalar function: calculate price with discount
CREATE OR ALTER FUNCTION dbo.ufn_CalculateDiscountedPrice (
    @price DECIMAL(12,2),
    @discount_percent DECIMAL(5,2)
)
RETURNS DECIMAL(12,2)
AS
BEGIN
    RETURN @price * (1 - @discount_percent / 100.0);
END;
GO

-- Table-valued function: get listings by seller
CREATE OR ALTER FUNCTION dbo.ufn_GetSellerListings (@seller_id INT)
RETURNS TABLE
AS
RETURN
(
    SELECT 
        listing_id,
        title,
        price_decimal,
        [status],
        item_type,
        created_at
    FROM dbo.Listing
    WHERE seller_id = @seller_id
);
GO

/* ===============================================================
   9) TRIGGERS (AFTER + INSTEAD OF)
   =============================================================== */

-- AFTER UPDATE: audit listing status changes (e.g., SOLD/WITHDRAWN)
CREATE OR ALTER TRIGGER dbo.trg_Listing_Status_Audit
ON dbo.Listing
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE([status])
    BEGIN
        INSERT dbo.AuditLog (user_id, action, entity, entity_id, [at])
        SELECT
            NULL,
            CONCAT('STATUS→', i.[status]),
            'Listing',
            i.listing_id,
            SYSUTCDATETIME()
        FROM inserted i
        WHERE i.[status] IN ('SOLD','WITHDRAWN');
    END
END;
GO

-- AFTER INSERT on Payment: update order_total + enforce single CAPTURED payment
CREATE OR ALTER TRIGGER dbo.trg_Payment_Insert
ON dbo.Payment
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- update order_total
    UPDATE o
    SET o.order_total = o.order_total + i.amount
    FROM dbo.[Order] o
    JOIN inserted i ON i.order_id = o.order_id;

    -- ensure at most one CAPTURED payment per order
    IF EXISTS (
        SELECT 1
        FROM dbo.Payment p
        JOIN inserted i ON i.order_id = p.order_id
        WHERE p.payment_status = 'CAPTURED'
        GROUP BY p.order_id
        HAVING COUNT(*) > 1
    )
    BEGIN
        RAISERROR('Multiple CAPTURED payments for the same order are not allowed.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

-- INSTEAD OF DELETE: soft-delete Listing (set status WITHDRAWN) + audit
CREATE OR ALTER TRIGGER dbo.trg_Listing_InsteadOfDelete
ON dbo.Listing
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE l
    SET l.[status] = 'WITHDRAWN'
    FROM dbo.Listing l
    JOIN deleted d ON d.listing_id = l.listing_id;

    INSERT dbo.AuditLog (user_id, action, entity, entity_id, [at])
    SELECT NULL, 'SOFT_DELETE', 'Listing', d.listing_id, SYSUTCDATETIME()
    FROM deleted d;
END;
GO

-- Additional triggers
-- AFTER INSERT on OrderItem: update listing quantity
CREATE OR ALTER TRIGGER dbo.trg_OrderItem_Insert
ON dbo.OrderItem
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE l
    SET l.quantity = l.quantity - i.quantity
    FROM dbo.Listing l
    JOIN inserted i ON i.listing_id = l.listing_id
    WHERE l.quantity >= i.quantity;
END;
GO

-- INSTEAD OF INSERT on Review: additional validation before insert
CREATE OR ALTER TRIGGER dbo.trg_Review_InsteadOfInsert
ON dbo.Review
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate that reviewer is the buyer of the order
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN dbo.[Order] o ON o.order_id = i.order_id
        WHERE o.buyer_id <> i.reviewer_id
    )
    BEGIN
        RAISERROR('Only the buyer can review an order.', 16, 1);
        RETURN;
    END;

    -- Insert valid reviews
    INSERT dbo.Review (reviewer_id, reviewed_user_id, order_id, rating, comment, created_at)
    SELECT reviewer_id, reviewed_user_id, order_id, rating, comment, created_at
    FROM inserted;
END;
GO

/* ===============================================================
   10) STORED PROCEDURES (2+)
   =============================================================== */

-- Create an order from a single ACTIVE listing (fixed-price)
CREATE OR ALTER PROCEDURE dbo.sp_CreateOrder
    @buyer_id            INT,
    @shipping_address_id INT,
    @listing_id          INT,
    @qty                 INT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @price DECIMAL(12,2),
            @seller INT,
            @title  NVARCHAR(160);

    -- lock the listing row to prevent double-sell
    SELECT @price = price_decimal,
           @seller = seller_id,
           @title  = title
    FROM dbo.Listing WITH (UPDLOCK, HOLDLOCK)
    WHERE listing_id = @listing_id
      AND [status]   = 'ACTIVE';

    IF @price IS NULL
        THROW 50000, 'Listing not active or does not exist.', 1;

    INSERT dbo.[Order] (buyer_id, shipping_address_id, order_status)
    VALUES (@buyer_id, @shipping_address_id, 'PENDING');

    DECLARE @order_id INT = SCOPE_IDENTITY();

    INSERT dbo.OrderItem
        (order_id, listing_id, seller_id, title_snapshot, quantity, unit_price_snapshot)
    VALUES
        (@order_id, @listing_id, @seller, @title, @qty, @price);

    UPDATE dbo.Listing
    SET [status] = 'SOLD'
    WHERE listing_id = @listing_id;

    SELECT @order_id AS order_id;
END;
GO

-- Valuation: min/median/max + confidence based on recent PriceHistory
CREATE OR ALTER PROCEDURE dbo.sp_GetValuationRange
    @listing_id INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH recent AS (
        SELECT TOP (200) price_decimal
        FROM dbo.PriceHistory
        WHERE listing_id = @listing_id
        ORDER BY captured_at DESC
    ),
    ordered AS (
        SELECT price_decimal,
               ROW_NUMBER() OVER (ORDER BY price_decimal) AS rn,
               COUNT(*) OVER () AS cnt
        FROM recent
    )
    SELECT
        MIN(price_decimal) AS min_price,
        (SELECT price_decimal FROM ordered WHERE rn = (cnt + 1) / 2) AS median_price,
        MAX(price_decimal) AS max_price,
        CAST(0.75 AS DECIMAL(5,2)) AS confidence
    FROM recent;
END;
GO

-- Search active listings (uses CTE)
CREATE OR ALTER PROCEDURE dbo.sp_SearchActiveListings
    @q NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH active AS (
        SELECT listing_id, title, price_decimal, created_at, seller_id
        FROM dbo.Listing
        WHERE [status] = 'ACTIVE'
    )
    SELECT a.*, u.full_name AS seller_name
    FROM active a
    JOIN dbo.[User] u ON u.user_id = a.seller_id
    WHERE a.title LIKE CONCAT('%', @q, '%')
    ORDER BY a.created_at DESC;
END;
GO

-- Additional stored procedures
-- Get user statistics (uses CTE)
CREATE OR ALTER PROCEDURE dbo.sp_GetUserStats
    @user_id INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH listing_stats AS (
        SELECT 
            COUNT(*) AS total_listings,
            SUM(CASE WHEN [status] = 'ACTIVE' THEN 1 ELSE 0 END) AS active_listings,
            SUM(CASE WHEN [status] = 'SOLD' THEN 1 ELSE 0 END) AS sold_listings
        FROM dbo.Listing
        WHERE seller_id = @user_id
    ),
    order_stats AS (
        SELECT 
            COUNT(*) AS total_orders,
            SUM(order_total) AS total_spent
        FROM dbo.[Order]
        WHERE buyer_id = @user_id
    )
    SELECT 
        ls.total_listings,
        ls.active_listings,
        ls.sold_listings,
        os.total_orders,
        os.total_spent
    FROM listing_stats ls
    CROSS JOIN order_stats os;
END;
GO

-- Accept offer and create order (uses CTE)
CREATE OR ALTER PROCEDURE dbo.sp_AcceptOffer
    @offer_id INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @listing_id INT;
    DECLARE @buyer_id INT;
    DECLARE @offer_amount DECIMAL(12,2);
    DECLARE @shipping_address_id INT;

    ;WITH offer_details AS (
        SELECT 
            o.listing_id,
            o.buyer_id,
            o.offer_amount,
            l.seller_id
        FROM dbo.Offer o
        JOIN dbo.Listing l ON l.listing_id = o.listing_id
        WHERE o.offer_id = @offer_id
          AND o.[status] = 'PENDING'
          AND l.[status] = 'ACTIVE'
    )
    SELECT 
        @listing_id = listing_id,
        @buyer_id = buyer_id,
        @offer_amount = offer_amount
    FROM offer_details;

    IF @listing_id IS NULL
        THROW 50001, 'Offer not found or not valid.', 1;

    SELECT TOP 1 @shipping_address_id = address_id
    FROM dbo.Address
    WHERE user_id = @buyer_id AND is_default = 1;

    IF @shipping_address_id IS NULL
        THROW 50002, 'No default shipping address found.', 1;

    BEGIN TRANSACTION;
    BEGIN TRY
        -- Update offer status
        UPDATE dbo.Offer
        SET [status] = 'ACCEPTED'
        WHERE offer_id = @offer_id;

        -- Create order
        INSERT dbo.[Order] (buyer_id, shipping_address_id, order_status, order_total)
        VALUES (@buyer_id, @shipping_address_id, 'PENDING', @offer_amount);

        DECLARE @order_id INT = SCOPE_IDENTITY();

        -- Create order item
        INSERT dbo.OrderItem (order_id, listing_id, seller_id, title_snapshot, quantity, unit_price_snapshot)
        SELECT @order_id, @listing_id, seller_id, title, 1, @offer_amount
        FROM dbo.Listing
        WHERE listing_id = @listing_id;

        -- Update listing status
        UPDATE dbo.Listing
        SET [status] = 'SOLD'
        WHERE listing_id = @listing_id;

        -- Decline other pending offers
        UPDATE dbo.Offer
        SET [status] = 'DECLINED'
        WHERE listing_id = @listing_id
          AND offer_id <> @offer_id
          AND [status] = 'PENDING';

        COMMIT TRANSACTION;

        SELECT @order_id AS order_id;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

PRINT 'AutoHubDB schema created successfully.';
