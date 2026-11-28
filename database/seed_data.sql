/* ===============================================================
   AutoHubDB - Phase 2
   DATA GENERATION SCRIPT (run AFTER AutoHub_create_schema.sql)
   Generates > 1,000,000 rows across key tables.
   =============================================================== */

USE AutoHubDB;
GO

------------------------------------------------------------
-- 1) Reference data: Roles, Makes
------------------------------------------------------------

INSERT dbo.Role(role_name)
SELECT 'BUYER'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE role_name = 'BUYER');

INSERT dbo.Role(role_name)
SELECT 'SELLER'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE role_name = 'SELLER');

INSERT dbo.Role(role_name)
SELECT 'ADMIN'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Role WHERE role_name = 'ADMIN');

INSERT dbo.Make(make_name)
SELECT 'Toyota'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Make WHERE make_name = 'Toyota');

INSERT dbo.Make(make_name)
SELECT 'Honda'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Make WHERE make_name = 'Honda');

INSERT dbo.Make(make_name)
SELECT 'Ford'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Make WHERE make_name = 'Ford');

INSERT dbo.Make(make_name)
SELECT 'BMW'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Make WHERE make_name = 'BMW');

INSERT dbo.Make(make_name)
SELECT 'Hyundai'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Make WHERE make_name = 'Hyundai');

------------------------------------------------------------
-- 2) Users (10,000) + Roles + Addresses
------------------------------------------------------------

;WITH n AS (
    SELECT TOP (10000)
           ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.all_objects a
    CROSS JOIN sys.all_objects b
)
INSERT dbo.[User] (email, password_hash, full_name, phone)
SELECT
    CONCAT('user', n, '@autohub.test'),
    CONVERT(VARBINARY(64), HASHBYTES('SHA2_256', CONCAT('pw', n))),
    CONCAT('User ', n),
    CONCAT('+1000', n)
FROM n
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.[User] u2 
    WHERE u2.email = CONCAT('user', n, '@autohub.test')
);

-- assign roles: mix of BUYER/SELLER/ADMIN
INSERT dbo.UserRole(user_id, role_id)
SELECT
    u.user_id,
    CASE
        WHEN u.user_id % 10 = 0 THEN 3           -- ADMIN
        WHEN u.user_id % 2  = 0 THEN 2           -- SELLER
        ELSE 1                                   -- BUYER
    END
FROM dbo.[User] u
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.UserRole ur 
    WHERE ur.user_id = u.user_id 
      AND ur.role_id = CASE
          WHEN u.user_id % 10 = 0 THEN 3
          WHEN u.user_id % 2  = 0 THEN 2
          ELSE 1
      END
);

-- one default Address per user
INSERT dbo.Address (user_id, line1, city, state, country, postal_code, is_default)
SELECT
    user_id,
    CONCAT('Street ', user_id),
    'CityX',
    NULL,
    'US',
    '00000',
    1
FROM dbo.[User] u
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Address a 
    WHERE a.user_id = u.user_id AND a.is_default = 1
);

------------------------------------------------------------
-- 3) Models & ModelYears
------------------------------------------------------------

-- 5 models per make
INSERT dbo.Model (make_id, model_name)
SELECT m.make_id, v.model_name
FROM dbo.Make m
CROSS APPLY (VALUES ('Corolla'), ('Civic'), ('F-150'), ('3-Series'), ('Elantra')) v(model_name)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Model m2 
    WHERE m2.make_id = m.make_id AND m2.model_name = v.model_name
);

-- Years 2018–2024 for every model
INSERT dbo.ModelYear (model_id, [year])
SELECT model_id, y
FROM dbo.Model m
CROSS APPLY (VALUES (2018),(2019),(2020),(2021),(2022),(2023),(2024)) y(y)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.ModelYear my 
    WHERE my.model_id = m.model_id AND my.[year] = y
);

------------------------------------------------------------
-- 4) Vehicles (50,000)
------------------------------------------------------------

-- Only insert vehicles if we don't have enough
IF (SELECT COUNT(*) FROM dbo.Vehicle) < 50000
BEGIN
    DECLARE @existing_vehicle_count INT = (SELECT COUNT(*) FROM dbo.Vehicle);
    DECLARE @vehicles_to_insert INT = 50000 - @existing_vehicle_count;
    
    ;WITH n AS (
        SELECT TOP (@vehicles_to_insert)
               ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a
        CROSS JOIN sys.all_objects b
        CROSS JOIN sys.all_objects c
    ),
    vehicle_data AS (
        SELECT
            CASE 
                WHEN n % 3 = 0 THEN NULL  -- Some vehicles don't have VIN
                ELSE CONCAT('VIN', RIGHT('0000000' + CAST(@existing_vehicle_count + n AS VARCHAR(10)), 7))  -- Generate unique VINs
            END AS vin,
            1 + ABS(CHECKSUM(NEWID())) % (SELECT COUNT(*) FROM dbo.ModelYear) AS modelyear_id,
            ABS(CHECKSUM(NEWID())) % 200000 AS mileage_km,
            CASE WHEN n % 4 = 0 THEN 'DIESEL' ELSE 'PETROL' END AS fuel_type,
            CASE WHEN n % 3 = 0 THEN 'MANUAL' ELSE 'AUTO' END AS transmission,
            CASE WHEN n % 5 = 0 THEN 'SUV' ELSE 'SEDAN' END AS body_type,
            1 + ABS(CHECKSUM(NEWID())) % 5 AS condition_grade,
            1 + ABS(CHECKSUM(NEWID())) % 10000 AS created_by
        FROM n
    )
    INSERT dbo.Vehicle (vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by)
    SELECT vin, modelyear_id, mileage_km, fuel_type, transmission, body_type, condition_grade, created_by
    FROM vehicle_data vd
    WHERE vd.vin IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Vehicle v WHERE v.vin = vd.vin AND v.vin IS NOT NULL);
END;

------------------------------------------------------------
-- 5) Part categories (20) + Parts (10,000) + Fitment (~50,000)
------------------------------------------------------------

;WITH c AS (
    SELECT TOP (20)
           ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM sys.objects
)
INSERT dbo.PartCategory (name)
SELECT CONCAT('Category ', n)
FROM c
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.PartCategory pc 
    WHERE pc.name = CONCAT('Category ', n)
);

-- Only insert parts if we don't have enough
IF (SELECT COUNT(*) FROM dbo.Part) < 10000
BEGIN
    DECLARE @existing_part_count INT = (SELECT COUNT(*) FROM dbo.Part);
    DECLARE @parts_to_insert INT = 10000 - @existing_part_count;
    
    ;WITH p AS (
        SELECT TOP (@parts_to_insert)
               ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.objects a
        CROSS JOIN sys.objects b
    )
    INSERT dbo.Part (sku, name, brand, category_id, created_by)
    SELECT
        CONCAT('SKU', @existing_part_count + n),  -- Make SKU unique based on existing count
        CONCAT('Part ', @existing_part_count + n),
        'GENERIC',
        1 + ABS(CHECKSUM(NEWID())) % (SELECT COUNT(*) FROM dbo.PartCategory),
        1 + ABS(CHECKSUM(NEWID())) % 10000
    FROM p
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Part p2 
        WHERE p2.sku = CONCAT('SKU', @existing_part_count + n)
    );
END;

-- about 10,000 / 10 = 1,000 parts get fitment rows; each with ~50 different modelyears
;WITH fitment_data AS (
    SELECT
        p.part_id,
        1 + ABS(CHECKSUM(NEWID())) % (SELECT COUNT(*) FROM dbo.ModelYear) AS modelyear_id
    FROM dbo.Part p
    WHERE p.part_id % 10 = 0
)
INSERT dbo.PartFitment (part_id, modelyear_id)
SELECT
    fd.part_id,
    fd.modelyear_id
FROM fitment_data fd
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.PartFitment pf 
    WHERE pf.part_id = fd.part_id 
      AND pf.modelyear_id = fd.modelyear_id
);

------------------------------------------------------------
-- 6) Listings
--    - ~30,000 vehicle listings
--    - ~100,000 part listings
------------------------------------------------------------

;WITH vN AS (
    SELECT TOP (30000) vehicle_id
    FROM dbo.Vehicle
    ORDER BY vehicle_id
)
INSERT dbo.Listing (seller_id, item_type, vehicle_id, title, [description], price_decimal, currency, quantity)
SELECT
    1 + ABS(CHECKSUM(NEWID())) % 10000,
    'VEHICLE',
    vehicle_id,
    CONCAT('Vehicle Listing ', vehicle_id),
    'Used vehicle in good condition',
    5000 + ABS(CHECKSUM(NEWID())) % 20000,
    'USD',
    1
FROM vN
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Listing l 
    WHERE l.vehicle_id = vN.vehicle_id AND l.item_type = 'VEHICLE'
);

;WITH pN AS (
    SELECT TOP (100000) part_id
    FROM dbo.Part
    ORDER BY part_id
)
INSERT dbo.Listing (seller_id, item_type, part_id, title, [description], price_decimal, currency, quantity)
SELECT
    1 + ABS(CHECKSUM(NEWID())) % 10000,
    'PART',
    part_id,
    CONCAT('Part Listing ', part_id),
    'OEM or compatible part',
    10 + ABS(CHECKSUM(NEWID())) % 500,
    'USD',
    1 + ABS(CHECKSUM(NEWID())) % 5
FROM pN
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Listing l 
    WHERE l.part_id = pN.part_id AND l.item_type = 'PART'
);

------------------------------------------------------------
-- 7) PriceHistory (~400,000 rows)
------------------------------------------------------------

-- Generate PriceHistory for all listings (10 entries per listing to reach 1M+ rows)
;WITH listings_without_history AS (
    SELECT listing_id
    FROM dbo.Listing l
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.PriceHistory ph 
        WHERE ph.listing_id = l.listing_id
    )
)
INSERT dbo.PriceHistory (listing_id, captured_at, price_decimal)
SELECT
    l.listing_id,
    DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 365, SYSUTCDATETIME()),
    CASE
        WHEN l.listing_id % 3 = 0
            THEN 100 + ABS(CHECKSUM(NEWID())) % 1000   -- cheap part
        ELSE
            5000 + ABS(CHECKSUM(NEWID())) % 20000      -- vehicle
    END
FROM listings_without_history l
CROSS APPLY (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) d(n);  -- 10 rows per listing (40k × 10 = 400k)

------------------------------------------------------------
-- 8) ViewEvent (~600,000 rows)
------------------------------------------------------------

-- Generate ViewEvent for all listings (15 views per listing to reach 1M+ rows)
;WITH listings_without_views AS (
    SELECT listing_id
    FROM dbo.Listing l
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.ViewEvent ve 
        WHERE ve.listing_id = l.listing_id
    )
)
INSERT dbo.ViewEvent (listing_id, viewer_id, viewed_at)
SELECT
    l.listing_id,
    1 + ABS(CHECKSUM(NEWID())) % 10000,
    DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 60, SYSUTCDATETIME())
FROM listings_without_views l
CROSS APPLY (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12),(13),(14),(15)) d(n);  -- 15 views per listing (40k × 15 = 600k)

------------------------------------------------------------
-- 9) A bit of Appraisals + Inspections (optional but nice)
------------------------------------------------------------

;WITH vTop AS (
    SELECT TOP (5000) vehicle_id
    FROM dbo.Vehicle
    ORDER BY vehicle_id
)
INSERT dbo.Appraisal (requester_id, vehicle_id, source, estimated_value, confidence, assessor_id)
SELECT
    1 + ABS(CHECKSUM(NEWID())) % 10000,
    v.vehicle_id,
    CASE WHEN v.vehicle_id % 2 = 0 THEN 'AUTOALGO' ELSE 'HUMAN' END,
    5000 + ABS(CHECKSUM(NEWID())) % 20000,
    0.60 + (ABS(CHECKSUM(NEWID())) % 40)/100.0,
    1 + ABS(CHECKSUM(NEWID())) % 10000
FROM vTop v;
GO

;WITH vTop AS (
    SELECT TOP (5000) vehicle_id
    FROM dbo.Vehicle
    ORDER BY vehicle_id
)
INSERT dbo.Inspection (vehicle_id, inspector_id, report_url, score, notes, inspected_at)
SELECT
    v.vehicle_id,
    1 + ABS(CHECKSUM(NEWID())) % 10000,
    CONCAT('https://reports.autohub.test/ins/', v.vehicle_id),
    50 + ABS(CHECKSUM(NEWID())) % 50,
    'Auto-generated inspection report',
    DATEADD(DAY, -ABS(CHECKSUM(NEWID())) % 90, SYSUTCDATETIME())
FROM vTop v;
GO

------------------------------------------------------------
-- 10) Quick smoke test using SPs (optional)
------------------------------------------------------------

DECLARE @anyVehicleListing INT =
(
    SELECT TOP (1) listing_id
    FROM dbo.Listing
    WHERE item_type = 'VEHICLE' AND [status] = 'ACTIVE'
    ORDER BY listing_id
);

DECLARE @buyer INT = 1;
DECLARE @ship  INT =
(
    SELECT TOP (1) address_id
    FROM dbo.Address
    WHERE user_id = @buyer
);

IF @anyVehicleListing IS NOT NULL
BEGIN
    EXEC dbo.sp_CreateOrder
        @buyer_id            = @buyer,
        @shipping_address_id = @ship,
        @listing_id          = @anyVehicleListing,
        @qty                 = 1;
END;

DECLARE @anyListing INT =
(
    SELECT TOP (1) listing_id
    FROM dbo.PriceHistory
    ORDER BY NEWID()
);

EXEC dbo.sp_GetValuationRange @listing_id = @anyListing;

-- Verify row counts
DECLARE @user_count INT = (SELECT COUNT(*) FROM dbo.[User]);
DECLARE @vehicle_count INT = (SELECT COUNT(*) FROM dbo.Vehicle);
DECLARE @part_count INT = (SELECT COUNT(*) FROM dbo.Part);
DECLARE @listing_count INT = (SELECT COUNT(*) FROM dbo.Listing);
DECLARE @vehicle_listing_count INT = (SELECT COUNT(*) FROM dbo.Listing WHERE item_type = 'VEHICLE');
DECLARE @part_listing_count INT = (SELECT COUNT(*) FROM dbo.Listing WHERE item_type = 'PART');
DECLARE @pricehistory_count INT = (SELECT COUNT(*) FROM dbo.PriceHistory);
DECLARE @viewevent_count INT = (SELECT COUNT(*) FROM dbo.ViewEvent);
DECLARE @order_count INT = (SELECT COUNT(*) FROM dbo.[Order]);
DECLARE @orderitem_count INT = (SELECT COUNT(*) FROM dbo.OrderItem);
DECLARE @offer_count INT = (SELECT COUNT(*) FROM dbo.Offer);
DECLARE @address_count INT = (SELECT COUNT(*) FROM dbo.Address);
-- Include all major tables in total count
DECLARE @userrole_count INT = (SELECT COUNT(*) FROM dbo.UserRole);
DECLARE @model_count INT = (SELECT COUNT(*) FROM dbo.Model);
DECLARE @modelyear_count INT = (SELECT COUNT(*) FROM dbo.ModelYear);
DECLARE @partcategory_count INT = (SELECT COUNT(*) FROM dbo.PartCategory);
DECLARE @partfitment_count INT = (SELECT COUNT(*) FROM dbo.PartFitment);
DECLARE @appraisal_count INT = (SELECT COUNT(*) FROM dbo.Appraisal);
DECLARE @inspection_count INT = (SELECT COUNT(*) FROM dbo.Inspection);
DECLARE @total_rows BIGINT = @user_count + @vehicle_count + @part_count + @listing_count + 
                              @pricehistory_count + @viewevent_count + @order_count + 
                              @orderitem_count + @offer_count + @address_count +
                              @userrole_count + @model_count + @modelyear_count +
                              @partcategory_count + @partfitment_count + @appraisal_count + @inspection_count;

PRINT '';
PRINT '========================================';
PRINT 'DATA GENERATION SUMMARY';
PRINT '========================================';
PRINT 'Users: ' + CAST(@user_count AS VARCHAR(20));
PRINT 'Vehicles: ' + CAST(@vehicle_count AS VARCHAR(20));
PRINT 'Parts: ' + CAST(@part_count AS VARCHAR(20));
PRINT 'Listings: ' + CAST(@listing_count AS VARCHAR(20));
PRINT '  - Vehicle Listings: ' + CAST(@vehicle_listing_count AS VARCHAR(20));
PRINT '  - Part Listings: ' + CAST(@part_listing_count AS VARCHAR(20));
PRINT 'PriceHistory: ' + CAST(@pricehistory_count AS VARCHAR(20));
PRINT 'ViewEvent: ' + CAST(@viewevent_count AS VARCHAR(20));
PRINT 'Orders: ' + CAST(@order_count AS VARCHAR(20));
PRINT 'OrderItems: ' + CAST(@orderitem_count AS VARCHAR(20));
PRINT 'Offers: ' + CAST(@offer_count AS VARCHAR(20));
PRINT 'Addresses: ' + CAST(@address_count AS VARCHAR(20));
PRINT 'UserRoles: ' + CAST(@userrole_count AS VARCHAR(20));
PRINT 'Models: ' + CAST(@model_count AS VARCHAR(20));
PRINT 'ModelYears: ' + CAST(@modelyear_count AS VARCHAR(20));
PRINT 'PartCategories: ' + CAST(@partcategory_count AS VARCHAR(20));
PRINT 'PartFitments: ' + CAST(@partfitment_count AS VARCHAR(20));
PRINT 'Appraisals: ' + CAST(@appraisal_count AS VARCHAR(20));
PRINT 'Inspections: ' + CAST(@inspection_count AS VARCHAR(20));
PRINT 'Total Rows (key tables): ' + CAST(@total_rows AS VARCHAR(20));
PRINT '========================================';
PRINT 'AutoHubDB data generation completed.';
